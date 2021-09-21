package at.binaryibk.schnitzel.dto

import at.binaryibk.schnitzel.model.Team

class ScoreBoardEntry(val team: String, val score: Int) {
    constructor(team: Team) : this(team.name, team.challenge?.score ?: 0)
}
