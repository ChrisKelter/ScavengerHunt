package at.binaryibk.schnitzel.config

import org.springframework.boot.context.properties.ConfigurationProperties
import org.springframework.boot.context.properties.ConstructorBinding

@ConstructorBinding
@ConfigurationProperties(prefix = "jwt")
class JwtConfig(
    val refreshToken: RefreshToken = RefreshToken(),
    val accessToken: AccessToken = AccessToken()
) {
    class RefreshToken(
        val validity: Long = 30,
        val length: Int = 64
    )

    class AccessToken(
        val validity: Long = 30
    )
}

@ConstructorBinding
@ConfigurationProperties(prefix = "challenge")
class ChallengeConfig(
    val baseScore: Int = 10,
    val maxTimeBonus: Int = 10,
)

@ConstructorBinding
@ConfigurationProperties(prefix = "mail")
class MailConfig(
    val host: String,
    val username: String = "",
    val password: String = "",
    val port: Int = 587,
    val fromMail: String,
    val fromName: String,
)

@ConstructorBinding
@ConfigurationProperties(prefix = "frontend")
class FrontendConfig(
    val resetUrl: String
)
