package at.binaryibk.schnitzel.service

import at.binaryibk.schnitzel.model.Place
import at.binaryibk.schnitzel.model.Subject
import at.binaryibk.schnitzel.repository.PlaceRepository
import org.springframework.stereotype.Service

@Service
class PlaceService(val repository: PlaceRepository) {
    fun findAll(): List<Place> = repository.findAll()
    fun findBySubject(subject: Subject) = findBySubject(subject.id)
    fun findBySubject(subjectId: Long) = repository.findBySubjectIdOrSubjectNull(subjectId)
    fun create(place: Place) = repository.save(place)
    fun delete(id: String) = repository.deleteById(id)

}
