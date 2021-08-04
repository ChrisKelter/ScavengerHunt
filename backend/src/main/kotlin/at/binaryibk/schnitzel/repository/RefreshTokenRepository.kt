package at.binaryibk.schnitzel.repository

import at.binaryibk.schnitzel.model.RefreshToken
import org.springframework.data.jpa.repository.JpaRepository

interface RefreshTokenRepository : JpaRepository<RefreshToken, String> {
    fun existsByToken(token: String): Boolean
    fun findByToken(token: String): RefreshToken
}