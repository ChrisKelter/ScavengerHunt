package at.binaryibk.schnitzel.repository

import at.binaryibk.schnitzel.model.Subject
import org.springframework.data.jpa.repository.JpaRepository

interface SubjectRepository : JpaRepository<Subject, Long>{
    fun findByName(name:String) : Subject?
}