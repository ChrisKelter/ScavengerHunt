using System.IdentityModel.Tokens.Jwt;
using System.Security.Authentication;
using System.Security.Claims;
using System.Text;
using DSCP;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Schnitzel.Controllers.Dto;
using Schnitzel.Data.Model;
using Schnitzel.Manager.Exception;

namespace Schnitzel.Manager.impl;

/// <summary>
/// AuthenticationManager is responsible for creating (refresh and access tokens) and storing (refresh tokens) in the
/// database.
/// </summary>
public class TokenManager : ITokenManager 
{
    private readonly IApplicationUserManager _userManager;
    private readonly IContextManager _contextManager;
    private ILogger<TokenManager> _logger;
    
    // JWT options
    private readonly double _accessTokenLifetimeMinutes;
    private readonly double _refreshTokenLifetimeHours;
    private readonly string _validAudience;
    private readonly string _validIssuer;
    private readonly string _secret;
    
    public TokenManager(IContextManager contextManager, 
        IConfiguration configuration, 
        IApplicationUserManager userManager,
        ILogger<TokenManager> logger)
    {
        _userManager = userManager;
        _contextManager = contextManager;
        _logger = logger;
        _accessTokenLifetimeMinutes = Convert.ToDouble(configuration["AuthOptions:AccessTokenLifetimeMinutes"]);
        _refreshTokenLifetimeHours = Convert.ToDouble(configuration["AuthOptions:RefreshTokenLifetimeHours"]);
        _validAudience = configuration["AuthOptions:ValidAudience"];
        _validIssuer = configuration["AuthOptions:ValidIssuer"];
        _secret = configuration["AuthOptions:Secret"];
    }

    /// <summary>
    /// Creates a new refresh token for the passed <paramref name="user"/>
    /// The refresh token is just a JWT without any specific user information. The user will just be needed
    /// for assign the token in the database to the user.
    /// </summary>
    /// <param name="user">for which the refresh token should be created</param>
    /// <returns>Returns a tuple of <see cref="ManagerResult"/> with information if the token has been saved in the database and <see cref="RefreshToken"/></returns>
    public async Task<(ManagerResult, RefreshToken)> GenerateRefreshToken(ApplicationUser user)
    {
        var claims = GenerateJwtClaimsList();
        var token = GenerateJwtSecurityToken(claims, DateTime.UtcNow.AddHours(_refreshTokenLifetimeHours));
        
        var refreshToken = new RefreshToken()
        {
            User = user,
            Expires = DateTime.UtcNow.AddDays(5),
            Token = token,
        };

        var result = await _contextManager.Create(refreshToken);
        return (result, refreshToken);
    }

    /// <summary>
    /// Creates a new JWT access token for the <see cref="user"/>
    /// contain the id, username and roles of the user.
    /// </summary>
    /// <param name="user">for which the token will be created</param>
    /// <returns>a JWT access token formated as string</returns>
    public async Task<string> GenerateAccessToken(ApplicationUser user)
    {
        var claims = GenerateJwtClaimsList();
        var userClaims = await LoadUserRolesAsClaims(user);
        claims.AddRange(userClaims);
        claims.Add(new Claim(JwtClaimNames.Name, user.UserName));
        claims.Add(new Claim(JwtClaimNames.Sub, user.Id));
        return GenerateJwtSecurityToken(claims, DateTime.UtcNow.AddMinutes(_accessTokenLifetimeMinutes));
    }
    
    /// <summary>
    /// Creates a new access token if the <paramref name="refreshToken"/> is valid.
    /// </summary>
    /// <param name="refreshToken"></param>
    /// <returns>a new refresh token as string</returns>
    /// <exception cref="AuthenticationException">if the token has been expired or the jwt token has an invalid signature</exception>
    public async Task<string> RefreshAccessToken(string refreshToken)
    {
        var token = await _contextManager.DbContext.RefreshTokens
            .Include(t => t.User)
            .SingleOrDefaultAsync(t => t.Token == refreshToken);
        if (token is null || !ValidateRefreshToken(token)) throw new AuthenticationException("Refresh token is not valid");
        
        var user = token.User;
        return await GenerateAccessToken(user);
    }

    /// <summary>
    /// Revokes the <paramref name="refreshToken"/> if it it valid.
    /// </summary>
    /// <param name="refreshToken">to revoke</param>
    /// <returns>true if the it was possible to revoke the token</returns>
    public async Task<bool> RevokeRefreshToken(string refreshToken)
    {
        var token = await _contextManager.DbContext.RefreshTokens.SingleOrDefaultAsync(t => t.Token == refreshToken);

        // return false if token is not active
        if (token is null || !ValidateRefreshToken(token)) return false;
        
        // revoke token and save
        token.Revoked = DateTime.UtcNow;
        var result = await _contextManager.Update(token);
        return result.Succeeded;
    }
    
    /// <summary>
    /// Creates a claim list containing the JIT, which is a new created guid.
    /// </summary>
    /// <returns>list of claims</returns>
    private List<Claim> GenerateJwtClaimsList()
    {
        var authClaims = new List<Claim>  
        {
            new(JwtClaimNames.Jti, Guid.NewGuid().ToString()),  
        };

        return authClaims;
    }

    /// <summary>
    /// Converts the roles of a <paramref name="user"/> as a list of claims
    /// </summary>
    /// <param name="user">of which the clas should be converted</param>
    /// <returns>list of claims with roles of <paramref name="user"/></returns>
    private async Task<List<Claim>> LoadUserRolesAsClaims(ApplicationUser user)
    {
        var userRoles = await _userManager.GetRoles(user);
        var authClaims = new List<Claim>();
        authClaims.AddRange(userRoles.Select(userRole => new Claim(JwtClaimNames.Roles, userRole)));
        return authClaims;
    }
  
    /// <summary>
    /// Create a new JWT containing the <paramref name="authClaims"/> and with the expiration date of <paramref name="expires"/>
    /// </summary>
    /// <param name="authClaims">the token should contain</param>
    /// <param name="expires">datetime the token will be expired</param>
    /// <returns>string of encoded jwt</returns>
    private string GenerateJwtSecurityToken(List<Claim> authClaims, DateTime expires)
    {
        var authSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_secret));  
  
        var token = new JwtSecurityToken(
            issuer: _validIssuer,  
            audience: _validAudience,  
            expires: expires,  
            claims: authClaims,  
            signingCredentials: new SigningCredentials(authSigningKey, SecurityAlgorithms.HmacSha256)  
        );
        
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
    
    /// <summary>
    /// Checks if the <paramref name="token"/> is valid
    /// Checks if it is active (not revoked or expired) and if the stored jwt is valid
    /// </summary>
    /// <param name="token">to check</param>
    /// <returns>true if is active and the jwt of the object is valid</returns>
    private bool ValidateRefreshToken(RefreshToken token)
    {
        return token.IsActive && ValidateJwtToken(token.Token);
    }
    
    /// <summary>
    /// Checks the validity of the passed token <paramref name="authToken"/>
    /// </summary>
    /// <param name="authToken">token to check</param>
    /// <returns>true if the token <paramref name="authToken"/> is valid</returns>
    private bool ValidateJwtToken(string authToken)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var validationParameters = new TokenValidationParameters()
        {
            ValidateLifetime = true,
            ValidateAudience = true,
            ValidateIssuer = true, 
            ValidIssuer = _validIssuer,
            ValidAudience = _validAudience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_secret))
        };

        try
        {
            tokenHandler.ValidateToken(authToken, validationParameters, out _);
            return true;
        }

        catch (System.Exception e)
        {
            _logger.LogWarning(e.Message);
            return false;
        }
    }
    
    
    public async Task<AuthResponseDto> GenerateAuthResponse(ApplicationUser user)
    {
        var accessToken = await GenerateAccessToken(user);
        var (managerResult, refreshToken) = await GenerateRefreshToken(user);

        if (!managerResult.Succeeded)
            throw new AuthenticationFailedException("Could not login user!");

        return new AuthResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken.Token
        };
    }
    
}