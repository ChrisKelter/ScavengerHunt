namespace Schnitzel.Controllers.Dto;

public record AuthRequestDto(string Username, string Password);
public record SocialAuthRequest(string Token);