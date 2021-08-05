package at.binaryibk.schnitzel.service

import at.binaryibk.schnitzel.dto.AuthResponse
import at.binaryibk.schnitzel.model.User
import at.binaryibk.schnitzel.util.JwtService
import at.binaryibk.schnitzel.util.ParsedToken
import logger
import org.springframework.http.HttpStatus
import org.springframework.security.access.prepost.PreAuthorize
import org.springframework.security.core.context.SecurityContextHolder
import org.springframework.stereotype.Service
import org.springframework.web.server.ResponseStatusException

@Service
class AuthService(
    private val userService: UserService,
    private val refreshTokenService: RefreshTokenService,
    private val tokenUtil: JwtService
) {
    /**
     * Tries to refresh the tokens.
     * Throws if the refresh token is invalid.
     */
    fun refresh(refreshToken: String): AuthResponse {
        val user = refreshTokenService.getUser(refreshToken)
        val authResponse = generateTokens(user)
        refreshTokenService.delete(refreshToken)
        logger.info("${user.username} refreshed authentication")
        return authResponse
    }

    /**
     * Retrieves the current [User] from the security context
     */
    @PreAuthorize("isFullyAuthenticated()")
    fun current(): User {
        val username = SecurityContextHolder.getContext().authentication.name ?: throw SecurityException()
        return userService.require(username)
    }

    /**
     * Generates tokens for a [User] identified by the [username].
     * Throws if no user with given username exists.
     */
    fun generateTokens(username: String): AuthResponse {
        val user = userService.require(username)
        return generateTokens(user)
    }

    private fun generateTokens(user: User): AuthResponse {
        val accessToken = generateAccessToken(user)
        val refreshToken = generateRefreshToken(user)
        return AuthResponse(accessToken, refreshToken)
    }

    private fun generateRefreshToken(user: User) = refreshTokenService.create(user)

    private fun generateAccessToken(user: User) = tokenUtil.generateToken(user.username, user.roles)

    fun validateAccessToken(token: String): ParsedToken? {
        return tokenUtil.parseToken(token)
    }
}


class InvalidRefreshTokenException : ResponseStatusException(HttpStatus.UNAUTHORIZED, "The refreshtoken is invalid")
class RefreshExpiredException : ResponseStatusException(HttpStatus.UNAUTHORIZED, "The refreshtoken has already expired")
