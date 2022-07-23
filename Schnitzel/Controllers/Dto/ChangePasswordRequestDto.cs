namespace Schnitzel.Controllers.Dto;

public record ChangePasswordRequestDto(string CurrentPassword, string NewPassword);