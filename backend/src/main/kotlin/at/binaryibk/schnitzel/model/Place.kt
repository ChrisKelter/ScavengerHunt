package at.binaryibk.schnitzel.model

import java.io.Serializable
import javax.persistence.*

@Entity
data class Place(
    @Id
    @GeneratedValue
    val id: Long,

    @Column(unique = true)
    val name: String,

    @Column(unique = true)
    val qr: String
) : Serializable