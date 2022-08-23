using Microsoft.AspNetCore.SignalR;

namespace Schnitzel.Hubs;

public class TeamHub : Hub<ITeamHub>
{
}

public interface ITeamHub
{
    Task MembershipChanged();
    Task LocationFound();
    Task StatusChanged();
}