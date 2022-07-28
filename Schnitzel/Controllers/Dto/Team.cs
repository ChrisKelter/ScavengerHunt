using Schnitzel.Data.Model;

namespace Schnitzel.Controllers.Dto;

public record TeamResponseDto(string TeamName, string TeamId, string AccessCode, List<string> Members)
{
    public TeamResponseDto(Team team) : this(
        team.Name,
        team.Id,
        team.AccessCode,
        team.Members
            .Select(m => m.UserName)
            .OrderBy(m => m)
            .ToList()
    )
    {
    }
}

public record TeamCreateRequest(string Name);
public record TeamJoinRequest(string AccessCode);