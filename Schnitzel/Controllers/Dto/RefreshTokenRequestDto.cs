namespace Schnitzel.Controllers.Dto;

/// <summary>
/// RefreshTokenRequestDto is the class that describes the
/// refresh access token request object
/// </summary>
public class RefreshTokenRequestDto
{
    public string Token { get; set; } = null!;
}