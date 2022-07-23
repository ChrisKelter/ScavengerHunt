namespace Schnitzel.Controllers.Dto;

public record PasswordResetRequestDto(string UserId, string Password, string Token);