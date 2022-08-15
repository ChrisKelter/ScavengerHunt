using System.Security.Cryptography;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Schnitzel.Data.Model;
using Schnitzel.Hubs;

namespace Schnitzel.Manager.impl;

public class TeamManager : ITeamManager
{
    private readonly IContextManager _contextManager;
    private readonly IHubContext<TeamHub, ITeamHub> _hub;
    private readonly ILogger<TeamManager> _logger;

    public TeamManager(IContextManager contextManager, ILogger<TeamManager> logger, IHubContext<TeamHub, ITeamHub> hub)
    {
        _contextManager = contextManager;
        _logger = logger;
        _hub = hub;
    }

    public async Task<Team?> Create(string teamName, ApplicationUser creator)
    {
        if (NameTaken(teamName))
        {
            _logger.LogInformation("{} tried to create a team with existing name {}", creator.UserName, teamName);
            return null;
        }

        await _contextManager.DbContext.Entry(creator).Reference(u => u.Subject).LoadAsync();

        if (await Load(creator) != null)
        {
            _logger.LogInformation("User already in team -> leaving");
            await Leave(creator);
        }

        var team = new Team
        {
            Name = teamName,
            AccessCode = GenerateUniqueAccessCode(),
            Subject = creator.Subject
        };
        team.Members.Add(creator);

        var result = await _contextManager.Create(team);
        if (result.Succeeded) return team;
        _logger.LogError("Could not create team: {}", result);
        return null;
    }
    
    public async Task<Team?> Join(string accessCode, ApplicationUser user)
    {
        var team = await _contextManager.DbContext.Team.FirstOrDefaultAsync(t => t.AccessCode == accessCode);
        if (team is null) return null;

        await LoadSubject(user);

        if (team.Subject != user.Subject)
        {
            _logger.LogInformation("{}({}) tried to join team {} in other subject {}", user.UserName, user.Subject.Name,
                team.Name, team.Subject.Name);
            return null;
        }

        var currentTeam = await Load(user);
        if (team == currentTeam)
        {
            _logger.LogInformation("User tried to join team they are already in");
            return team;
        }

        if (currentTeam != null)
        {
            _logger.LogInformation("User already in team -> leaving");
            await Leave(user);
        }

        team.Members.Add(user);
        var result = await _contextManager.Update(team);
        if (!result.Succeeded)
        {
            _logger.LogError("could not join team: {}", result);
            return null;
        }

        await _hub.Clients.Group(team.Id).MembershipChanged();
        return team;
    }

    public async Task<bool> Leave(ApplicationUser user)
    {
        var team = await Load(user);
        if (team is null) return false;
        var removed = team.Members.Remove(user);

        var result = await _contextManager.Update(team);
        if (!result.Succeeded)
        {
            _logger.LogError("could not leave team: {}", result.Errors.ToString());
            return false;
        }

        if (!removed) return false;

        if (team.Status == TeamStatus.Lobby && team.Members.Count == 0)
        {
            _logger.LogInformation("Team {} is empty and only ever came to lobby -> deleting", team.Name);
            await _contextManager.Remove(team);
        }

        await _hub.Clients.Group(team.Id).MembershipChanged();
        return removed;
    }

    public async Task<Team?> Load(ApplicationUser user)
    {
        await _contextManager.DbContext.Entry(user).Reference(u => u.Team).LoadAsync();
        return user.Team;
    }

    public async Task JoinHub(ApplicationUser user, string connectionId)
    {
        var team = await Load(user);
        if (team is null)
        {
            _logger.LogWarning("{} tried to join team hub without being in a team", user.UserName);
            return;
        }

        await _hub.Groups.AddToGroupAsync(connectionId, team.Id);
        _logger.LogInformation("{} joined team hub for team {} ({})", user.UserName, team.Name, team.Id);
    }

    private bool NameTaken(string teamName)
    {
        return _contextManager.DbContext.Team
            .Any(t => t.Name == teamName);
    }

    // TODO: Should this be done this way, or with auto-include or by using the subject-manager?
    private async Task LoadSubject(ApplicationUser user) 
    {
        await _contextManager.DbContext.Entry(user).Reference(u => u.Subject).LoadAsync();
    }

    private string GenerateUniqueAccessCode()
    {
        while (true)
        {
            var accessCode = RandomNumberGenerator.GetInt32(100000, 1000000).ToString();
            if (!_contextManager.DbContext.Team.Any(t => t.AccessCode == accessCode)) return accessCode;
        }
    }
}