package at.binaryibk.schnitzel.service

import at.binaryibk.schnitzel.model.Subject
import at.binaryibk.schnitzel.repository.SubjectRepository
import org.springframework.data.repository.findByIdOrNull
import org.springframework.stereotype.Service

@Service
class SubjectService(private val repository: SubjectRepository) {
    fun findById(id:Long) = repository.findByIdOrNull(id)
    fun findAll() = repository.findAll()
    fun create(subject: Subject) = repository.save(subject)
}