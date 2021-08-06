package at.binaryibk.schnitzel.service

import at.binaryibk.schnitzel.dto.ChallengeStatus
import at.binaryibk.schnitzel.model.*
import at.binaryibk.schnitzel.repository.ChallengeRepository
import org.springframework.data.repository.findByIdOrNull
import org.springframework.stereotype.Service

@Service
class ChallengeService(
    private val repository: ChallengeRepository,
    private val authService: AuthService,
    private val placeService: PlaceService
) {

    fun status(): ChallengeStatus {
        val username = authService.current().username
        val challenge: Challenge = repository.findById(username).orElseGet { generateChallenge(username) }

        return ChallengeStatus(
            challenge.currentPlace?.name,
            challenge.currentPlace?.description,
            challenge.completedPlaces.map(Place::name),
            challenge.totalCount,
            challenge.isCompleted
        )
    }

    private fun generateChallenge(username: String): Challenge {
        val places = placeService.findAll().toMutableList()
        val last = places.find(Place::isLast)
        places.remove(last)
        places.shuffle()
        if (last != null) {
            places.add(last)
        }
        return repository.save(Challenge(username, places))
    }

    fun handIn(qr: String): Boolean {
        val username = authService.current().username
        val challenge: Challenge = repository.findByIdOrNull(username) ?: return false
        val currentQr = challenge.currentPlace?.qr ?: return false

        if (qr != currentQr) return false

        challenge.current++
        repository.save(challenge)
        return true
    }
}