package at.binaryibk.schnitzel.model

import com.fasterxml.jackson.annotation.JsonIgnore
import org.hibernate.annotations.ColumnDefault
import org.springframework.security.core.GrantedAuthority
import java.io.Serializable
import javax.persistence.*


@Entity
class User(
    @Id
    var username: String,
    @JsonIgnore
    var encodedPassword: String,
    var firstName: String,
    var lastName: String,
    var email: String,
    var mobile: String,

    @ManyToOne
    var subject: Subject,

    @Enumerated(EnumType.STRING)
    @ElementCollection(fetch = FetchType.EAGER)
    var roles: MutableSet<UserRole>,

    @ColumnDefault("true")
    var enabled: Boolean = true,

    @ColumnDefault("true")
    var checked: Boolean = false,

    @JsonIgnore
    @ManyToOne(fetch = FetchType.EAGER,cascade = [CascadeType.ALL])
    var team: Team? = null

) : Serializable {
    var resetToken: String? = null

    override fun equals(other: Any?): Boolean = when {
        this === other -> true
        javaClass != other?.javaClass -> false
        else -> username == (other as User).username
    }

    override fun hashCode(): Int {
        return username.hashCode()
    }
}

enum class UserRole : GrantedAuthority {
    ADMIN, USER;

    override fun getAuthority() = name
}
