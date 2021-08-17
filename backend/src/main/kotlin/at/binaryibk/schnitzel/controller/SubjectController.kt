package at.binaryibk.schnitzel.controller

import at.binaryibk.schnitzel.model.Subject
import at.binaryibk.schnitzel.service.SubjectService
import org.springframework.web.bind.annotation.*

@RestController
class SubjectController(private val subjectService: SubjectService) {
    @GetMapping("api/public/subject")
    fun load(): MutableList<Subject> = subjectService.findAll()

    @PostMapping("api/admin/subject")
    fun create(@RequestBody name:String) = subjectService.create(name)

    @PutMapping("api/admin/subject")
    fun update(@RequestBody subject: Subject) = subjectService.update(subject)
}