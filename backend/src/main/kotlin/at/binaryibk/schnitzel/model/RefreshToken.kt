package at.binaryibk.schnitzel.model

import org.hibernate.Hibernate
import java.io.Serializable
import java.util.*
import javax.persistence.*

@Entity
class RefreshToken(
    @Id
    @Column(unique = true)
    val token: String,
    @OneToOne
    val user: User,
    @Temporal(TemporalType.TIMESTAMP)
    val expireDate: Date
) : Serializable {
    override fun equals(other: Any?) = when {
        this === other -> true
        javaClass!=other?.javaClass -> false
        else -> {
            other as RefreshToken
            token == other.token
        }
    }

    override fun hashCode() = token.hashCode()
}
