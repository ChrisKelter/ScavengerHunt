package at.binaryibk.schnitzel.controller

import at.binaryibk.schnitzel.dto.TeamResponse
import at.binaryibk.schnitzel.service.TeamService
import org.springframework.web.bind.annotation.*

@RestController
@RequestMapping("api/team")
class TeamController(private val teamService: TeamService) {

    @PostMapping
    fun create(@RequestParam name: String): TeamResponse {
        val team = teamService.create(name)
        return TeamResponse(team)
    }

    @PutMapping
    fun join(@RequestParam id: String): TeamResponse {
        val team = teamService.join(id)
        return TeamResponse(team)
    }
}