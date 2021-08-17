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
            subjectService.create(Subject(1, "Informatik"))
        }
        val subject = subjectService.findAll().first()

        if (!userService.exists("admin")) {
            userService.create("admin", "Passwd1!", subject.id,  roles = mutableSetOf(UserRole.USER, UserRole.ADMIN))
        }
        if (placeService.findAll().isEmpty()) {
            ('a'..'f').forEachIndexed { id, name ->
                placeService.create(Place(id + 1L, "Ort $name", "Beschreibung für Ort $name", "$name", subject,name == 'a'))
            }
        }
    }
}