package at.binaryibk.schnitzel.service

import at.binaryibk.schnitzel.model.RefreshToken
import at.binaryibk.schnitzel.model.User
import at.binaryibk.schnitzel.repository.RefreshTokenRepository
import org.springframework.beans.factory.annotation.Value
import org.springframework.data.repository.findByIdOrNull
import org.springframework.stereotype.Service
import java.security.SecureRandom
import java.time.Instant
import java.time.temporal.ChronoUnit
import java.util.*


@Service
class RefreshTokenService(
    private val repository: RefreshTokenRepository,
    @Value("\${jwt.refreshtoken.length:64}")
    private var tokenLength: Int,
    @Value("\${jwt.refreshtoken.validityDays:30}")
    private var validityDays: Long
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
        val expireDate = Date.from(Instant.now().plus(validityDays, ChronoUnit.DAYS))
        val tokenString = generateTokenString()
        val refreshToken = RefreshToken(tokenString, user, expireDate)
        return repository.save(refreshToken).token
    }

    private fun generateTokenString(): String {
        val randomBytes = ByteArray(tokenLength)
        SecureRandom().nextBytes(randomBytes)
        return String(Base64.getEncoder().encode(randomBytes))
    }

}


