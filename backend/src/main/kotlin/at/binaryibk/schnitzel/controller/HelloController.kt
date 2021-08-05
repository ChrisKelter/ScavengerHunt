package at.binaryibk.schnitzel.controller

import at.binaryibk.schnitzel.service.AuthService
import org.springframework.web.bind.annotation.GetMapping
import org.springframework.web.bind.annotation.RequestMapping
import org.springframework.web.bind.annotation.RequestParam
import org.springframework.web.bind.annotation.RestController
import org.springframework.web.util.HtmlUtils
import java.time.LocalDateTime

@RestController
@RequestMapping("api")
class HelloController(val authService: AuthService) {
    @GetMapping("hello")
    fun hello(@RequestParam(required = false) name: String?): String {
        val displayName = HtmlUtils.htmlEscape(name ?: authService.current().username).trim()
        return "Hello $displayName, the time is ${LocalDateTime.now()}"
    }
}
