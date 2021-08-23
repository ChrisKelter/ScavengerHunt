package at.binaryibk.schnitzel.repository

import at.binaryibk.schnitzel.model.Place
import org.springframework.data.jpa.repository.JpaRepository

interface PlaceRepository : JpaRepository<Place, String>{
    fun findBySubjectId(subjectId: Long): Set<Place>
}
