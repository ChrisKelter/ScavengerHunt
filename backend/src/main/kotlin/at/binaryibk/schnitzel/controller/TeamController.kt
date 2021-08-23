package at.binaryibk.schnitzel.controller

import at.binaryibk.schnitzel.dto.TeamResponse
import at.binaryibk.schnitzel.service.TeamService
import org.springframework.web.bind.annotation.*

@RestController
@RequestMapping("api/team")
class TeamController(private val teamService: TeamService) {

    @PostMapping
    fun create(@RequestBody name: String): TeamResponse {
        val team = teamService.create(name)
        return TeamResponse(team)
    }

    @PutMapping
    fun join(@RequestBody id: String): TeamResponse {
        val team = teamService.join(id)
        return TeamResponse(team)
    }

    @GetMapping
    fun getCurrent():TeamResponse{
        return TeamResponse(teamService.getCurrent())
    }

    @DeleteMapping
    fun leave() {
        teamService.leave()
    }
}
