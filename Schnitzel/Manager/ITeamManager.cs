using Schnitzel.Controllers;
using Schnitzel.Data.Model;

namespace Schnitzel.Manager;

public interface ITeamManager
{
    Task<Team?> Create(string teamName, ApplicationUser creator);
    Task<Team?> Join(string accessCode, ApplicationUser user);
    Task<bool> Leave(ApplicationUser user);
    Task<Team?> Load(ApplicationUser user);
}