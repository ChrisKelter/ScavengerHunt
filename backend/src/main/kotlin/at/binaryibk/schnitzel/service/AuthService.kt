package at.binaryibk.schnitzel.service

import at.binaryibk.schnitzel.dto.AuthData
import at.binaryibk.schnitzel.model.User
import at.binaryibk.schnitzel.model.UserRole
import at.binaryibk.schnitzel.util.JWTTokenUtil
import logger
import org.springframework.http.HttpStatus
import org.springframework.security.access.prepost.PreAuthorize
import org.springframework.security.authentication.AuthenticationManager
import org.springframework.security.authentication.BadCredentialsException
import org.springframework.security.authentication.DisabledException
import org.springframework.security.authentication.UsernamePasswordAuthenticationToken
import org.springframework.security.core.AuthenticationException
import org.springframework.security.core.context.SecurityContextHolder
import org.springframework.stereotype.Service
import org.springframework.web.server.ResponseStatusException

@Service
class AuthService constructor(
        private val authenticationManager: AuthenticationManager,
        private val userService: UserService,
        private val refreshTokenService: RefreshTokenService,
        private val tokenUtil: JWTTokenUtil
) {

    fun authenticate(username: String, password: String): AuthData {
        val accessToken = authenticateViaSpringSecurity(username, password)
        val user = userService.require(username)
        val refreshToken = refreshTokenService.create(user)
        logger.info("$username authenticated")
        return AuthData(accessToken, refreshToken)
    }

    fun refresh(refreshToken: String): AuthData {
        if (!refreshTokenService.exists(refreshToken)) {
            throw InvalidRefreshTokenException()
        }
        if (!refreshTokenService.valid(refreshToken)) {
            throw RefreshExpiredException()
        }
        val user = refreshTokenService.getUser(refreshToken)
        val accessToken = tokenUtil.generateToken(user.username, user.roles)
        val newRefreshToken = refreshTokenService.create(user)
        refreshTokenService.delete(refreshToken)
        logger.info("${user.username} refreshed authentication")

        return AuthData(accessToken, newRefreshToken)
    }

    @PreAuthorize("isAuthenticated()")
    fun current(): User {
        val username = SecurityContextHolder.getContext().authentication.name ?: throw SecurityException()
        return userService.require(username)
    }


    /**
     * Using the Spring Authentication Manager to authenticate the username and password.
     * Returns a new JWT if authentication was successful.
     * @param username for authentication
     * @param password for authentication
     * @return JWT token
     * @throws DisabledException if user is disabled
     * @throws BadCredentialsException if username and / or password are wrong
     */
    @Throws(DisabledException::class, BadCredentialsException::class)
    private fun authenticateViaSpringSecurity(username: String, password: String): String {
        // if authentication was successful update security context
        SecurityContextHolder.getContext().authentication =
                authenticationManager.authenticate(UsernamePasswordAuthenticationToken(username, password))
        val roles: Set<UserRole> = userService.require(username).roles
        return tokenUtil.generateToken(username, roles)
    }
}

fun AuthenticationManager.validate(username: String, password: String): Boolean {
    return try {
        this.authenticate(UsernamePasswordAuthenticationToken(username, password)) != null
    } catch (e: AuthenticationException) {
        false
    }
}

class InvalidAccessTokenException : ResponseStatusException(HttpStatus.UNAUTHORIZED, "The accesstoken is invalid")
class InvalidRefreshTokenException : ResponseStatusException(HttpStatus.UNAUTHORIZED, "The refreshtoken is invalid")
class RefreshExpiredException : ResponseStatusException(HttpStatus.UNAUTHORIZED, "The refreshtoken has already expired")
