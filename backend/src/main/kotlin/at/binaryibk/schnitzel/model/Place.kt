package at.binaryibk.schnitzel.model

import org.hibernate.annotations.ColumnDefault
import java.io.Serializable
import javax.persistence.*

@Entity
class Place(
    @Id
    @GeneratedValue
    val id: Long,

    @Column(unique = true)
    val name: String,

    val description: String,

    @Column(unique = true)
    val qr: String,

    @ManyToOne
    val subject: Subject,

    @ColumnDefault("false")
    val isLast: Boolean = false,
) : Serializable {
    override fun equals(other: Any?): Boolean {
        if (this === other) return true
        if (javaClass != other?.javaClass) return false

        other as Place

        if (id != other.id) return false

        return true
    }
    override fun hashCode() = id.hashCode()
}