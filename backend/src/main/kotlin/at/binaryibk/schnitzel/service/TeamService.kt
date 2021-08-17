package at.binaryibk.schnitzel.service

import at.binaryibk.schnitzel.model.Team
import at.binaryibk.schnitzel.repository.TeamRepository
import org.springframework.data.repository.findByIdOrNull
import org.springframework.http.HttpStatus
import org.springframework.stereotype.Service
import org.springframework.web.server.ResponseStatusException

@Service
class TeamService(
    private val authService: AuthService,
    private val repository: TeamRepository,
    private val challengeService: ChallengeService
) {

    fun create(): String {
        val user = authService.current()
        if (user.team != null) throw IllegalStateException("already in a team")
        val subject = user.subject

        val team = repository.save(Team(subject))
        team.challenge = challengeService.generateChallenge(subject)

        user.team = team

        return repository.save(team).id
    }

    fun join(teamId: String): String {
        val user = authService.current()
        val team = repository.findByIdOrNull(teamId) ?: throw ResponseStatusException(
            HttpStatus.NOT_FOUND,
            "team with id doesn't exist"
        )
        user.team = team
        team.users.add(user)
        return repository.save(team).id
    }
}