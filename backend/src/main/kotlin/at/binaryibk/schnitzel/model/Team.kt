package at.binaryibk.schnitzel.model

import org.hibernate.annotations.GenericGenerator
import java.io.Serializable
import javax.persistence.*

@Entity
class Team(
    @ManyToOne
    val subject: Subject,

    @OneToMany(mappedBy = "team", cascade = [CascadeType.ALL])
    val users: MutableSet<User> = mutableSetOf(),

    @OneToOne(cascade = [CascadeType.ALL],orphanRemoval = true)
    var challenge: Challenge? = null,

    @Id
    @GeneratedValue(generator = "UUID")
    @GenericGenerator(name = "UUID", strategy = "org.hibernate.id.UUIDGenerator")
    val id: String = "",
) : Serializable {
    override fun equals(other: Any?): Boolean {
        if (this === other) return true
        if (javaClass != other?.javaClass) return false

        other as Team

        if (id != other.id) return false

        return true
    }

    override fun hashCode() = id.hashCode()
}