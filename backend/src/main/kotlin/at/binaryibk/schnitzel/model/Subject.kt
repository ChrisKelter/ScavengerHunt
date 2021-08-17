package at.binaryibk.schnitzel.model

import javax.persistence.Entity
import javax.persistence.GeneratedValue
import javax.persistence.Id
import javax.persistence.OneToMany

@Entity
class Subject (
    @Id
    @GeneratedValue
    val id: Long,
    val name: String,
    @OneToMany
    val places: MutableSet<Place> = mutableSetOf()
){
    override fun equals(other: Any?): Boolean {
        if (this === other) return true
        if (javaClass != other?.javaClass) return false

        other as Subject

        if (id != other.id) return false

        return true
    }

    override fun hashCode() = id.hashCode()
}