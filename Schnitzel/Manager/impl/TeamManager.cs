using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using Schnitzel.Data.Model;

namespace Schnitzel.Manager.impl;

class TeamManager : ITeamManager
{
    private readonly IContextManager _contextManager;
    private readonly ILogger<TeamManager> _logger;

    public TeamManager(IContextManager contextManager, ILogger<TeamManager> logger)
    {
        _contextManager = contextManager;
        _logger = logger;
    }

    public async Task<Team?> Create(string teamName, ApplicationUser creator)
    {
        await LeaveIfNecessary(creator);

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

        await LeaveIfNecessary(user);
        
        team.Members.Add(user);
        var result = await _contextManager.Update(team);
        if(result.Succeeded) return team;

        _logger.LogError("could not join team: {}", result);
        return null;
    }

    public async Task<bool> Leave(ApplicationUser user)
    {
        var team = await Load(user);
        if (team is null) return false;
        var removed =  team.Members.Remove(user);
        
        var result = await _contextManager.Update(team);
        if(result.Succeeded) return removed;
        _logger.LogError("could not leave team: {}", result.Errors.ToString());
        return false;
    }

    public async Task<Team?> Load(ApplicationUser user)
    {
        await _contextManager.DbContext.Entry(user).Reference(u=>u.Team).LoadAsync();
        return user.Team;
    }

    private async Task LeaveIfNecessary(ApplicationUser user)
    {
        if (await Load(user) is not null)
        {
            _logger.LogInformation("User already in team -> leaving");
            await Leave(user);
        }
    }

    private string GenerateUniqueAccessCode()
    {
        while (true)
        {
            var accessCode = RandomNumberGenerator.GetInt32(100000, 1000000).ToString();
            if (!_contextManager.DbContext.Team.Any(t => t.AccessCode == accessCode))
            {
                return accessCode;
            }
        }
    }
}