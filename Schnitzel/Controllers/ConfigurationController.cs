using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Schnitzel.Data.Model;
using Schnitzel.Manager;

namespace Schnitzel.Controllers;

[Authorize]
[Route("api/[controller]")]  
[ApiController]  
public class ConfigurationController : ControllerBase
{
    private readonly IConfigurationManager _configurationManager;

    public ConfigurationController(IConfigurationManager configurationManager)
    {
        _configurationManager = configurationManager;
    }
    
    [HttpGet]
    public async Task<ActionResult> Get()
    {
        var config = await _configurationManager.Load();
        if (config is null) return BadRequest();
        return Ok(config);
    }

    [Authorize(Roles = UserRoles.Admin)]
    [HttpPost]
    public async Task<ActionResult> Update([FromBody] Configuration rawConfig)
    {
        var config = await _configurationManager.Load();
        if (config is null) return BadRequest();

        config.Active = rawConfig.Active;
        config.DifferencePoints = rawConfig.DifferencePoints;
        config.MaxPoints = rawConfig.MaxPoints;
        config.MinPoints = rawConfig.MinPoints;
        config.InactiveChallengeText = rawConfig.InactiveChallengeText;

        var res = await _configurationManager.Update(config);
        if (res.Succeeded) return Ok(config);
        return BadRequest();
    }
}