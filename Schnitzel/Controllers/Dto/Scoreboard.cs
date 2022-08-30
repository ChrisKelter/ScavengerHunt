namespace Schnitzel.Controllers.Dto;


public record ScoreBoardEntry(string Name, int Score);
public record DetailedScoreboardEntry(string Name, int Score, IEnumerable<string> Members);
