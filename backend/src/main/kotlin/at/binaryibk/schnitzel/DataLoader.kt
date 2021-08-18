package at.binaryibk.schnitzel

import at.binaryibk.schnitzel.model.Place
import at.binaryibk.schnitzel.model.Subject
import at.binaryibk.schnitzel.model.UserRole
import at.binaryibk.schnitzel.service.PlaceService
import at.binaryibk.schnitzel.service.SubjectService
import at.binaryibk.schnitzel.service.UserService
import org.springframework.boot.ApplicationArguments
import org.springframework.boot.ApplicationRunner
import org.springframework.stereotype.Component

@Component
class DataLoader(private val userService: UserService, private val placeService: PlaceService, private val subjectService: SubjectService) : ApplicationRunner {
    override fun run(args: ApplicationArguments?) {

        if(subjectService.findAll().isEmpty()){
            subjectService.create(Subject("Informatik"))
            subjectService.create(Subject("Mathemathik"))
            subjectService.create(Subject("Biologie"))
            subjectService.create(Subject("Physik"))
        }
        val subject = subjectService.findAll().first()

        if (!userService.exists("admin")) {
            userService.create("admin", "Passwd1!", subject.id,  roles = mutableSetOf(UserRole.USER, UserRole.ADMIN))
        }
        if (placeService.findAll().isEmpty()) {
            ('a'..'f').forEach { name ->
                placeService.create(Place("Ort $name", "Beschreibung für Ort $name", "$name", subject,name == 'a'))
            }
        }
    }
}