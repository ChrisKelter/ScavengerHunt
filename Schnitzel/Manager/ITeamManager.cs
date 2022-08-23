using Schnitzel.Data.Model;

namespace Schnitzel.Manager;

public interface ITeamManager
{
    Task<Result<Team>> Create(string teamName, ApplicationUser creator);
    Task<Result<Team>> Join(string accessCode, ApplicationUser user);
    Task<Result> Leave(ApplicationUser user);
    Task<Team?> Load(ApplicationUser user);
    Task JoinHub(ApplicationUser user, string connectionId);
}