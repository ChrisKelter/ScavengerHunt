using System.Security.Claims;
using Schnitzel.Controllers.Dto;
using Schnitzel.Data.Model;
using Schnitzel.Manager.impl;

namespace Schnitzel.Manager;

public interface IApplicationUserManager
{
    public Task<ApplicationUser?> LoadById(string id);
    public Task<ApplicationUser?> Load(string userName);
    public Task<bool> Exists(string userName);
    public Task<ManagerResult> Create(ApplicationUser user, string? password = null);
    public Task<ManagerResult> Update(ApplicationUser user);
    public Task<ManagerResult> Remove(ApplicationUser user);
    public Task<bool> CheckPassword(ApplicationUser user, string password);
    public Task<IList<string>> GetRoles(ApplicationUser user);

    public Task<ManagerResult> AddToRole(ApplicationUser user, string role);

    public Task<ApplicationUser?> LoadCurrentUser(ClaimsPrincipal user);
    public Task<ApplicationUser> RequireCurrentUser(ClaimsPrincipal user);
    public Task<ICollection<ApplicationUser>> All();
    public Task<ApplicationUser> RegisterUser(UserDto user, ApplicationUser? current = null);

    public Task<string?> GenerateEmailConfirmationToken(ApplicationUser user);
    public Task<ManagerResult> ConfirmEmail(ApplicationUser user, string token);

    public Task<ManagerResult> ResetPassword(ApplicationUser user, string token, string password);
    public Task<string?> GeneratePasswordResetToken(ApplicationUser user);

    public Task<ManagerResult> ChangePassword(ApplicationUser user, string currentPassword, string newPassword);

    public Task<ManagerResult> UpdateByDto(ApplicationUser user, UserDto userDto, ApplicationUser currentUser);

    public Task<ManagerResult> UpdateRoles(ApplicationUser user, List<string> roles);

    public Task<ManagerResult> UpdatePassword(ApplicationUser user, string password);
}