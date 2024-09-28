using Microsoft.EntityFrameworkCore;
using Schnitzel.Data.Model;

namespace Schnitzel.Manager.impl;

public class ConfigurationManager : IConfigurationManager
{
    private readonly IContextManager _contextManager;
    private readonly IApplicationUserManager _userManager;

    public ConfigurationManager(IContextManager contextManager, IApplicationUserManager userManager)
    {
        _contextManager = contextManager;
        _userManager = userManager;
    }
    
    public async Task<Configuration?> Load()
    {
        if (await Exists()) return await _contextManager.DbContext.Configuration.FirstOrDefaultAsync();

        var configuration = new Configuration
        {
            Active = false,
            MinPoints = 5,
            MaxPoints = 10,
            DifferencePoints = 2,
            MaxPlayers = 3
        };
        var success =  await Create(configuration);
        if (success.Succeeded) return configuration;
        return null;
    }
    
    

    private async Task<ManagerResult> Create(Configuration configuration)
    {
        if (await Exists()) return ManagerResult.Failed("a configuration exists already");
        return await _contextManager.Create(configuration);
    }

    private async Task<bool> Exists()
    {
        return await _contextManager.DbContext.Configuration.AnyAsync();
    }

    public Task<ManagerResult> Update(Configuration configuration)
    {
        return _contextManager.Update(configuration);
    }

    public async Task ResetGame()
    {
        // Remove all place points (count begins for alle teams with max. value of config)
        var placePoints = await _contextManager.DbContext.PlacePoints.ToListAsync();
        foreach (var placePoint in placePoints)
        {
            await _contextManager.Remove(placePoint);
        }
        
        // Remove all place capture (reset statistics)
        var placeCaptures = await _contextManager.DbContext.PlaceCapture.ToListAsync();
        foreach (var placeCapture in placeCaptures)
        {
            await _contextManager.Remove(placeCapture);
        }
        // Remove all teams
        var teams = await _contextManager.DbContext.Team.ToListAsync();
        foreach (var team in teams)
        {
            await _contextManager.Remove(team);
        }
        // Remove all users that are not Admins
        var users = await _userManager.All();
        foreach (var user in users)
        {
            var roles = await _userManager.GetRoles(user);
            if (!roles.Contains("Admin"))
            {
                await _userManager.Remove(user);
            }
        }
    }
}