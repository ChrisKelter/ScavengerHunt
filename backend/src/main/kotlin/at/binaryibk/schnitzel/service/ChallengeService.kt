package at.binaryibk.schnitzel.service

import at.binaryibk.schnitzel.dto.ChallengeStatus
import at.binaryibk.schnitzel.model.*
import at.binaryibk.schnitzel.repository.ChallengeRepository
import org.springframework.data.repository.findByIdOrNull
import org.springframework.http.HttpStatus
import org.springframework.messaging.simp.SimpMessagingTemplate
import org.springframework.stereotype.Service
import org.springframework.web.server.ResponseStatusException

@Service
class ChallengeService(
    private val repository: ChallengeRepository,
    private val authService: AuthService,
    private val placeService: PlaceService,
    private val socketMessageTemplate: SimpMessagingTemplate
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
        val challenge = team.challenge?:throw ResponseStatusException(HttpStatus.BAD_REQUEST, "must start challenge first")
        val currentQr = challenge.currentPlace?.qr ?: return false

        if (qr != currentQr) return false

        challenge.current++
        repository.save(challenge)

        socketMessageTemplate.convertAndSend("/topic/game/" + team.id, "update");

        return true
    }
}