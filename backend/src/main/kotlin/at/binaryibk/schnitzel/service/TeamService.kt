package at.binaryibk.schnitzel.service

import at.binaryibk.schnitzel.model.Subject
import at.binaryibk.schnitzel.model.Team
import at.binaryibk.schnitzel.repository.TeamRepository
import org.springframework.data.repository.findByIdOrNull
import org.springframework.http.HttpStatus
import org.springframework.stereotype.Service
import org.springframework.web.server.ResponseStatusException

@Service
class TeamService(
    private val authService: AuthService,
    private val teamRepository: TeamRepository,
    private val challengeService: ChallengeService,
    private val configurationService: ConfigurationService,
    val socketService: SocketService
) {
    fun create(name: String): Team {
        configurationService.checkChallengeActive()

        val user = authService.current()
        if (user.team != null) throw IllegalStateException("already in a team")

        if (teamRepository.existsByName(name))
            throw ResponseStatusException(HttpStatus.BAD_REQUEST, "team with that name already exists")

        val subject = user.subject
        val team = teamRepository.save(Team(subject, name.trim()))
        team.challenge = challengeService.generateChallenge(subject)

        team.users.add(user)
        user.team = team

        return teamRepository.save(team)
    }

    fun join(teamId: String): Team {
        configurationService.checkChallengeActive()

        val user = authService.current()
        val team = teamRepository.findByIdOrNull(teamId)
            ?: throw ResponseStatusException(HttpStatus.NOT_FOUND, "team with id doesn't exist")

        if (team.subject != user.subject)
            throw ResponseStatusException(HttpStatus.BAD_REQUEST, "cant join team of other subject")

        if (user.team != null)
            throw ResponseStatusException(HttpStatus.BAD_REQUEST, "must leave current team first")


        user.team = team
        team.users.add(user)
        val save = teamRepository.save(team)

        socketService.sendUpdate(teamId)

        return save
    }

    fun leave() {
        val user = authService.current()
        val team = user.team ?: return
        team.users.remove(user)
        user.team = null
        teamRepository.save(team)

        if (team.users.isEmpty()) {
            teamRepository.delete(team)
        }
    }

    fun findAllBySubjectWithChallenge(subject: Subject) = teamRepository.findAllBySubjectAndChallengeNotNull(subject)

    fun getCurrent(): Team {
        configurationService.checkChallengeActive()

        return authService.current().team ?: throw ResponseStatusException(HttpStatus.NOT_FOUND, "user is in no team")
    }
}