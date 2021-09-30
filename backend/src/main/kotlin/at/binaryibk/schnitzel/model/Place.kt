package at.binaryibk.schnitzel.model

import org.hibernate.annotations.ColumnDefault
import org.hibernate.annotations.GenericGenerator
import java.io.Serializable
import javax.persistence.*

@Entity
class Place(
    @Column(unique = true)
    var name: String,

    var description: String,

    @ManyToOne
    var subject: Subject? = null,

    @ColumnDefault("false")
    var isLast: Boolean = false,

    @ColumnDefault("false")
    var isBonus: Boolean = false,

    @Id
    @GeneratedValue(generator = "UUID")
    @GenericGenerator(name = "UUID", strategy = "org.hibernate.id.UUIDGenerator")
    var id: String = ""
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
