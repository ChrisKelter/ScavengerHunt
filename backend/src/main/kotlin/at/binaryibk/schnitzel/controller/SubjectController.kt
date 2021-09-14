package at.binaryibk.schnitzel.controller

import at.binaryibk.schnitzel.model.Subject
import at.binaryibk.schnitzel.service.SubjectService
import org.springframework.web.bind.annotation.*

@RestController
class SubjectController(private val subjectService: SubjectService) {
    @GetMapping("api/public/subject")
    fun load(): MutableList<Subject> = subjectService.findAll()

    @PostMapping("api/admin/subject")
    fun create(@RequestBody subject: Subject) = subjectService.create(subject)

    @PutMapping("api/admin/subject")
    fun update(@RequestBody subject: Subject) = subjectService.update(subject)

    @DeleteMapping("api/admin/subject")
    fun delete(@RequestParam id: Long) = subjectService.remove(id)
}
