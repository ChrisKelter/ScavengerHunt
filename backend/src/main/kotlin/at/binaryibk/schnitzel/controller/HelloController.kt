package at.binaryibk.schnitzel.controller

import org.springframework.web.bind.annotation.GetMapping
import org.springframework.web.bind.annotation.RequestMapping
import org.springframework.web.bind.annotation.RequestParam
import org.springframework.web.bind.annotation.RestController
import java.time.LocalDateTime
import org.springframework.web.util.HtmlUtils

@RestController
@RequestMapping("api")
class HelloController {
    @GetMapping("hello")
    fun hello(@RequestParam(defaultValue = "Anon") name: String) =
        "Hello ${HtmlUtils.htmlEscape(name.trim())}, the time is ${LocalDateTime.now()}"
}
