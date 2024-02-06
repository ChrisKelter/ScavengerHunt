using System.Reflection;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Schnitzel;
using Schnitzel.Data;
using Schnitzel.Data.Model;
using Schnitzel.Hubs;
using Schnitzel.Manager;
using Schnitzel.Manager.impl;
using ConfigurationManager = Schnitzel.Manager.impl.ConfigurationManager;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddScoped<IContextManager, DbContextManager>();
builder.Services.AddScoped<IApplicationUserManager, ApplicationUserManager>();
builder.Services.AddScoped<ITokenManager, TokenManager>();
builder.Services.AddScoped<IAuthenticationManager, AuthenticationManager>();
builder.Services.AddScoped<IMailManager, MailManager>();
builder.Services.AddScoped<IFileManager, FileManager>();
builder.Services.AddScoped<ITeamManager, TeamManager>();
builder.Services.AddScoped<ISubjectManager, SubjectManager>();
builder.Services.AddScoped<IPlaceManager, PlaceManager>();
builder.Services.AddScoped<IConfigurationManager, ConfigurationManager>();
builder.Services.AddScoped<IPlacePointsManager, PlacePointsManager>();
builder.Services.AddScoped<IPlaceCaptureManager, PlaceCaptureManager>();
builder.Services.AddScoped<IGameManager, GameManager>();
builder.Services.AddScoped<IScoreboardManager, ScoreboardManager>();
builder.Services.AddScoped<IFeedbackManager, FeedbackManager>();
builder.Services.AddScoped<IMilestoneManager, MilestoneManager>();
builder.Services.AddScoped<IUserMilestoneManager, UserMilestoneManager>();


builder.Services.AddControllersWithViews();
builder.Services.AddSignalR();

// add connection to database
if (builder.Environment.IsDevelopment())
{
    builder.Services.AddDbContext<SchnitzelDbContext>(options =>
        options.UseSqlite("Data Source=schnitzel.db"));
    builder.Services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo { Title = "Schitzel Backend", Version = "v1" });
            
            var jwtSecurityScheme = new OpenApiSecurityScheme
            {
                Scheme = "bearer",
                BearerFormat = "JWT",
                Name = "JWT Authentication",
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.Http,

                Reference = new OpenApiReference
                {
                    Id = JwtBearerDefaults.AuthenticationScheme,
                    Type = ReferenceType.SecurityScheme
                }
            };

            options.AddSecurityDefinition(jwtSecurityScheme.Reference.Id, jwtSecurityScheme);

            options.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                { jwtSecurityScheme, Array.Empty<string>() }
            });

            var xmlFilename = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
            options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFilename));
        }
    );
}

else
{
    var connectionString = builder.Configuration.GetConnectionString("SchnitzelContext");
    builder.Services.AddDbContext<SchnitzelDbContext>(options =>
    {
        options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
    });
}

// For Identity
builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
    .AddEntityFrameworkStores<SchnitzelDbContext>()
    .AddDefaultTokenProviders();

builder.Services.Configure<IdentityOptions>(options =>
{
    options.ClaimsIdentity.UserNameClaimType = JwtClaimNames.Name;
    options.ClaimsIdentity.UserIdClaimType = JwtClaimNames.Sub;
    options.ClaimsIdentity.RoleClaimType = JwtClaimNames.Roles;

    // configure SignIn options
    options.SignIn.RequireConfirmedEmail = true;

    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 8;
});

// Adding Authentication  
builder.Services.AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
    })

    // Adding Jwt Bearer  
    .AddJwtBearer(options =>
    {
        options.SaveToken = true;
        options.RequireHttpsMetadata = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidAudience = builder.Configuration["AuthOptions:ValidAudience"],
            ValidIssuer = builder.Configuration["AuthOptions:ValidIssuer"],
            IssuerSigningKey =
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["AuthOptions:Secret"]))
        };
    });


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(option =>
    {
        option.SwaggerEndpoint("/swagger/v1/swagger.json", "Schnitzel Backend");
    });
    app.UseHttpsRedirection();
}

// init mock data for database and file manager
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var logger = services.GetRequiredService<ILogger<Program>>();
    try
    {
        if (app.Environment.IsDevelopment())
        {
            logger.LogInformation("Started database initializer in development env");
            DbInitializer.Initialize(services).Wait();
        }
        else if (app.Environment.IsProduction())
        {
            logger.LogInformation("Started database initializer in production env");
            DbInitializer.InitializeProduction(services).Wait();
        }

        else
        {
            logger.LogError("Undefined environment, database not initialized");
        }
        
    }
    catch (Exception e)
    {
        logger.LogError(e, "An error occurred creating the DB");
        throw;
    }

    // Initialize storage 
    var fileManager = services.GetRequiredService<IFileManager>();
    fileManager.InitializeStorage();
}

app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();


app.MapControllerRoute(
    "default",
    "{controller}/{action=Index}/{id?}");

app.MapFallbackToFile("index.html");

// signalR endpoints
app.UseEndpoints(endpoints =>
{
    endpoints.MapControllers();
    endpoints.MapHub<TeamHub>("/hub/team");
    endpoints.MapHub<ScoreboardHub>("/hub/scoreboard");
});


app.Run();

// so we can used for testing
// Details see: https://docs.microsoft.com/en-us/aspnet/core/migration/50-to-60-samples?view=aspnetcore-6.0

namespace Schnitzel
{
    public class Program
    {
    }
}