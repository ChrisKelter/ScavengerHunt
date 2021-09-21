package at.binaryibk.schnitzel.service

import at.binaryibk.schnitzel.model.Subject
import at.binaryibk.schnitzel.repository.SubjectRepository
import org.springframework.data.repository.findByIdOrNull
import org.springframework.stereotype.Service

@Service
class SubjectService(private val repository: SubjectRepository) {
    fun findById(id:Long) = repository.findByIdOrNull(id)
    fun findAll(): MutableList<Subject> = repository.findAll()
    fun create(subject: Subject) = repository.save(Subject(subject.name))
    fun create(name: String) = repository.save(Subject(name))
    fun update(subject: Subject) = repository.save(subject)
    fun remove(id: Long)  = findById(id)?.let { repository.delete(it) }
}
