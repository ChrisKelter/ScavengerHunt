package at.binaryibk.schnitzel.controller

import at.binaryibk.schnitzel.service.ChallengeService
import org.springframework.web.bind.annotation.*

@RestController
@RequestMapping("api/challenge")
class ChallengeController(private val challengeService: ChallengeService) {
    @GetMapping
    fun status() = challengeService.status()

    @PostMapping
    fun handIn(@RequestBody request: HandInRequest) = challengeService.handIn(request.qr)

    @PutMapping
    fun start() = challengeService.start()
}

data class HandInRequest(val qr: String)
