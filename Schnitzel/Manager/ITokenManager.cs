using Schnitzel.Controllers.Dto;
using Schnitzel.Data.Model;

namespace Schnitzel.Manager;

public interface ITokenManager
{
    public Task<string> RefreshAccessToken(string refreshToken);
    public Task<bool> RevokeRefreshToken(string refreshToken);
    public Task<AuthResponseDto> GenerateAuthResponse(ApplicationUser user);
}