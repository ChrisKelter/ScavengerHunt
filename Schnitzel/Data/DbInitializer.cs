using Microsoft.AspNetCore.Identity;
using Schnitzel.Data.Model;
using Schnitzel.Manager;

namespace Schnitzel.Data;

/// <summary>
/// DbInitializer is responsible for initializing the database
/// </summary>
public class DbInitializer
{
    /// <summary>
    /// Ensures that the database has been created.
    /// Create and add the required user roles and stores them in the database.
    /// </summary>
    /// <param name="services"></param>
    public static async Task Initialize(IServiceProvider services)
    {
        var context = services.GetRequiredService<SchnitzelDbContext>();
        var logger = services.GetRequiredService<ILogger<DbInitializer>>();
        var userManager = services.GetRequiredService<IApplicationUserManager>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var subjectManager = services.GetRequiredService<ISubjectManager>();

        await context.Database.EnsureDeletedAsync();
        await context.Database.EnsureCreatedAsync();
        logger.LogInformation("Initializing database");

        logger.LogInformation("Initializing User Roles");
        await InitializeRoles(roleManager);

        // Add Seeding here

        logger.LogInformation("Initializing User data");
        const string password = "Passwd1!";
        var admin = new ApplicationUser
        {
            UserName = "admin",
            FirstName = "Admin",
            LastName = "Istrator",
            Email = "admin@example.com",
            EmailConfirmed = true
        };

        if ((await userManager.Create(admin, password)).Succeeded)
        {
            await userManager.AddToRole(admin, UserRoles.Admin);
            await userManager.AddToRole(admin, UserRoles.User);
        }
        else logger.LogInformation("Could not add admin, user may already exist");

        var max = new ApplicationUser
        {
            UserName = "max",
            FirstName = "Max",
            LastName = "Mustermann",
            Email = "max@example.com",
            EmailConfirmed = true
        };
        if ((await userManager.Create(max, password)).Succeeded)
        {
            await userManager.AddToRole(max, UserRoles.Admin);
        }
        else logger.LogInformation("Could not add max, user may already exist");

        var addSusi = await userManager.Create(new ApplicationUser()
        {
            UserName = "susi",
            FirstName = "Susi",
            LastName = "Kaufgern",
            Email = "susi@example.com",
            EmailConfirmed = true
        }, password);
        if (!addSusi.Succeeded) logger.LogInformation("Could not add susi, user may already exist");

        // Create Subjects
        await subjectManager.Create(new Subject() { Name = "Mathematik" });
        await subjectManager.Create(new Subject() { Name = "Informatik" });
        await subjectManager.Create(new Subject() { Name = "Physik" });
        await subjectManager.Create(new Subject() { Name = "Lehramt" });

    }
    
    /// <summary>
    /// Creates all not existing roles described in <see cref="UserRoles"/> class as Identity roles.
    /// </summary>
    /// <param name="roleManager"></param> 
    private static async Task InitializeRoles(RoleManager<IdentityRole> roleManager)
    {
        var roleNames = typeof(UserRoles).GetFields().AsEnumerable().Select(r => r.Name).ToList();
        foreach (var roleName in roleNames)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(new IdentityRole(roleName));
            }
        }
    }
    
}