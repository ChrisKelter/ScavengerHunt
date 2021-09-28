package at.binaryibk.schnitzel.model

import java.io.Serializable
import java.util.*
import javax.persistence.*

@Entity
class Challenge(
    @ManyToMany(cascade = [CascadeType.PERSIST], fetch = FetchType.EAGER)
    @OrderColumn
    val places: List<Place>,

    var current: Int = 0,

    @Enumerated(EnumType.STRING)
    var state: State = State.LOBBY,

    @Id
    @GeneratedValue
    val id: Long = 0L,

    @Temporal(TemporalType.TIMESTAMP)
    var startTime: Date? = null,

    @ElementCollection
    @OrderColumn
    @Temporal(TemporalType.TIMESTAMP)
    val completionTimes: MutableList<Date?> = arrayOfNulls<Date>(places.size).toMutableList(),

    var bonusFound:Boolean = false,

    var score: Int = 0,
) : Serializable {
        override fun equals(other: Any?): Boolean {
        if (this === other) return true
        if (javaClass != other?.javaClass) return false

        other as Challenge

        if (id != other.id) return false

        return true
    }

    override fun hashCode() = id.hashCode()
}

val Challenge.currentPlace get() = if (isCompleted) null else places[current]

val Challenge.isCompleted get() = current >= places.size

val Challenge.totalCount get() = places.size

val Challenge.completedPlaces get() = places.subList(0, current)

enum class State {
    LOBBY, PLACE, FINISHED;
}


