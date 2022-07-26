using Microsoft.AspNetCore.Identity;
using Schnitzel.Controllers;

namespace Schnitzel.Data.Model;

/// <summary>
/// User entity which contains all relevant information about the user.
/// This Class extends the IdentityUser entity from the .net framework
/// </summary>
public class ApplicationUser : IdentityUser
{
    /// <value>Gets and Sets the FirstName</value>
    public string FirstName { get; set; } = null!;
    /// <value>Gets and Sets the LastName</value>
    public string LastName { get; set; } = null!;
    /// <value>Gets and Sets the Gender</value>
    public GenderType Gender { get; set; } = GenderType.NotSpecified;
    /// <value>Gets and Sets the Birthday</value>
    public DateOnly Birthday { get; set; }
     /// <value>Gets and Sets the time of the creation of the user</value>
    public DateTime CreateObjectDateTime { get; set; } = DateTime.Now;
    /// <value>Gets and Sets the time of the last update of the user</value>
    public DateTime UpdateObjectDateTime { get; set; } = DateTime.Now;
    /// <value>Gets and sets the user, that created the user</value>
    public ApplicationUser? CreateObjectUser { get; set; } = null!;
    public string? CreateObjectUserForeignKey { get; set; } = null!;
    /// <value>Gets and sets the user, that updated the user the last time</value>
    public ApplicationUser? UpdateObjectUser { get; set; } = null!;
    public string? UpdateObjectUserForeignKey { get; set; } = null!;

    public override string ToString() => $"{UserName} ({Id})";
    
    public List<RefreshToken> RefreshTokens { get; set; } = null!;

    public Team? Team {get; set;}
    
    public override bool Equals(object? obj)
    {
        // If the passed object is null
        if (obj == null)
        {
            return false;
        }
        if (!(obj is ApplicationUser))
        {
            return false;
        }

        var that = (ApplicationUser)obj;
        return UserName == that.UserName;
    }
}