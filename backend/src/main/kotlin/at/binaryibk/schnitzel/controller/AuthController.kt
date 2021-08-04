package at.binaryibk.schnitzel.controller

import at.binaryibk.schnitzel.dto.AuthData
import at.binaryibk.schnitzel.dto.UserRequest
import at.binaryibk.schnitzel.service.AuthService
import at.binaryibk.schnitzel.service.UserService
import logger
import org.springframework.http.HttpStatus
import org.springframework.web.bind.annotation.*
import org.springframework.web.server.ResponseStatusException

@RestController
@RequestMapping("auth")
class AuthController(private val userService: UserService, private val authenticationService: AuthService) {

    @PostMapping("register")
    fun register(@RequestBody request: UserRequest) = userService.create(request.username, request.password)


    @PostMapping("login")
    fun login(@RequestBody request: UserRequest): AuthData {
        return authenticationService.authenticate(request.username, request.password)
    }

    @PostMapping("refresh")
    fun refresh(@RequestParam refreshToken: String): AuthData {
        logger.debug("refreshing with $refreshToken")
        return authenticationService.refresh(refreshToken)
    }

}


open class InvalidInputException(message: String="Invalid Input") : ResponseStatusException(HttpStatus.UNPROCESSABLE_ENTITY, message)
