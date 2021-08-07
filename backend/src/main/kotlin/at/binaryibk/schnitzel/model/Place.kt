package at.binaryibk.schnitzel.model

import org.hibernate.annotations.ColumnDefault
import java.io.Serializable
import javax.persistence.Column
import javax.persistence.Entity
import javax.persistence.GeneratedValue
import javax.persistence.Id

@Entity
data class Place(
    @Id
    @GeneratedValue
    val id: Long,

    @Column(unique = true)
    val name: String,

    val description: String,

    @Column(unique = true)
    val qr: String,

    @ColumnDefault("false")
    val isLast: Boolean = false,
) : Serializable {
    override fun equals(other: Any?) = when {
        this === other -> true
        javaClass != other?.javaClass -> false
        else -> id == (other as Place).id
    }

    override fun hashCode(): Int = id.hashCode()
}