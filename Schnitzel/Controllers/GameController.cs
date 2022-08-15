using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Schnitzel.Controllers.Dto;
using Schnitzel.Manager;

namespace Schnitzel.Controllers;

[Authorize]
[Route("api/[controller]")]
[ApiController]
public class GameController : ControllerBase
{
    private readonly IGameManager _gameManager;
    private readonly IApplicationUserManager _userManager;

    public GameController(IGameManager gameManager, IApplicationUserManager userManager)
    {
        _gameManager = gameManager;
        _userManager = userManager;
    }


    /// <summary>
    ///     Submit a code of a found place
    /// </summary>
    /// <param name="code">The content of the scanned QR code</param>
    [HttpPost("submit/{code}")]
    public async Task<ActionResult> Submit(string code)
    {
        var user = await _userManager.RequireCurrentUser(User);
        var result = await _gameManager.Submit(code, user);
        return !result.IsSuccess ? BadRequest(result.Reason) : Ok();
    }

    [HttpPost("start")]
    public async Task<ActionResult> Start()
    {
        var user = await _userManager.RequireCurrentUser(User);
        var result = await _gameManager.Start(user);
        return !result.IsSuccess ? BadRequest(result.Reason) : Ok();
    }

    [HttpGet]
    public async Task<ActionResult<GameStatus>> Load()
    {
        var user = await _userManager.RequireCurrentUser(User);
        var result = await _gameManager.Load(user);
        return !result.IsSuccess ? BadRequest(result.Reason) : Ok(result.Value);
    }
}