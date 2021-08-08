package at.binaryibk.schnitzel.service

import at.binaryibk.schnitzel.config.JwtConfig
import at.binaryibk.schnitzel.model.RefreshToken
import at.binaryibk.schnitzel.model.User
import at.binaryibk.schnitzel.repository.RefreshTokenRepository
import org.springframework.data.repository.findByIdOrNull
import org.springframework.stereotype.Service
import java.security.SecureRandom
import java.time.Instant
import java.time.temporal.ChronoUnit
import java.util.*


@Service
class RefreshTokenService(
    private val repository: RefreshTokenRepository,
    private val config: JwtConfig,
) {
    fun delete(refreshToken: String) = repository.deleteById(refreshToken)

    /**
     * Returns the user of a valid refresh token, otherwise throws
     */
    @Throws(InvalidRefreshTokenException::class, RefreshExpiredException::class)
    fun getUser(refreshToken: String): User {
        val token = repository.findByIdOrNull(refreshToken) ?: throw InvalidRefreshTokenException()
        if (token.expireDate.before(Date.from(Instant.now()))) {
            throw RefreshExpiredException()
        }
        return token.user
    }

    /**
     * Creates and saves a refreshToken for a given [user]
     */
    fun create(user: User): String {
        val expireDate = Date.from(Instant.now().plus(config.refreshToken.validity, ChronoUnit.DAYS))
        val tokenString = generateTokenString()
        val refreshToken = RefreshToken(tokenString, user, expireDate)
        return repository.save(refreshToken).token
    }

    private fun generateTokenString(): String {
        val randomBytes = ByteArray(config.refreshToken.length)
        SecureRandom().nextBytes(randomBytes)
        return String(Base64.getEncoder().encode(randomBytes))
    }

}


