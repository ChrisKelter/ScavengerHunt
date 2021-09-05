package at.binaryibk.schnitzel.repository

import at.binaryibk.schnitzel.model.Subject
import at.binaryibk.schnitzel.model.Team
import org.springframework.data.jpa.repository.JpaRepository

interface TeamRepository : JpaRepository<Team, String> {
    fun existsByName(name: String): Boolean
    fun findAllBySubjectAndChallengeNotNull(subject: Subject):List<Team>
}