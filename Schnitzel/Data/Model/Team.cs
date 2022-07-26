using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using Schnitzel.Data.Model;

namespace Schnitzel.Controllers;

[Index(nameof(Name), IsUnique = true)]
[Index(nameof(AccessCode), IsUnique = true)]
public class Team
{
    public Team(string name, string accessCode)
    {
        Name = name;
        AccessCode = accessCode;
    }

    [Key] public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; }
    public List<ApplicationUser> Members { get; set; } = new();
    public string AccessCode { get; set; }
}