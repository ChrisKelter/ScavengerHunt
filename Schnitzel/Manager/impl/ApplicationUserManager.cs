using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Schnitzel.Controllers.Dto;
using Schnitzel.Data.Model;
using Schnitzel.Manager.Exception;

namespace Schnitzel.Manager.impl;

/// <summary>
/// ApplicationUserManager using the identity user manager for
/// accessing, creating and manipulation user entities.
/// </summary>
public class ApplicationUserManager : IApplicationUserManager
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ISubjectManager _subjectManager;

    public ApplicationUserManager(UserManager<ApplicationUser> userManager, ISubjectManager subjectManager)
    {
        _userManager = userManager;
        _subjectManager = subjectManager;
    }

    public async Task<ApplicationUser?> LoadById(string id)
    {
        return await _userManager.FindByIdAsync(id);
    }

    public async Task<ApplicationUser?> Load(string? userName)
    {
        return userName is null ? null : await _userManager.FindByNameAsync(userName);
    }

    public async Task<bool> Exists(string userName) => await _userManager.Users.AnyAsync(u => u.UserName == userName);

    public async Task<ManagerResult> Create(ApplicationUser user, string? password = null)
    {
        user.CreateObjectDateTime = DateTime.Now;
        user.UpdateObjectDateTime = DateTime.Now;
        var result = password is null
            ? await _userManager.CreateAsync(user)
            : await _userManager.CreateAsync(user, password);

        return ManagerResult.FromIdentityResult(result);
    }

    public async Task<ManagerResult> Update(ApplicationUser user)
    {
        user.UpdateObjectDateTime = DateTime.Now;
        var result = await _userManager.UpdateAsync(user);
        return ManagerResult.FromIdentityResult(result);
    }

    public async Task<ManagerResult> UpdatePassword(ApplicationUser user, string password)
    {
        var rmResult = await _userManager.RemovePasswordAsync(user);
        if (!rmResult.Succeeded) return ManagerResult.FromIdentityResult(rmResult);

        var result = await _userManager.AddPasswordAsync(user, password);
        return ManagerResult.FromIdentityResult(result);
    }

    public async Task<ManagerResult> ChangePassword(ApplicationUser user, string currentPassword, string newPassword)
    {
        return ManagerResult.FromIdentityResult(
            await _userManager.ChangePasswordAsync(user, currentPassword, newPassword));
    }

    public async Task<ManagerResult> UpdateByDto(ApplicationUser user, UserDto userDto, ApplicationUser currentUser)
    {
        var subject = await _subjectManager.Load(userDto.SubjectId);
        if (subject is null) return ManagerResult.Failed("Subject not found");
        
        user.FirstName = userDto.FirstName;
        user.LastName = userDto.LastName;
        user.Email = userDto.Email;
        user.UpdateObjectUser = currentUser;
        user.Subject = subject;
        
        return await Update(user);
    }

    public async Task<ManagerResult> UpdateRoles(ApplicationUser user, List<string> roles)
    {
        var currentRoles = await GetRoles(user);
        var rolesToRemove = currentRoles.Where(r => !roles.Contains(r)).ToList();
        var rolesToAdd = roles.Where(r => !currentRoles.Contains(r)).ToList();

        var removeRes = await RemoveFromRoles(user, rolesToRemove);
        if (!removeRes.Succeeded) return removeRes;

        return await AddToRoles(user, rolesToAdd);
    }

    public async Task<ManagerResult> Remove(ApplicationUser user)
    {
        try
        {
            var result = await _userManager.DeleteAsync(user);
            return ManagerResult.FromIdentityResult(result);
        }

        catch (System.Exception)
        {
            return ManagerResult.Failed("user was null");
        }
    }

    public async Task<bool> CheckPassword(ApplicationUser user, string password)
    {
        return await _userManager.CheckPasswordAsync(user, password);
    }

    public async Task<IList<string>> GetRoles(ApplicationUser user)
    {
        try
        {
            return await _userManager.GetRolesAsync(user);
        }

        catch (System.Exception)
        {
            return new List<string>();
        }
    }

    public async Task<ManagerResult> AddToRole(ApplicationUser user, string role)
    {
        var result = await _userManager.AddToRoleAsync(user, role);
        return ManagerResult.FromIdentityResult(result);
    }

    private async Task<ManagerResult> AddToRoles(ApplicationUser user, IEnumerable<string> roles)
    {
        var result = await _userManager.AddToRolesAsync(user, roles);
        return ManagerResult.FromIdentityResult(result);
    }

    /*public async Task<ManagerResult> RemoveFromRole(ApplicationUser user, string role)
    {
        var result = await _userManager.RemoveFromRoleAsync(user, role);
        return ManagerResult.FromIdentityResult(result);
    }*/

    private async Task<ManagerResult> RemoveFromRoles(ApplicationUser user, IEnumerable<string> roles)
    {
        var result = await _userManager.RemoveFromRolesAsync(user, roles);
        return ManagerResult.FromIdentityResult(result);
    }

    /// <summary>
    /// Loads the user identified <paramref name="user"/> which contains an id, if the
    /// authenticated user.
    /// </summary>
    /// <param name="user">ClaimsPrincipal of AspNetCoreIdentity</param>
    /// <returns>The authenticated user</returns>
    public async Task<ApplicationUser?> LoadCurrentUser(ClaimsPrincipal user)
    {
        var username = user.Identity?.Name;
        if (username is null)
            return null;

        return await Load(username);
    }

    public async Task<ApplicationUser> RequireCurrentUser(ClaimsPrincipal user)
    {
        return await LoadCurrentUser(user) ?? throw new UnauthorizedAccessException();
    }

    public async Task<ICollection<ApplicationUser>> All()
    {
        return await _userManager.Users.ToListAsync();
    }

    public async Task<ApplicationUser> RegisterUser(UserDto newUser, ApplicationUser? current = null)
    {
        var subject = await _subjectManager.Load(newUser.SubjectId);
        if (subject is null) throw new UserManagerException.CreateUserFailed("invalid subject id");
        
        var user = new ApplicationUser()
        {
            UserName = newUser.UserName,
            FirstName = newUser.FirstName,
            LastName = newUser.LastName,
            Email = newUser.Email,
            CreateObjectUser = current,
            UpdateObjectUser = current,
            Subject = subject
        };

        var res = await Create(user, newUser.Password);
        if (!res.Succeeded) throw new UserManagerException.CreateUserFailed("Failed to save new user");

        var addRoleResult = await AddToRole(user, UserRoles.User);
        if (addRoleResult.Succeeded) return user;
        
        // add role failed so remove user and throw exception
        await Remove(user);
        throw new UserManagerException.AddRoleToUserFailed("Failed to add User role to new user");
    }

    public async Task<string?> GenerateEmailConfirmationToken(ApplicationUser user)
    {
        try
        {
            return await _userManager.GenerateEmailConfirmationTokenAsync(user);
        }

        catch (ArgumentNullException e)
        {
            return null;
        }
    }

    public async Task<ManagerResult> ConfirmEmail(ApplicationUser user, string token)
    {
        return ManagerResult.FromIdentityResult(await _userManager.ConfirmEmailAsync(user, token));
    }

    public async Task<string?> GeneratePasswordResetToken(ApplicationUser user)
    {
        try
        {
            return await _userManager.GeneratePasswordResetTokenAsync(user);
        }

        catch (ArgumentNullException e)
        {
            return null;
        }
    }

    public async Task<ManagerResult> ResetPassword(ApplicationUser user, string token, string password)
    {
        return ManagerResult.FromIdentityResult(await _userManager.ResetPasswordAsync(user, token, password));
    }
}