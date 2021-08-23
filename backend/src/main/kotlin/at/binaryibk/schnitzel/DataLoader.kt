package at.binaryibk.schnitzel

import at.binaryibk.schnitzel.dto.RegisterRequest
import at.binaryibk.schnitzel.model.Place
import at.binaryibk.schnitzel.model.Subject
import at.binaryibk.schnitzel.service.PlaceService
import at.binaryibk.schnitzel.service.SubjectService
import at.binaryibk.schnitzel.service.UserService
import org.springframework.boot.ApplicationArguments
import org.springframework.boot.ApplicationRunner
import org.springframework.core.env.Environment
import org.springframework.stereotype.Component

@Component
class DataLoader(
    private val userService: UserService,
    private val placeService: PlaceService,
    private val subjectService: SubjectService,
    private val environment: Environment
) : ApplicationRunner {
    override fun run(args: ApplicationArguments?) {
        if (environment.activeProfiles.any { it?.contentEquals("prod") == true })
            return

        if (subjectService.findAll().isEmpty()) {
            subjectService.create(Subject("Informatik"))
            subjectService.create(Subject("Mathemathik"))
            subjectService.create(Subject("Biologie"))
            subjectService.create(Subject("Physik"))
        }
        val subject = subjectService.findAll().first()

        val password = "Passwd1!"
        if (!userService.exists("admin")) {
            userService.create(
                RegisterRequest("admin", password, subject.id, "Admin", "Istator", "admin@example.com", "1234556"),
                isAdmin = true
            )
        }
        if (!userService.exists("max")) {
            userService.create(
                RegisterRequest("max", password, subject.id, "Max", "Mustermann", "max@example.com", "1234556")
            )
        }
        if (!userService.exists("susi")) {
            userService.create(
                RegisterRequest("susi", password, subject.id, "Susi", "Kaufgern", "susi@example.com", "1234556")
            )
        }

        if (placeService.findAll().isEmpty()) {
            ('a'..'f').forEach { name ->
                placeService.create(Place("Ort $name", "Beschreibung für Ort $name", subject, name == 'a'))
            }
        }
    }
}
