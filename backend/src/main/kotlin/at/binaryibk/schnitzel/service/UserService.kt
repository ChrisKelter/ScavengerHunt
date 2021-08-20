package at.binaryibk.schnitzel.service

import at.binaryibk.schnitzel.controller.InvalidInputException
import at.binaryibk.schnitzel.model.User
import at.binaryibk.schnitzel.model.UserRole
import at.binaryibk.schnitzel.repository.UserRepository
import org.springframework.data.repository.findByIdOrNull
import org.springframework.security.core.userdetails.UserDetails
import org.springframework.security.core.userdetails.UserDetailsService
import org.springframework.security.core.userdetails.UsernameNotFoundException
import org.springframework.security.crypto.password.PasswordEncoder
import org.springframework.stereotype.Service

@Service
class UserService(private val repository: UserRepository, private val subjectService: SubjectService, private val passwordEncoder: PasswordEncoder) :
    UserDetailsService {
    fun create(username: String, password: String, subjectId: Long, roles: MutableSet<UserRole> = mutableSetOf(UserRole.USER)): User {
        if (password.length < 6) throw InvalidInputException("password too short")
        if (username.isEmpty()) throw InvalidInputException("username required")
        if (exists(username)) throw InvalidInputException("user already exists")

        val subject = subjectService.findById(subjectId) ?: throw InvalidInputException("Subject does not exist")

        val encodedPassword = passwordEncoder.encode(password)

        val user = User(username, encodedPassword, "", "", subject, roles)

        return repository.save(user)
    }

    fun exists(username: String) = repository.existsById(username)
    fun find(username: String?) = repository.findByIdOrNull(username)
    fun require(username: String) = find(username) ?: throw UsernameNotFoundException(username)
    override fun loadUserByUsername(username: String?): UserDetails = username?.let {
        return require(username).toUserDetails()
    } ?: throw UsernameNotFoundException(username)
}

fun User.toUserDetails() =
    org.springframework.security.core.userdetails.User(username, encodedPassword, enabled, true, true, true, roles)
