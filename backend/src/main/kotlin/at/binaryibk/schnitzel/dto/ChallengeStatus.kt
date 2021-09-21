package at.binaryibk.schnitzel.dto

import at.binaryibk.schnitzel.model.*


data class ChallengeStatus(
    val currentName: String?,
    val currentDescription: String?,
    val completedPlaces: List<String>,
    val total: Int,
    val isCompleted: Boolean,
    val teamId: String,
    val state: State,
    val score: Int,
) {
    constructor(challenge: Challenge, teamId: String) : this(
        challenge.currentPlace?.name,
        challenge.currentPlace?.description,
        challenge.completedPlaces.map(Place::name),
        challenge.totalCount,
        challenge.isCompleted,
        teamId,
        challenge.state,
        challenge.score
    )
}


