package at.binaryibk.schnitzel.service

import at.binaryibk.schnitzel.controller.InvalidInputException
import at.binaryibk.schnitzel.dto.RegisterRequest
import at.binaryibk.schnitzel.dto.UserDTO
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
class UserService(
    private val repository: UserRepository,
    private val subjectService: SubjectService,
    private val passwordEncoder: PasswordEncoder
) :
    UserDetailsService {
    fun create(request: RegisterRequest, isAdmin: Boolean = false): User {
        if (request.password.length < 6) throw InvalidInputException("password too short")
        if (request.username.isEmpty()) throw InvalidInputException("username required")
        if (exists(request.username)) throw InvalidInputException("user already exists")

        val subject =
            subjectService.findById(request.subjectId) ?: throw InvalidInputException("Subject does not exist")

        val encodedPassword = passwordEncoder.encode(request.password)

        val roles = if (isAdmin) mutableSetOf(UserRole.USER, UserRole.ADMIN) else mutableSetOf(UserRole.USER)

        val user = User(
            request.username,
            encodedPassword,
            request.firstName,
            request.lastName,
            request.email,
            request.mobile,
            subject,
            roles
        )

        return repository.save(user)
    }

    fun create(request: UserDTO, isAdmin: Boolean = false): User {
        if (request.password.isNullOrBlank() || request.password.length < 6) throw InvalidInputException("password too short")
        if (request.username.isEmpty()) throw InvalidInputException("username required")
        if (exists(request.username)) throw InvalidInputException("user already exists")

        val subject =
            subjectService.findById(request.subject.id) ?: throw InvalidInputException("Subject does not exist")

        val encodedPassword = passwordEncoder.encode(request.password)

        val roles = if (isAdmin) mutableSetOf(UserRole.USER, UserRole.ADMIN) else mutableSetOf(UserRole.USER)

        val user = User(
            request.username,
            encodedPassword,
            request.firstName,
            request.lastName,
            request.email,
            request.mobile,
            subject,
            roles
        )

        return repository.save(user)
    }

    fun update(request: UserDTO): User {
        val user = find(request.username) ?: throw InvalidInputException("User with username does not exist")

        val subject =
            subjectService.findById(request.subject.id) ?: throw InvalidInputException("Subject does not exist")

        user.firstName = request.firstName
        user.lastName = request.lastName
        user.email = request.email
        user.mobile = request.mobile
        user.subject = subject
        user.roles = request.roles as MutableSet<UserRole>

        if (!request.password.isNullOrEmpty()) {
            user.encodedPassword = passwordEncoder.encode(request.password)
        }

        return repository.save(user);
    }

    fun remove(username: String) {
        val user = find(username) ?: throw InvalidInputException("User with username does not exist")
        repository.delete(user);
    }

    fun exists(username: String) = repository.existsById(username)
    fun find(username: String?) = repository.findByIdOrNull(username)
    fun require(username: String) = find(username) ?: throw UsernameNotFoundException(username)
    override fun loadUserByUsername(username: String?): UserDetails = username?.let {
        return require(username).toUserDetails()
    } ?: throw UsernameNotFoundException(username)
    fun all() = repository.findAll()
}

fun User.toUserDetails() =
    org.springframework.security.core.userdetails.User(username, encodedPassword, enabled, true, true, true, roles)
