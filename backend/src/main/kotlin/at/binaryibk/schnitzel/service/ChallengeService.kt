package at.binaryibk.schnitzel.service

import at.binaryibk.schnitzel.dto.ChallengeStatus
import at.binaryibk.schnitzel.model.*
import at.binaryibk.schnitzel.repository.ChallengeRepository
import org.springframework.http.HttpStatus
import org.springframework.stereotype.Service
import org.springframework.web.server.ResponseStatusException
import java.util.*

@Service
class ChallengeService(
    private val repository: ChallengeRepository,
    private val authService: AuthService,
    private val placeService: PlaceService,
    private val socketService: SocketService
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
        val currentQr = challenge.currentPlace?.id ?: return false

        if (qr != currentQr) return false

        challenge.current++
        challenge.completionTimes.add(Date())
        if (challenge.isCompleted) challenge.state = State.FINISHED

        repository.save(challenge)
        socketService.sendUpdate(team.id)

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
}
