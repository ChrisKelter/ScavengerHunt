package at.binaryibk.schnitzel.controller

import at.binaryibk.schnitzel.model.Configuration
import at.binaryibk.schnitzel.service.ConfigurationService
import org.springframework.web.bind.annotation.*

@RestController
@RequestMapping("api/admin/config")
class ConfigurationController(val service: ConfigurationService) {
    @GetMapping
    fun load() = service.load()

    @PostMapping
    fun save(@RequestBody configuration: Configuration) = service.save(configuration)
}
