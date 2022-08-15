using Microsoft.AspNetCore.SignalR;

namespace Schnitzel.Hubs;

public class ScoreboardHub : Hub<IScoreboardHub>
{
}

public interface IScoreboardHub
{
    Task Updated(string subjectId);
}