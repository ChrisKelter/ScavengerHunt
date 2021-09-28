package at.binaryibk.schnitzel

import at.binaryibk.schnitzel.dto.RegisterRequest
import at.binaryibk.schnitzel.model.Configuration
import at.binaryibk.schnitzel.model.Place
import at.binaryibk.schnitzel.model.Subject
import at.binaryibk.schnitzel.model.UserRole
import at.binaryibk.schnitzel.service.ConfigurationService
import at.binaryibk.schnitzel.service.PlaceService
import at.binaryibk.schnitzel.service.SubjectService
import at.binaryibk.schnitzel.service.UserService
import at.binaryibk.schnitzel.util.secureRandomString
import logger
import org.springframework.boot.ApplicationArguments
import org.springframework.boot.ApplicationRunner
import org.springframework.core.env.Environment
import org.springframework.stereotype.Component

@Component
class DataLoader(
    private val userService: UserService,
    private val placeService: PlaceService,
    private val subjectService: SubjectService,
    private val configurationService: ConfigurationService,
    private val environment: Environment,
) : ApplicationRunner {
    override fun run(args: ApplicationArguments?) {

        configurationService.save(Configuration())
        val subject = createSubjects()

        if (environment.activeProfiles.any { it?.contentEquals("prod") == true }) {
            createAdmin(subject, secureRandomString(16))
        } else {
            val password = "Passwd1!"
            createAdmin(subject, password)
            createTestData(subject, password)
        }
    }

    private fun createSubjects(): Subject {
        if (subjectService.findAll().isEmpty()) {
            subjectService.create(Subject("Informatik"))
            subjectService.create(Subject("Mathemathik"))
            subjectService.create(Subject("Physik"))
            logger.info("No subjects present. Created initial subjects")
        }
        return subjectService.findAll().first()
    }

    private fun createAdmin(subject: Subject, password: String) {
        if (userService.all().none { it.roles.contains(UserRole.ADMIN) }) {
            userService.create(
                RegisterRequest("admin", password, subject.id, "Admin", "Istator", "admin@example.com", "1234556"),
                isAdmin = true
            )
            logger.info("No admin present. Created new admin with password $password")
        }
    }

    private fun createTestData(subject: Subject, password: String) {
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
        logger.info("Loaded initial test data ")
    }
}
