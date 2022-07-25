using Schnitzel.Data.Model;

namespace Schnitzel.Controllers.Dto;

public class UserDto
{
    public UserDto() {}

    public static UserDto FromApplicationUser(ApplicationUser user)
    {
        return new UserDto()
        {
            FirstName = user.FirstName,
            LastName = user.LastName,
            Id = user.Id,
            UserName = user.UserName,
            Email = user.Email,
            Gender = user.Gender,
            Birthday = user.Birthday.ToDateTime(TimeOnly.Parse("01:00")),
            UpdateObjectDateTime = user.UpdateObjectDateTime,
            CreateObjectDateTime = user.CreateObjectDateTime,
            EmailConfirmed = user.EmailConfirmed
        };
    }

    public static UserDto FromApplicationUserWithRoles(ApplicationUser user, IList<string> roles)
    {
        var u = FromApplicationUser(user);
        u.Roles = roles;
        return u;
    }
    
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string? Id { get; set; }
    public string UserName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public DateTime? UpdateObjectDateTime { get; set; }
    public DateTime? CreateObjectDateTime { get; set; }
    
    public GenderType Gender { get; set; }
    
    public DateTime Birthday { get; set; }
    public string? Password { get; set; }
    public IList<string>? Roles { get; set; }
    
    public string? Profile { get; set; }
    public bool? EmailConfirmed { get; set; }
}