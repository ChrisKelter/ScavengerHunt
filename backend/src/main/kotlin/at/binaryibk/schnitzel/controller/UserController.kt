package at.binaryibk.schnitzel.controller

import at.binaryibk.schnitzel.model.User
import at.binaryibk.schnitzel.service.AuthService
import at.binaryibk.schnitzel.service.UserService
import org.springframework.web.bind.annotation.GetMapping
import org.springframework.web.bind.annotation.RequestMapping
import org.springframework.web.bind.annotation.RequestParam
import org.springframework.web.bind.annotation.RestController
import org.springframework.web.util.HtmlUtils
import java.time.LocalDateTime

@RestController
@RequestMapping("api/admin/user")
class UserController(val userService: UserService) {
    @GetMapping
    fun all(): List<User> = userService.all()
}
