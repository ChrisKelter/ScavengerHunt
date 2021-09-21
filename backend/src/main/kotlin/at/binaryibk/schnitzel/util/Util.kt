package at.binaryibk.schnitzel.util

import java.security.SecureRandom
import kotlin.streams.asSequence

fun secureRandomString(length: Int): String {
    val chars = ('A'..'Z') + ('a'..'z') + ('0'..'9')
    return SecureRandom()
        .ints(length.toLong(), 0, chars.size)
        .asSequence()
        .map { chars[it] }
        .joinToString( "" )
}