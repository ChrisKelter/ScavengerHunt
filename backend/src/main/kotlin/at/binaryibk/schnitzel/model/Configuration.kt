package at.binaryibk.schnitzel.model

import com.fasterxml.jackson.annotation.JsonIgnore
import org.hibernate.annotations.ColumnDefault
import org.hibernate.annotations.GenericGenerator
import java.io.Serializable
import javax.persistence.*

@Entity
class Configuration(
    @Id
    @GeneratedValue()
    var id: Long = 0L,
    var challengeActivated: Boolean = false,
    val minScore: Int = 10,
    val maxScore: Int = 20,
    val timestepMinutes: Int = 1,
    val schnatz: Int = 40,
) : Serializable


