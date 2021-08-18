package at.binaryibk.schnitzel.controller

import at.binaryibk.schnitzel.dto.AuthResponse
import at.binaryibk.schnitzel.service.AuthService
import at.binaryibk.schnitzel.service.UserService
import org.springframework.http.HttpStatus
import org.springframework.web.bind.annotation.PostMapping
import org.springframework.web.bind.annotation.RequestBody
import org.springframework.web.bind.annotation.RequestMapping
import org.springframework.web.bind.annotation.RestController
import org.springframework.web.server.ResponseStatusException

@RestController
@RequestMapping("auth")
class AuthController(private val userService: UserService, private val authenticationService: AuthService) {

    @PostMapping("register")
    fun register(@RequestBody request: RegisterRequest) =
        userService.create(request.username, request.password, request.subjectId)

    @PostMapping("refresh")
    fun refresh(@RequestBody refreshRequest: RefreshRequest): AuthResponse =
        authenticationService.refresh(refreshRequest.refreshToken)

}

data class RefreshRequest(val refreshToken: String)
data class RegisterRequest(val username: String, val password: String, val subjectId: Long)

open class InvalidInputException(message: String = "Invalid Input") :
    ResponseStatusException(HttpStatus.UNPROCESSABLE_ENTITY, message)
