package at.binaryibk.schnitzel.service

import at.binaryibk.schnitzel.model.Place
import at.binaryibk.schnitzel.repository.PlaceRepository
import org.springframework.stereotype.Service

@Service
class PlaceService(val repo: PlaceRepository) {
    fun findAll(): List<Place> = repo.findAll()
    fun create(place: Place) = repo.save(place)
    fun delete(id: Long) = repo.deleteById(id)
}