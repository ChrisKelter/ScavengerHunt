package at.binaryibk.schnitzel.model

import java.io.Serializable
import javax.persistence.Entity
import javax.persistence.GeneratedValue
import javax.persistence.Id

@Entity
class Subject(
    var name: String,
    @Id
    @GeneratedValue
    val id: Long = 0L
) : Serializable {
    override fun equals(other: Any?): Boolean {
        if (this === other) return true
        if (javaClass != other?.javaClass) return false

        other as Subject

        if (id != other.id) return false

        return true
    }

    override fun hashCode() = id.hashCode()
}