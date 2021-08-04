package at.binaryibk.schnitzel.service

import at.binaryibk.schnitzel.model.RefreshToken
import at.binaryibk.schnitzel.model.User
import at.binaryibk.schnitzel.repository.RefreshTokenRepository
import at.binaryibk.schnitzel.util.toBase64
import org.springframework.beans.factory.annotation.Value
import org.springframework.stereotype.Service
import java.io.Serializable
import java.security.SecureRandom
import java.time.Instant
import java.time.temporal.ChronoUnit
import java.util.*
import javax.persistence.*


@Service
class RefreshTokenService(private val repository: RefreshTokenRepository,
                          @Value("\${jwt.refreshtoken.length:10}") private var tokenLength: Int,
                          @Value("\${jwt.refreshtoken.validityDays:30}") private var validityDays: Long
) {
    fun delete(refreshToken: String) = repository.deleteById(refreshToken)
    fun exists(refreshToken: String): Boolean = repository.existsByToken(refreshToken)
    fun getUser(refreshToken: String): User = repository.findByToken(refreshToken).user
    private fun save(refreshToken: RefreshToken) = repository.save(refreshToken)

    /**
     * Creates and saves a refreshToken for a given [user]
     */
    fun create(user: User): String {
        val expireDate = Date.from(Instant.now().plus(validityDays, ChronoUnit.DAYS))
        val refreshToken = generateToken(user, expireDate)
        return save(refreshToken).token
    }


    /**
     * Generates a base64 encoded refresh token with username, expire date and random string
     */
    private fun generateToken(user: User, expireDate: Date): RefreshToken {
        val rawToken = user.username + randomString(tokenLength) + expireDate.time
        return RefreshToken(rawToken.toBase64(), user, expireDate)
    }

    private fun randomString(len: Int): String {
        val bytes = ByteArray(len)
        SecureRandom().nextBytes(bytes)
        return String(bytes)
    }

    fun valid(refreshToken: String): Boolean {
        val token = repository.findByToken(refreshToken)
        return token.expireDate.after(Date.from(Instant.now()))
    }
}


