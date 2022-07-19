using DSCP.Controllers.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Schnitzel.Controllers.Dto;
using Schnitzel.Data.Model;
using Schnitzel.Manager;
using Schnitzel.Manager.Exception;

namespace Schnitzel.Controllers;

[Authorize]
[Route("api/[controller]")]  
[ApiController]  
public class UserController : ControllerBase
{
    private readonly IApplicationUserManager _userManager;
    private readonly IMailManager _mailManager;
    public UserController(IApplicationUserManager userManager, IMailManager mailManager)
    {
        _userManager = userManager;
        _mailManager = mailManager;
    }
    [AllowAnonymous]
    [HttpGet("current")]
    public async Task<IActionResult> Current()
    {
        var user = await _userManager.LoadCurrentUser(User);
        if (user is null) return NotFound();
        var roles = await _userManager.GetRoles(user);
        
        return Ok(UserDto.FromApplicationUserWithRoles(user, roles));
    }

    [HttpGet]
    public async Task<IActionResult> LoadByUserName(string userName)
    {
        var user = await _userManager.Load(userName);
        if (user is null) return NotFound();
        
        var roles = await _userManager.GetRoles(user);
        return Ok(UserDto.FromApplicationUserWithRoles(user, roles));
    }

    [HttpPut]
    [Authorize(Roles = UserRoles.Admin)]
    public async Task<IActionResult> UpdateById([FromQuery] string id, [FromBody] UserDto updateData)
    {
        var user = await _userManager.LoadById(id);
        if (user is null) return NotFound();

        var current = await _userManager.LoadCurrentUser(User);
        if (current is null) return BadRequest();

        var res = await _userManager.UpdateByDto(user, updateData, current);
        if (!res.Succeeded) return BadRequest();

        if (updateData.Password is not null)
        {
            var updatePassword = await _userManager.UpdatePassword(user, updateData.Password);
            if (!updatePassword.Succeeded) return BadRequest();
        }
        

        return Ok();
    }

    [HttpPut("current")]
    public async Task<IActionResult> UpdateCurrentUser(UserDto updateData)
    {
        var user = await _userManager.LoadCurrentUser(User);
        if (user is null) return NotFound();
        
        var res = await _userManager.UpdateByDto(user, updateData, user);
        if (!res.Succeeded) return BadRequest();

        return Ok();
    }

    [HttpPut("roles")]
    [Authorize(Roles = UserRoles.Admin)]
    public async Task<IActionResult> UpdateRoles(string id, List<string> roles)
    {
        var user = await _userManager.LoadById(id);
        if (user is null) return NotFound();

        var res = await _userManager.UpdateRoles(user, roles);
        if (!res.Succeeded) return BadRequest();

        return Ok();
    }

    [HttpGet("all")]
    [Authorize(Roles = UserRoles.Admin)]
    public async Task<IActionResult> All()
    {
        var users = await _userManager.All();
        var res = users.Select(u 
            => UserDto.FromApplicationUserWithRoles(u, _userManager.GetRoles(u).Result));
        return Ok(res);
    }

    [AllowAnonymous]
    [HttpPost("registration")]
    public async Task<IActionResult> Register(UserDto newUser)
    {
        if (newUser.Password is null) return ValidationProblem();

        try
        {
            var user = await _userManager.RegisterUser(newUser);
            var token = await _userManager.GenerateEmailConfirmationToken(user);
            if (token is null) return StatusCode(500);
            await _mailManager.SendEmailConfirmationMail(user, token);
            return Ok();
        }

        catch (UserManagerException.CreateUserFailed e)
        {
            return ValidationProblem(e.Message);
        }

        catch (UserManagerException.AddRoleToUserFailed)
        {
            return StatusCode(500);
        }
    }

    [AllowAnonymous]
    [HttpPut("confirm-email")]
    public async Task<IActionResult> ConfirmEmail([FromBody] ConfirmEmailRequest request)
    {
        var user = await _userManager.LoadById(request.UserId);
        if (user is null) return NotFound();
        
        var res = await _userManager.ConfirmEmail(user, request.Token);
        if (!res.Succeeded) return Unauthorized();

        return Ok();
    }

    [AllowAnonymous]
    [HttpPost("password-reset")]
    public async Task<IActionResult> PasswordRest([FromBody] PasswordRestTokenRequestDto request)
    {
        var user = await _userManager.Load(request.UserName);
        if (user is null) return NotFound();

        var token = await _userManager.GeneratePasswordResetToken(user);
        if (token is null) return StatusCode(500);
        await _mailManager.SendPasswordResetMail(user, token);
        return Ok();
    }

    [AllowAnonymous]
    [HttpPut("password-reset")]
    public async Task<IActionResult> PasswordReset([FromBody] PasswordResetRequestDto request)
    {
        var user = await _userManager.LoadById(request.UserId);
        if (user is null) return NotFound();

        var res = await _userManager.ResetPassword(user, request.Token, request.Password);
        if (!res.Succeeded) return Unauthorized();

        return Ok();
    }

    [AllowAnonymous]
    [HttpGet("check-username")]
    public async Task<IActionResult> UserNameTaken(string userName)
    {
        return Ok(!(await _userManager.Exists(userName)));
    }

    
    [HttpPut("current/password")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequestDto changePasswordRequest)
    {
        var user = await _userManager.LoadCurrentUser(User);
        if (user is null) return NotFound();

        var res = await _userManager.ChangePassword(user, changePasswordRequest.CurrentPassword,
            changePasswordRequest.NewPassword);
        if (res.Succeeded) return Ok();
        return BadRequest();
    }

    [HttpDelete]
    [Authorize(Roles = UserRoles.Admin)]
    public async Task<IActionResult> RemoveById(string id)
    {
        var user = await _userManager.LoadById(id);
        if (user is null) return NotFound();

        var current = await _userManager.RequireCurrentUser(User);
        if (user.Equals(current)) return BadRequest();

        var res = await _userManager.Remove(user);
        if (res.Succeeded) return Ok();
        return StatusCode(500);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] UserDto newUser, [FromQuery] bool confirmEmail)
    {
        if (newUser.Password is null) return ValidationProblem();
        var current = await _userManager.RequireCurrentUser(User);
        
        try
        {
            var user = await _userManager.RegisterUser(newUser, current);
            if (!confirmEmail)
            { 
                user.EmailConfirmed = true;
               var res =  await _userManager.Update(user);
               if (!res.Succeeded) return StatusCode(500);
            }
            
            else
            {
                var token = await _userManager.GenerateEmailConfirmationToken(user);
                if (token is null) return StatusCode(500);
                await _mailManager.SendEmailConfirmationMail(user, token);
            }
            
            return Ok();
        }

        catch (Exception)
        {
            return StatusCode(500);
        }
    }
    
    [Authorize(Roles = UserRoles.Admin)]
    [HttpPut("resend-confirm-email")]
    public async Task<IActionResult> ResendConfirmEmail(string id)
    {
        var user = await _userManager.LoadById(id);
        if (user is null) return NotFound();

        if (user.EmailConfirmed) return BadRequest();
        var token = await _userManager.GenerateEmailConfirmationToken(user);
        if (token is null) return StatusCode(500);
        await _mailManager.SendEmailConfirmationMail(user, token);
        return Ok();
    }

    [HttpDelete("current")]
    public async Task<IActionResult> RemoveCurrent()
    {
        var current = await _userManager.RequireCurrentUser(User);
        var res = await _userManager.Remove(current);
        return res.Succeeded ? Ok() : BadRequest();
    }

}