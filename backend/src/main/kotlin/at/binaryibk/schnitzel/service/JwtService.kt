package at.binaryibk.schnitzel.util

import at.binaryibk.schnitzel.model.UserRole
import io.jsonwebtoken.Claims
import io.jsonwebtoken.JwtException
import io.jsonwebtoken.Jwts
import io.jsonwebtoken.SignatureAlgorithm
import io.jsonwebtoken.security.Keys
import logger
import org.springframework.beans.factory.annotation.Value
import org.springframework.security.core.GrantedAuthority
import org.springframework.stereotype.Component
import org.springframework.stereotype.Service
import java.util.*


/**
 * JWTTokenUtil is responsible for performing JWT operations.
 */
@Service
class JwtService(
    /**
     * access token validity in minutes
     */
    @Value("\${jwt.accesstoken.validity:30}")
    private val jwtValidity: Long
) {
    private val key = Keys.secretKeyFor(SignatureAlgorithm.HS256)
    private val jwtParser = Jwts.parserBuilder().setSigningKey(key).build()

    /**
     * Generates and returns token for user with given [username] and [roles].
     */
    fun generateToken(username: String, roles: Collection<GrantedAuthority>): String {
        val claims = mutableMapOf("roles" to roles)
        val now = System.currentTimeMillis()
        return Jwts.builder()
            .setClaims(claims)
            .setSubject(username)
            .setIssuedAt(Date(now))
            .setExpiration(Date(now + jwtValidity * 60 * 1000))
            .signWith(key)
            .compact()
    }

    /**
     * Parses a token and returns a Parsed token if valid and not expired.
     * Returns null if the token signature is invalid or token is otherwise malformed.
     */
    fun parseToken(token: String): ParsedToken? {
        try {
            val claims: Claims = jwtParser.parseClaimsJws(token).body
            val expiration = claims.expiration
            if (expiration.before(Date())) {
                logger.info("expired")
                return null
            }
            val username = claims.subject
            val roles = claims.get("roles", ArrayList::class.java).map { s -> UserRole.valueOf(s as String) }
            return ParsedToken(username, roles)
        } catch (e: JwtException) {
            logger.warn(e)
            return null
        }
    }

}

class ParsedToken(val username: String, val roles: List<UserRole>)