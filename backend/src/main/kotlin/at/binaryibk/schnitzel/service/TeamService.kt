package at.binaryibk.schnitzel.service

import at.binaryibk.schnitzel.model.Team
import at.binaryibk.schnitzel.repository.TeamRepository
import logger
import org.springframework.data.repository.findByIdOrNull
import org.springframework.http.HttpStatus
import org.springframework.stereotype.Service
import org.springframework.web.server.ResponseStatusException

@Service
class TeamService(
    private val authService: AuthService,
    private val repository: TeamRepository,
    private val challengeService: ChallengeService,
    val socketService: SocketService
) {
    fun create(name: String): Team {
        val user = authService.current()
        if (user.team != null) throw IllegalStateException("already in a team")

        if (repository.existsByName(name))
            throw ResponseStatusException(HttpStatus.BAD_REQUEST, "team with that name already exists")

        val subject = user.subject
        val team = repository.save(Team(subject, name.trim()))
        team.challenge = challengeService.generateChallenge(subject)

        team.users.add(user)
        user.team = team

        return repository.save(team)
    }

    fun join(teamId: String): Team {
        val user = authService.current()
        val team = repository.findByIdOrNull(teamId)
            ?: throw ResponseStatusException(HttpStatus.NOT_FOUND, "team with id doesn't exist")

        if (team.subject != user.subject)
            throw ResponseStatusException(HttpStatus.BAD_REQUEST, "cant join team of other subject")

        user.team = team
        team.users.add(user)
        val save = repository.save(team)

        socketService.sendUpdate(teamId)

        return save
    }

    fun getCurrent(): Team =
        authService.current().team ?: throw ResponseStatusException(HttpStatus.NOT_FOUND, "user is in no team")
}