package at.binaryibk.schnitzel.model

import javax.persistence.*

@Entity
class Challenge(
    @Id
    val username: String,

    @ManyToMany(cascade = [CascadeType.ALL], fetch = FetchType.EAGER)
    @OrderColumn()
    val places: List<Place>,

    var current: Int = 0
)

val Challenge.currentPlace get() = if (isCompleted) null else places[current]

val Challenge.isCompleted get() = current >= places.size

val Challenge.totalCount get() = places.size

val Challenge.completedPlaces get() = places.subList(0, current)


