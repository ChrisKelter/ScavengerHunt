namespace Schnitzel.Controllers.Dto;

public record ScoreBoardEntry(string Name, int Score, int Rank);

public record DetailedScoreboardEntry(string Name, int Score, int Rank, IEnumerable<string> Members, string TeamId ) :
    ScoreBoardEntry(Name, Score, Rank);