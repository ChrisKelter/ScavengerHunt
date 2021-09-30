package at.binaryibk.schnitzel.repository

import at.binaryibk.schnitzel.model.Place
import org.springframework.data.jpa.repository.JpaRepository

interface PlaceRepository : JpaRepository<Place, String>{
    fun findBySubjectIdOrSubjectNull(subjectId: Long):Set<Place>
}
