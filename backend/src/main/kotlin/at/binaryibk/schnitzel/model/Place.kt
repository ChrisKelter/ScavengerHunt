package at.binaryibk.schnitzel.model

import org.hibernate.annotations.ColumnDefault
import java.io.Serializable
import javax.persistence.*

@Entity
class Place(
    @Column(unique = true)
    var name: String,

    var description: String,

    @Column(unique = true)
    var qr: String,

    @ManyToOne
    var subject: Subject,

    @ColumnDefault("false")
    var isLast: Boolean = false,

    @Id
    @GeneratedValue
    var id: Long = 0L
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