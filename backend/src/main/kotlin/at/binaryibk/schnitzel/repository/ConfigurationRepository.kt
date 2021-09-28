package at.binaryibk.schnitzel.repository

import at.binaryibk.schnitzel.model.Configuration
import org.springframework.data.jpa.repository.JpaRepository

interface ConfigurationRepository : JpaRepository<Configuration, Long> {
    fun findFirstBy() : Configuration?
}