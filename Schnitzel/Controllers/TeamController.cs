using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Schnitzel.Controllers.Dto;
using Schnitzel.Manager;

namespace Schnitzel.Controllers;

[Authorize]
[Route("api/[controller]")]
[ApiController]
public class TeamController : ControllerBase
{
    private readonly ITeamManager _teamManager;
    private readonly IApplicationUserManager _userManager;

    public TeamController(ITeamManager teamManager, IApplicationUserManager userManager)
    {
        _teamManager = teamManager;
        _userManager = userManager;
    }

    [HttpGet]
    public async Task<ActionResult<TeamResponseDto?>> Get()
    {
        var user = await _userManager.RequireCurrentUser(User);
        var team = await _teamManager.Load(user);
        return team != null ? new TeamResponseDto(team) : null;
    }

    [HttpPost]
    public async Task<ActionResult<TeamResponseDto>> Create(string teamName)
    {
        var user = await _userManager.RequireCurrentUser(User);
        var team = await _teamManager.Create(teamName, user);
        return team != null ? new TeamResponseDto(team) : BadRequest("Team already exists");
    }

    [HttpPut]
    public async Task<ActionResult<TeamResponseDto>> Join(string accessCode)
    {
        var user = await _userManager.RequireCurrentUser(User);
        var team = await _teamManager.Join(accessCode, user);
        return team != null ? new TeamResponseDto(team) : BadRequest("Invalid access code");
    }

    [HttpDelete]
    public async Task<ActionResult> Leave()
    {
        var user = await _userManager.RequireCurrentUser(User);
        return await _teamManager.Leave(user) ? Ok() : BadRequest("You are not in a team");
    }
}