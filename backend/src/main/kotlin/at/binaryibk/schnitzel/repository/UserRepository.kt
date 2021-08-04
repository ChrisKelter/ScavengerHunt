package at.binaryibk.schnitzel.repository

import at.binaryibk.schnitzel.model.User
import org.springframework.data.jpa.repository.JpaRepository
import org.springframework.stereotype.Repository

@Repository
interface UserRepository : JpaRepository<User, String>
