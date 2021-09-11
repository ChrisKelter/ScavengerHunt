package at.binaryibk.schnitzel.controller

import at.binaryibk.schnitzel.dto.UserDTO
import at.binaryibk.schnitzel.model.User
import at.binaryibk.schnitzel.service.AuthService
import at.binaryibk.schnitzel.service.UserService
import org.springframework.web.bind.annotation.*
import org.springframework.web.util.HtmlUtils
import java.time.LocalDateTime

@RestController
@RequestMapping("api/admin/user")
class UserController(val userService: UserService) {
    @GetMapping
    fun all(): List<User> = userService.all()

    @PostMapping
    fun create(@RequestBody createUser: UserDTO): User {
        return this.userService.create(createUser)
    }

    @PutMapping
    fun update(@RequestBody updateUser: UserDTO): User {
        return  this.userService.update(updateUser)
    }

    @DeleteMapping
    fun delete(@RequestParam username: String) {
        this.userService.remove(username)
    }
}
