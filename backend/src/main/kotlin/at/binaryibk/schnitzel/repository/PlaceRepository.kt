package at.binaryibk.schnitzel.repository

import at.binaryibk.schnitzel.model.Place
import org.springframework.data.jpa.repository.JpaRepository
import org.springframework.stereotype.Repository

@Repository
interface PlaceRepository : JpaRepository<Place, Long>