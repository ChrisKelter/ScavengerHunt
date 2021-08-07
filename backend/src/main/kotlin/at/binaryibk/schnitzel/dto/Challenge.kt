package at.binaryibk.schnitzel.dto


data class ChallengeStatus(
    val currentName: String?,
    val currentDescription: String?,
    val completedPlaces: List<String>,
    val total: Int,
    val isCompleted:Boolean,
)
