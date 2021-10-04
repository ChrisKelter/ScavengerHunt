package at.binaryibk.schnitzel.service

import at.binaryibk.schnitzel.dto.ChallengeStatus
import at.binaryibk.schnitzel.model.*
import at.binaryibk.schnitzel.repository.ChallengeRepository
import org.springframework.http.HttpStatus
import org.springframework.stereotype.Service
import org.springframework.web.server.ResponseStatusException
import java.lang.Integer.max
import java.time.Duration
import java.util.*


@Service
class ChallengeService(
    private val repository: ChallengeRepository,
    private val authService: AuthService,
    private val placeService: PlaceService,
    private val socketService: SocketService,
    private val configurationService: ConfigurationService,
) {
    fun status(): ChallengeStatus {
        val team =
            authService.current().team ?: throw ResponseStatusException(HttpStatus.BAD_REQUEST, "must join team first")


        return ChallengeStatus(
            challenge = team.challenge ?: throw ResponseStatusException(
                HttpStatus.BAD_REQUEST,
                "challenge not initialized"
            ),
            teamId = team.id
        )
    }

    fun generateChallenge(subject: Subject): Challenge {
        val places = placeService.findBySubject(subject).toMutableList()
        val last = places.find(Place::isLast)
        places.remove(last)
        places.removeAll { it.isBonus }
        places.shuffle()
        if (last != null) {
            places.add(last)
        }
        return repository.save(Challenge(places))
    }

    fun handIn(qr: String): Boolean {
        val user = authService.current()

        val team = user.team ?: throw ResponseStatusException(HttpStatus.BAD_REQUEST, "must join team first")
        val challenge =
            team.challenge ?: throw ResponseStatusException(HttpStatus.BAD_REQUEST, "must start challenge first")

        val success = checkCurrent(qr, challenge) || checkBonus(qr, challenge)
        if (success) socketService.sendUpdate(team.id)
        return success
    }

    private fun checkBonus(qr: String, challenge: Challenge): Boolean {
        if (challenge.bonusFound) return false
        val bonusChallenge = placeService.findAll().any { it.isBonus && it.id == qr }
        if (!bonusChallenge) return false

        val config = configurationService.load()
        challenge.score += config.schnatz
        challenge.bonusFound = true
        repository.save(challenge)
        return true
    }

    private fun checkCurrent(qr: String, challenge: Challenge): Boolean {
        val currentQr = challenge.currentPlace?.id ?: return false
        if (qr != currentQr) return false

        challenge.current++
        challenge.completionTimes.add(Date())

        val config = configurationService.load()

        val minutesPassed = challenge.lastDuration.toMinutes().toInt()
        val timePenalty = (minutesPassed / config.timestepMinutes)

        challenge.score += max(config.minScore, config.maxScore - timePenalty)

        if (challenge.isCompleted) {
            challenge.state = State.FINISHED
        }

        repository.save(challenge)
        return true
    }

    fun start() {
        val user = authService.current()

        val team = user.team
            ?: throw ResponseStatusException(HttpStatus.BAD_REQUEST, "must join team first")
        val challenge = team.challenge
            ?: throw ResponseStatusException(HttpStatus.BAD_REQUEST, "must initialize challenge first")

        if (challenge.state != State.LOBBY) return

        challenge.state = State.PLACE
        challenge.startTime = Date()
        repository.save(challenge)
        socketService.sendUpdate(team.id)
    }


    /**
     * returns the duration it took to find the most recently found location
     */
    private val Challenge.lastDuration: Duration
        get() {
            val start =
                if (completionTimes.size <= 1) startTime
                else completionTimes.getOrNull(completionTimes.lastIndex - 1)
            val end = completionTimes.lastOrNull()
            if (start == null || end == null) throw IllegalStateException("Timestamps must have been set")
            return Duration.between(start.toInstant(), end.toInstant())
        }
}