package at.binaryibk.schnitzel.model

import java.io.Serializable
import java.util.*
import javax.persistence.*

@Entity
data class RefreshToken(
    @Id
    @Column(unique = true)
    val token: String,
    @OneToOne
    val user: User,
    @Temporal(TemporalType.TIMESTAMP)
    val expireDate: Date
) : Serializable
