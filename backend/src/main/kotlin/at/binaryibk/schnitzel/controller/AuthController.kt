package at.binaryibk.schnitzel.controller

import at.binaryibk.schnitzel.dto.*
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
        userService.create(request)

    @PostMapping("refresh")
    fun refresh(@RequestBody refreshToken: String): AuthResponse =
        authenticationService.refresh(refreshToken)

    @PostMapping("requestPasswordReset")
    fun requestPasswordReset(@RequestBody request: RequestPasswordReset) =
        userService.requestPasswordReset(request.username)

    @PostMapping("resetPassword")
    fun resetPassword(@RequestBody passwordReset: PasswordReset) =
        userService.resetPassword(passwordReset)

}

open class InvalidInputException(message: String = "Invalid Input") :
    ResponseStatusException(HttpStatus.UNPROCESSABLE_ENTITY, message)
