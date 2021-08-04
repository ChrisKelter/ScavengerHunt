package at.binaryibk.schnitzel.util

import java.security.MessageDigest
import java.util.*


fun ByteArray.md5String() = MessageDigest.getInstance("MD5").digest(this).joinToString("") { String.format("%02X", it) }

fun String.toBase64() = String(Base64.getEncoder().encode(toByteArray()))
