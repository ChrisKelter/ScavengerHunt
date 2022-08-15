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

    /// <summary>
    /// Gets the current team of the authorized user. Returns null if the player is not in a team.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<TeamResponseDto?>> Current()
    {
        var user = await _userManager.RequireCurrentUser(User);
        var team = await _teamManager.Load(user);
        return team != null ? new TeamResponseDto(team) : null;
    }

    /// <summary>
    /// Create a new team.
    /// </summary>
    /// <param name="request">The team creation request containing the name of the team</param>
    [HttpPost]
    public async Task<ActionResult<TeamResponseDto>> Create(TeamCreateRequest request)
    {
        var user = await _userManager.RequireCurrentUser(User);
        var team = await _teamManager.Create(request.Name, user);
        return team != null ? new TeamResponseDto(team) : BadRequest("Team already exists");
    }

    /// <summary>
    ///     Join the hub of users team with the SignalR connection
    /// </summary>
    /// <param name="connectionId">ID of the SignalR connection</param>
    [HttpPost("hub/{connectionId}")]
    public async Task<ActionResult<TeamResponseDto>> JoinHub(string connectionId)
    {
        var user = await _userManager.RequireCurrentUser(User);
        await _teamManager.JoinHub(user, connectionId);
        return Ok();
    }

    /// <summary>
    /// Join a team. 
    /// </summary>
    /// <param name="request">The TeamJoinRequest containing the access code</param>
    [HttpPut]
    public async Task<ActionResult<TeamResponseDto>> Join(TeamJoinRequest request)
    {
        var user = await _userManager.RequireCurrentUser(User);
        var team = await _teamManager.Join(request.AccessCode, user);
        return team != null ? new TeamResponseDto(team) : BadRequest("Invalid access code");
    }

    /// <summary>
    /// Leave the current team.
    /// </summary>
    [HttpDelete]
    public async Task<ActionResult> Leave()
    {
        var user = await _userManager.RequireCurrentUser(User);
        return await _teamManager.Leave(user) ? Ok() : BadRequest("You are not in a team");
    }
}