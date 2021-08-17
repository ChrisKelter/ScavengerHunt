package at.binaryibk.schnitzel.controller

import at.binaryibk.schnitzel.service.TeamService
import org.springframework.web.bind.annotation.*

@RestController
@RequestMapping("api/team")
class TeamController(private val teamService: TeamService) {

    @PostMapping
    fun create() = teamService.create()

    @PutMapping
    fun join(@RequestParam teamId: String) = teamService.join(teamId)
}