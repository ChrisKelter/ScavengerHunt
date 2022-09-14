using Microsoft.EntityFrameworkCore;
using Schnitzel.Data.Model;

namespace Schnitzel.Manager.impl;

public class ConfigurationManager : IConfigurationManager
{
    private readonly IContextManager _contextManager;

    public ConfigurationManager(IContextManager contextManager)
    {
        _contextManager = contextManager;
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
}