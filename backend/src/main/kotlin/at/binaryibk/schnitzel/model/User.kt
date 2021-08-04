package at.binaryibk.schnitzel.model

import com.fasterxml.jackson.annotation.JsonIgnore
import org.hibernate.annotations.ColumnDefault
import org.springframework.security.core.GrantedAuthority
import org.springframework.security.crypto.password.PasswordEncoder
import java.io.Serializable
import javax.persistence.*


@Entity
class User(
    @Id
    var username: String = "",
    @JsonIgnore
    var encodedPassword: String = "",

    @Enumerated(EnumType.STRING)
    @ElementCollection(fetch = FetchType.EAGER)
    @CollectionTable(name = "user_roles")
    var roles: MutableSet<UserRole> = mutableSetOf(),

    @ColumnDefault("true")
    var enabled: Boolean = true,
) : Serializable {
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