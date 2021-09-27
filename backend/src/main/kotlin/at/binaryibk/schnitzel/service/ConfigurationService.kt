package at.binaryibk.schnitzel.service

import at.binaryibk.schnitzel.model.Configuration
import at.binaryibk.schnitzel.repository.ConfigurationRepository
import org.springframework.http.HttpStatus
import org.springframework.stereotype.Service
import org.springframework.web.server.ResponseStatusException

@Service
class ConfigurationService(private val repository: ConfigurationRepository) {
    fun load(): Configuration = repository.findFirstBy() ?: Configuration()
    fun save(configuration: Configuration) = repository.save(configuration)

    fun checkChallengeActive() {
        if (load().challengeActivated) return
        else throw ResponseStatusException(HttpStatus.CONFLICT, "Die Schnitzeljagd hat noch nicht gestarted!")
    }
}
