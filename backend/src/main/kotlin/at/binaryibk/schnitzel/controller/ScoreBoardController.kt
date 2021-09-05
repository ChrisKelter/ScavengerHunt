package at.binaryibk.schnitzel.controller

import at.binaryibk.schnitzel.service.ScoreBoardService
import org.springframework.web.bind.annotation.GetMapping
import org.springframework.web.bind.annotation.RequestMapping
import org.springframework.web.bind.annotation.RequestParam
import org.springframework.web.bind.annotation.RestController

@RestController
@RequestMapping("api/scoreboard")
class ScoreBoardController(val scoreBoardService: ScoreBoardService) {
    @GetMapping
    fun scoreboard(@RequestParam(required = false) subjectId: Long? = null) = scoreBoardService.scoreBoard(subjectId)
}
