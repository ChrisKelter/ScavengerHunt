using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Schnitzel.Data.Model;

namespace Schnitzel.Controllers;

/// <summary>
/// Controller for checking if authentication is working
/// Because aof the [Authorize] annotation every request has to contain a valid jwt token
/// </summary>
[Authorize]
[Route("api/[controller]")]  
[ApiController]  
public class RoleCheckController : ControllerBase
{
    /// <summary>
    /// For this request no specific role is required
    /// </summary>
    [HttpGet("without")]
    public void WithoutARole()
    {
        
    }

    /// <summary>
    /// For this request the admin role is required
    /// </summary>
    [Authorize(Roles = UserRoles.Admin)]
    [HttpGet("admin")]
    public void AsAdmin()
    {
        
    }

    /// <summary>
    /// For this request the user role is required
    /// </summary>
    [Authorize(Roles = UserRoles.User)]
    [HttpGet("user")]
    public void AsUser()
    {
        
    }

    /// <summary>
    /// For this request the admin and user roles are required
    /// </summary>
    [Authorize(Roles = UserRoles.Admin)]
    [Authorize(Roles = UserRoles.User)]
    [HttpGet("both")]
    public void UserAndAdmin()
    {
        
    }
    
    /// <summary>
    /// For this request the admin or the user role is required
    /// </summary>
    [Authorize(Roles = UserRoles.Admin+","+UserRoles.User)]
    [HttpGet("or")]
    public void UserOrAdmin()
    {
        
    }
}