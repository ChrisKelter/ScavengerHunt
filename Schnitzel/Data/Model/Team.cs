using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Schnitzel.Data.Model;

[Index(nameof(Name), IsUnique = true)]
[Index(nameof(AccessCode), IsUnique = true)]
public class Team
{
    [Key] 
    public string Id { get; set; } = Guid.NewGuid().ToString();

    public string Name { get; set; } = "";
    public List<ApplicationUser> Members { get; set; } = new();
    public Subject Subject { get; set; } = new();
    public string AccessCode { get; set; } = "";

    public TeamStatus Status { get; set; } = TeamStatus.Lobby;
    
}