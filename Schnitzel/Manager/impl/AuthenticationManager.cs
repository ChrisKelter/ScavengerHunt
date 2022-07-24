using Microsoft.AspNetCore.Identity;
using Schnitzel.Controllers.Dto;
using Schnitzel.Data.Model;
using Schnitzel.Manager.Exception;

namespace Schnitzel.Manager.impl;

/// <summary>
/// AuthenticationManager is responsible for authenticate users, refresh and revoke tokens
/// </summary>
public class AuthenticationManager : IAuthenticationManager
{
    private readonly IApplicationUserManager _userManager;
    private readonly ITokenManager _tokenManager;
    private readonly SignInManager<ApplicationUser> _signInManager;

    public AuthenticationManager(IApplicationUserManager userManager, ITokenManager tokenManager,
        SignInManager<ApplicationUser> signInManager)
    {
        _userManager = userManager;
        _tokenManager = tokenManager;
        _signInManager = signInManager;
    }

    public async Task<AuthResponseDto> Authenticate(AuthRequestDto authRequest)
    {
        var user = await _userManager.Load(authRequest.Username);
        if (user is null)
            throw new UserNotFoundException(
                $"Authentication failed username '{authRequest.Username}' could not be authenticated");

        var authResult = await _signInManager.CheckPasswordSignInAsync(user, authRequest.Password, false);
        if (authResult.Succeeded && !authResult.IsNotAllowed)
        {
            return await _tokenManager.GenerateAuthResponse(user);
        }

        if (authResult.IsNotAllowed)
        {
            throw new EmailNotConfirmedException("Email address is not confirmed");
        }

        throw new AuthenticationFailedException(
            $"User with username '{authRequest.Username}' could not be authenticated");
    }

    public async Task<AuthResponseDto> RefreshToken(string refreshToken)
    {
        // TODO: may renew and revoke refresh token
        return new AuthResponseDto
        (
            AccessToken : await _tokenManager.RefreshAccessToken(refreshToken),
            RefreshToken : refreshToken
        );
    }

    public async Task<bool> RevokeRefreshToken(string refreshToken) =>
        await _tokenManager.RevokeRefreshToken(refreshToken);
}