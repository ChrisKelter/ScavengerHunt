namespace Schnitzel.Controllers.Dto;

public class AuthRequestDto
{
    public string Username { get; set; } = null!;
    public string Password { get; set; } = null!;
}

public record SocialAuthRequest(string Token);