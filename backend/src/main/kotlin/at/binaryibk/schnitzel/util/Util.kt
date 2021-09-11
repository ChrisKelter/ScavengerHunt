package at.binaryibk.schnitzel.util

import java.security.SecureRandom
import java.util.*

fun secureRandomString(length: Int) : String{
    val randomBytes = ByteArray(length)
    SecureRandom().nextBytes(randomBytes)
    return String(Base64.getUrlEncoder().encode(randomBytes))
}