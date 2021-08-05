package at.binaryibk.schnitzel.controller

import at.binaryibk.schnitzel.dto.AuthResponse
import at.binaryibk.schnitzel.service.AuthService
import at.binaryibk.schnitzel.service.UserService
import org.springframework.http.HttpStatus
import org.springframework.web.bind.annotation.*
import org.springframework.web.server.ResponseStatusException

@RestController
@RequestMapping("auth")
class AuthController(private val userService: UserService, private val authenticationService: AuthService) {

    @PostMapping("register")
    fun register(@RequestBody request: RegisterRequest) =
        userService.create(request.username, request.password)

    @PostMapping("refresh")
    fun refresh(@RequestParam refreshToken: String): AuthResponse =
        authenticationService.refresh(refreshToken)

}

data class RegisterRequest(val username: String, val password: String)

open class InvalidInputException(message: String = "Invalid Input") :
    ResponseStatusException(HttpStatus.UNPROCESSABLE_ENTITY, message)
