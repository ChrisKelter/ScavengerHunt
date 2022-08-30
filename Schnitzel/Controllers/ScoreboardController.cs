using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Schnitzel.Controllers.Dto;
using Schnitzel.Manager;
using static Schnitzel.Data.Model.UserRoles;

namespace Schnitzel.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ScoreboardController : ControllerBase
{
    private readonly IScoreboardManager _scoreboardManager;
    private readonly  IApplicationUserManager _userManager;

    public ScoreboardController(IScoreboardManager scoreboardManager, IApplicationUserManager userManager)
    {
        _scoreboardManager = scoreboardManager;
        _userManager = userManager;
    }

    [HttpGet]
    public async Task<ActionResult<List<ScoreBoardEntry>>> Get()
    {
        var user = await _userManager.RequireCurrentUser(User);
        var result = await _scoreboardManager.Load(user);
        return result.IsSuccess ? result.Value : BadRequest(result.Reason);
    }  
    
    [Authorize(Roles = Admin)]
    [HttpGet("{subjectId}")]
    public async Task<ActionResult<List<DetailedScoreboardEntry>>> GetWithDetails(string subjectId)
    {
        var result = await _scoreboardManager.LoadWithDetails(subjectId);
        return result.IsSuccess ? result.Value : BadRequest(result.Reason);
    }
}