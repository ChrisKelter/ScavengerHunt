package at.binaryibk.schnitzel.service

import at.binaryibk.schnitzel.dto.ScoreBoardEntry
import at.binaryibk.schnitzel.model.State
import org.springframework.http.HttpStatus
import org.springframework.stereotype.Service
import org.springframework.web.server.ResponseStatusException

@Service
class ScoreBoardService(
    private val subjectService: SubjectService,
    private val teamService: TeamService,
    private val authService: AuthService,
) {
    fun scoreBoard(subjectID: Long?): List<ScoreBoardEntry> {
        val subject = when (subjectID) {
            null -> authService.current().subject
            else -> subjectService.findById(subjectID)
                ?: throw ResponseStatusException(HttpStatus.NOT_FOUND, "Subject not found")
        }

        return teamService.findAllBySubjectWithChallenge(subject)
            .filter { it.challenge?.state != State.LOBBY }
            .map { ScoreBoardEntry(it) }
    }
}