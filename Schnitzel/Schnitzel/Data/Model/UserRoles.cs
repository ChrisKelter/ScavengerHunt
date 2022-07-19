namespace Schnitzel.Data.Model;

/// <summary>
/// Roles that can be assigned to the users
/// These roles will be automatically added to the database during initialization (if they do not exist)
/// </summary>
public static class UserRoles
{
    public const string Admin = "Admin";
    public const string User = "User";
}