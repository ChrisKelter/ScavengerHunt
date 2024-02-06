using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;
using Schnitzel.Data.Model;
using Schnitzel.Manager;

namespace Schnitzel.Data;

/// <summary>
/// DbInitializer is responsible for initializing the database
/// </summary>
public class DbInitializer
{
    protected DbInitializer()
    {
        
    }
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
        var placeManager = services.GetRequiredService<IPlaceManager>();
        var configurationManager = services.GetRequiredService<IConfigurationManager>();
        var placePointManager = services.GetRequiredService<IPlacePointsManager>();
        var milestoneManager = services.GetRequiredService<IMilestoneManager>();
        var userMilestoneManager = services.GetRequiredService<IUserMilestoneManager>();

        await context.Database.EnsureDeletedAsync();
        await context.Database.EnsureCreatedAsync();
        logger.LogInformation("Initializing database");

        logger.LogInformation("Initializing User Roles");
        await InitializeRoles(roleManager);

        // Add Seeding here
        logger.LogInformation("Initializing subjects");
        var mathematik = new Subject() { Name = "Mathematik" };
        var informatik = new Subject() { Name = "Informatik" };
        var physik = new Subject() { Name = "Physik" };
        var lehramt = new Subject() { Name = "Lehramt" };
        await subjectManager.Create(mathematik);
        await subjectManager.Create(informatik);
        await subjectManager.Create(physik);
        await subjectManager.Create(lehramt);


        // Add Seeding here
        logger.LogInformation("Initializing milestone subjects");
        var milestone = new Milestone() 
        { Points=5,
          Description="this is a test",
          Title= "philosopher's stone"
        };
        await milestoneManager.Create(milestone);


        logger.LogInformation("Initializing User data");
        const string password = "Passwd1!";
        var admin = new ApplicationUser
        {
            UserName = "admin",
            FirstName = "Admin",
            LastName = "Istrator",
            Email = "admin@example.com",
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
            UserName = "max",
            FirstName = "Max",
            LastName = "Mustermann",
            Email = "max@example.com",
            EmailConfirmed = true,
            Subject = mathematik
        };
        if ((await userManager.Create(max, password)).Succeeded)
        {
            await userManager.AddToRole(max, UserRoles.Admin);
        }
        else logger.LogInformation("Could not add max, user may already exist");

        var addSusi = await userManager.Create(new ApplicationUser
        {
            UserName = "susi",
            FirstName = "Susi",
            LastName = "Kaufgern",
            Email = "susi@example.com",
            EmailConfirmed = true,
            Subject = mathematik
        }, password);
        if (!addSusi.Succeeded) logger.LogInformation("Could not add susi, user may already exist");

        // Create places
        var placeForAll = new Place() { Name = "Place for all", Coordinates = new Coordinates(0.5,1.5)};
        var placeForAllUniquePoints = new Place() { Name = "Place for all with unique points", UniquePoints = 5, Coordinates = new Coordinates(0.1,3.5)};
        await placeManager.Create(placeForAll);
        await placeManager.Create(placeForAllUniquePoints);
        await placeManager.Create(new Place() { Name = "Place for Math", Subject = mathematik });
        await placeManager.Create(new Place() { Name = "Place for Informatik", Subject = informatik });
        await placeManager.Create(new Place() { Name = "Place for Physik", Subject = physik });
        await placeManager.Create(new Place() { Name = "Place for Lehramt", Subject = lehramt });
        
        // Create default configuration with loading
        var config = await configurationManager.Load();
        if (config is null) logger.LogInformation("Configuration could not be created and loaded");
        
        // create one default place point for the place for all without unique points
        await placePointManager.Create(placeForAll);
        await placePointManager.Create(placeForAllUniquePoints);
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

    public static async Task InitializeProduction(IServiceProvider services)
    {
        var context = services.GetRequiredService<SchnitzelDbContext>();
        var logger = services.GetRequiredService<ILogger<DbInitializer>>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var subjectManager = services.GetRequiredService<ISubjectManager>();
        var userManager = services.GetRequiredService<IApplicationUserManager>();
        
        // create database only if database does not exit
        var dbCreator = context.Database.GetService<IRelationalDatabaseCreator>();
        if (!(await dbCreator.ExistsAsync() && await dbCreator.HasTablesAsync()))
        {
            await context.Database.EnsureCreatedAsync();
            logger.LogInformation("Initializing database");

            logger.LogInformation("Initializing User Roles");
            await InitializeRoles(roleManager);
            
            logger.LogInformation("Initializing subjects");
            var informatik = new Subject() { Name = "Informatik" };
            await subjectManager.Create(informatik);

            logger.LogInformation("Initializing User data");
            const string password = "Passwd1!";
            var admin = new ApplicationUser
            {
                UserName = "admin",
                FirstName = "Admin",
                LastName = "Istrator",
                Email = "fstv-natwi-technik-oeh@uibk.ac.at",
                EmailConfirmed = true,
                Subject = informatik
            };
            
            if ((await userManager.Create(admin, password)).Succeeded)
            {
                await userManager.AddToRole(admin, UserRoles.Admin);
                await userManager.AddToRole(admin, UserRoles.User);
            }
            else logger.LogInformation("Could not add admin, user may already exist");
        }
        else
        {
            logger.LogInformation("Database already exists, no data will be modified or created");
        }
    } 
    
}