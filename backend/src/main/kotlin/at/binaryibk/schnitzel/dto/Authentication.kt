package at.binaryibk.schnitzel.dto

data class AuthResponse(val accessToken: String, val refreshToken: String)
data class RefreshRequest(val refreshToken: String)
data class RegisterRequest(val username: String, val password: String, val subjectId: Long)