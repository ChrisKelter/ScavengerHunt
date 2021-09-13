package at.binaryibk.schnitzel.controller

import at.binaryibk.schnitzel.dto.UserDTO
import at.binaryibk.schnitzel.model.User
import at.binaryibk.schnitzel.service.AuthService
import at.binaryibk.schnitzel.service.UserService
import com.fasterxml.jackson.databind.ObjectMapper
import com.fasterxml.jackson.module.kotlin.readValue
import org.springframework.web.bind.annotation.*


@RestController
@RequestMapping("api/admin/user")
class UserController(val userService: UserService, val objectMapper: ObjectMapper) {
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

    @DeleteMapping("/list")
    fun deleteList(@RequestParam usernames: String) {
        val usernamesList: List<String> = objectMapper.readValue(usernames)
        usernamesList.forEach { this.userService.remove(it) }
    }
}
