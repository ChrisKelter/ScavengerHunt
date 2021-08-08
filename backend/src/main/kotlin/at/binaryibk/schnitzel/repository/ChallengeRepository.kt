package at.binaryibk.schnitzel.repository

import at.binaryibk.schnitzel.model.Challenge
import org.springframework.data.jpa.repository.JpaRepository
import org.springframework.stereotype.Repository

@Repository
interface ChallengeRepository : JpaRepository<Challenge, String>