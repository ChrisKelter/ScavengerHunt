using Schnitzel.Data.Model;

namespace Schnitzel.Controllers.Dto;

public record TeamResponseDto(string Name, string Id, string AccessCode, List<string> Members, TeamStatus status)
{
    public TeamResponseDto(Team team) : this(
        team.Name,
        team.Id,
        team.AccessCode,
        team.Members
            .Select(m => m.UserName)
            .OrderBy(m => m)
            .ToList(),
        team.Status
    )
    {
    }
}

public record TeamCreateRequest(string Name);

public record TeamJoinRequest(string AccessCode);