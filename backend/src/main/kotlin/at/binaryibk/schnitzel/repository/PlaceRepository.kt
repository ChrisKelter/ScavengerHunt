package at.binaryibk.schnitzel.repository

import at.binaryibk.schnitzel.model.Place
import at.binaryibk.schnitzel.model.Subject
import org.springframework.data.jpa.repository.JpaRepository

interface PlaceRepository : JpaRepository<Place, Long>{
    fun findBySubjectId(subjectId: Long): Set<Place>
}