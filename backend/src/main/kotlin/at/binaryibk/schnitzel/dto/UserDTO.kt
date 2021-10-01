package at.binaryibk.schnitzel.dto

import at.binaryibk.schnitzel.model.Subject
import at.binaryibk.schnitzel.model.UserRole


data class UserDTO(
    val username: String,
    val firstName: String,
    val lastName: String,
    val subject: Subject,
    val email: String,
    val mobile: String,
    val password: String?,
    val roles: Set<UserRole>?,
    val checked: Boolean = false
) {
}
