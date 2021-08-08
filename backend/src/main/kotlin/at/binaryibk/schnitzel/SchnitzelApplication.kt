package at.binaryibk.schnitzel

import org.springframework.boot.autoconfigure.SpringBootApplication
import org.springframework.boot.context.properties.ConfigurationPropertiesScan
import org.springframework.boot.runApplication
import springfox.documentation.swagger2.annotations.EnableSwagger2

@SpringBootApplication
@EnableSwagger2
@ConfigurationPropertiesScan("at.binaryibk.schnitzel.config")

class SchnitzelApplication

fun main(args: Array<String>) {
    runApplication<SchnitzelApplication>(*args)
}
