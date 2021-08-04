package at.binaryibk.schnitzel

import org.springframework.boot.autoconfigure.SpringBootApplication
import org.springframework.boot.runApplication

@SpringBootApplication
class SchnitzelApplication

fun main(args: Array<String>) {
	runApplication<SchnitzelApplication>(*args)
}
