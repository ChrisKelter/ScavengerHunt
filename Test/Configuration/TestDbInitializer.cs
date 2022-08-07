using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Schnitzel.Data;
using Schnitzel.Data.Model;
using Schnitzel.Manager;

namespace Test.Configuration;

/// <summary>
/// DbInitializer is responsible for initializing the database
/// </summary>
public class TestDbInitializer
{
    /// <summary>
    /// Ensures that the database has been created.
    /// Create and add the required user roles and stores them in the database.
    /// </summary>
    /// <param name="services"></param>
    public static async Task Initialize(IServiceProvider services)
    {
        var context = services.GetRequiredService<SchnitzelDbContext>();
        var logger = services.GetRequiredService<ILogger<TestDbInitializer>>();
        var userManager = services.GetRequiredService<IApplicationUserManager>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var subjectManager = services.GetRequiredService<ISubjectManager>();
        var placeManager = services.GetRequiredService<IPlaceManager>();
        var teamManager = services.GetRequiredService<ITeamManager>();

        await context.Database.EnsureDeletedAsync();
        await context.Database.EnsureCreatedAsync();
        logger.LogInformation("Initializing database");

        logger.LogInformation("Initializing User Roles");
        await InitializeRoles(roleManager);


        // Add Seeding here
        logger.LogInformation("Initializing subjects");
        var mathematik = new Subject() { Id = "mathematik", Name = "Mathematik" };
        var informatik = new Subject() { Id = "informatik", Name = "Informatik" };
        var physik = new Subject() { Id = "physik", Name = "Physik" };
        var lehramt = new Subject() { Id = "lehramt", Name = "Lehramt" };
        await subjectManager.Create(mathematik);
        await subjectManager.Create(informatik);
        await subjectManager.Create(physik);
        await subjectManager.Create(lehramt);

        logger.LogInformation("Initializing User data");
        const string password = "Passwd1!";
        var admin = new ApplicationUser
        {
            Id ="admin-id",
            UserName = "admin",
            FirstName = "Admin",
            LastName = "Istrator",
            Email = "dscp.test-receiver@kelter.at",
            EmailConfirmed = true,
            Subject = informatik
        };

        if ((await userManager.Create(admin, password)).Succeeded)
        {
            await userManager.AddToRole(admin, UserRoles.Admin);
            await userManager.AddToRole(admin, UserRoles.User);
        }
        else logger.LogInformation("Could not add admin, user may already exist");

        var max = new ApplicationUser
        {
            Id = "max-id",
            UserName = "max",
            FirstName = "Max",
            LastName = "Mustermann",
            Email = "max@example.com",
            Subject = mathematik
        };
        if ((await userManager.Create(max, password)).Succeeded)
        {
            await userManager.AddToRole(max, UserRoles.Admin);
        }
        else logger.LogInformation("Could not add admin, user may already exist");

        var addSusi = await userManager.Create(new ApplicationUser()
        {
            Id ="susi-id",
            UserName = "susi",
            FirstName = "Susi",
            LastName = "Kaufgern",
            Email = "susi@example.com",
            Subject = physik
        }, password);
        if (!addSusi.Succeeded) logger.LogInformation("Could not add susi, user may already exist");

        // Create places
        var placeForAll = new Place() { Id = "place-01", Name = "Place for all", Coordinates = new Coordinates(){Latitude = 0.5, Longitude = 1.5}};
        var placeForAllUniquePoints = new Place() {Id = "place-02", Name = "Place for all with unique points", UniquePoints = 5, Coordinates = new Coordinates(){Latitude = 0.1, Longitude = 3.5}};
        await placeManager.Create(placeForAll);
        await placeManager.Create(placeForAllUniquePoints);
        await placeManager.Create(new Place() { Id = "place-03", Name = "Place for Math", Subject = mathematik });
        await placeManager.Create(new Place() { Id = "place-04", Name = "Place for Informatik", Subject = informatik });
        await placeManager.Create(new Place() { Id = "place-05", Name = "Place for Physik", Subject = physik });
        await placeManager.Create(new Place() { Id = "place-06", Name = "Place for Lehramt", Subject = lehramt });
        
        // Create Team
        var teamMax = await teamManager.Create("max", max);
        var teamAdmin = await teamManager.Create("admin", admin);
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