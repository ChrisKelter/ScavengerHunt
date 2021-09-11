package at.binaryibk.schnitzel.dto

data class AuthResponse(val accessToken: String, val refreshToken: String)
data class RefreshRequest(val refreshToken: String)
data class RegisterRequest(val username: String,
                           val password: String,
                           val subjectId: Long,
                           val firstName: String,
                           val lastName: String,
                           val email: String,
                           val mobile: String
                           )

data class PasswordReset(val token:String, val password: String, val username: String)

data class RequestPasswordReset(val username: String)