package at.binaryibk.schnitzel.service

import at.binaryibk.schnitzel.model.Configuration
import at.binaryibk.schnitzel.repository.ConfigurationRepository
import org.springframework.stereotype.Service

@Service
class ConfigurationService(private val repository: ConfigurationRepository) {
    fun load(): Configuration = repository.findFirstBy() ?: Configuration()
    fun save(configuration: Configuration) = repository.save(configuration)
}
