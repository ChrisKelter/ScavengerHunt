package at.binaryibk.schnitzel.dto

import at.binaryibk.schnitzel.model.Place

data class ChallengeStatus(
    val current: Place?,
    val completed: List<Place>,
    val total: Int,
)