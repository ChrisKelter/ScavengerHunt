using Schnitzel.Controllers.Dto;

namespace Schnitzel.Manager;

public interface IAuthenticationManager
{
    public Task<AuthResponseDto> Authenticate(AuthRequestDto authRequest);
    public Task<AuthResponseDto> RefreshToken(string refreshToken);
    public Task<bool> RevokeRefreshToken(string refreshToken);
}