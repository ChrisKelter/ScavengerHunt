using System.Security.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Schnitzel.Controllers.Dto;
using Schnitzel.Manager;
using Schnitzel.Manager.Exception;

namespace Schnitzel.Controllers;

/// <summary>
/// The AuthenticationController is responsible for all API requested regarding authentication.
/// </summary>
[Authorize]
[Route("api/[controller]")]
[ApiController]
public class AuthenticationController : ControllerBase
{
    private readonly IAuthenticationManager _authenticationManager;
    private readonly ILogger<AuthenticationController> _logger;

    public AuthenticationController(IAuthenticationManager authenticationManager,
        ILogger<AuthenticationController> logger)
    {
        _authenticationManager = authenticationManager;
        _logger = logger;
    }

    /// <summary>
    /// Authenticates a user with by checking the username and password contained in the <paramref name="request"/>
    /// A failing request leads to an unauthorized response
    /// </summary>
    /// <param name="request">Contains the username and the password of the user to authenticate</param>
    /// <returns>Returns <see cref="AuthResponseDto"/> containing an access and refresh token</returns>
    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Authenticate([FromBody] AuthRequestDto request)
    {
        try
        {
            var result = await _authenticationManager.Authenticate(request);
            return Ok(result);
        }

        catch (Exception e)
        {
            if (e is UserNotFoundException or EmailNotConfirmedException or AuthenticationFailedException)
            {
                _logger.LogWarning(e.Message);
                return Unauthorized();
            }

            _logger.LogError(e.Message);
            return Unauthorized();
        }
    }
    


    /// <summary>
    /// Creates a new access token with the passed refresh token in <paramref name="request"/>
    /// A failing request leads to an unauthorized response
    /// </summary>
    /// <param name="request">contains the refresh token</param>
    /// <returns>Returns <see cref="AuthResponseDto"/> containing a new access token</returns>
    [AllowAnonymous]
    [HttpPost]
    [Route("refresh-token")]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequestDto request)
    {
        try
        {
            return new OkObjectResult(await _authenticationManager.RefreshToken(request.Token));
        }

        catch (AuthenticationException e)
        {
            _logger.LogWarning(e.Message);
            return new UnauthorizedResult();
        }
    }

    /// <summary>
    /// Revokes the passed access token in <paramref name="request"/> for authenticated users (by the access token)
    /// </summary>
    /// <param name="request">contains the refresh token</param>
    [HttpPost]
    [Route("revoke-token")]
    public async Task<IActionResult> RevokeRefreshToken([FromBody] RefreshTokenRequestDto request)
    {
        return await _authenticationManager.RevokeRefreshToken(request.Token)
            ? new OkResult()
            : new UnauthorizedResult();
    }
}