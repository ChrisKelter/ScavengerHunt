package at.binaryibk.schnitzel.dto

import at.binaryibk.schnitzel.model.Subject
import at.binaryibk.schnitzel.model.Team
import at.binaryibk.schnitzel.model.User

class TeamResponse(
    val name: String,
    val users: List<String>,
    val subject: Subject,
    val id: String
) {
    constructor(team: Team) : this(
        team.name,
        team.users.map(User::username),
        team.subject,
        team.id
    )
}