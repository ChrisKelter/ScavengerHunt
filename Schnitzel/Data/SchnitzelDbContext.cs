using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Schnitzel.Data.Model;
using Schnitzel.Manager;

namespace Schnitzel.Data;

public sealed class SchnitzelDbContext : IdentityDbContext<ApplicationUser>
{
    public SchnitzelDbContext(DbContextOptions<SchnitzelDbContext> options) : base(options)
    {
        ChangeTracker.StateChanged += OnEntityStateChanged;
    }

    // Add DbSet of models here
    public DbSet<RefreshToken> RefreshTokens { get; set; } = null!;
    public DbSet<FileData> FileData { get; set; } = null!;
    public DbSet<Team> Team { get; set; } = null!;
    public DbSet<Configuration> Configuration { get; set; } = null!;
    public DbSet<Place> Place { get; set; } = null!;
    public DbSet<PlaceCapture> PlaceCapture { get; set; } = null!;
    public DbSet<PlacePoints> PlacePoints { get; set; } = null!;
    public DbSet<Subject> Subject { get; set; } = null!;

    public DbSet<Milestone> Milestone { get; set; } = null!;

    public DbSet<UserMilestone> UserMilestone { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        
        
        // Modify models for ex. relationships between models
        modelBuilder.Entity<ApplicationUser>(builder =>
        {
            builder.HasOne(u => u.CreateObjectUser)
                .WithMany()
                .HasForeignKey(u => u.CreateObjectUserForeignKey)
                .OnDelete(DeleteBehavior.NoAction);
            builder
                .Navigation(u => u.Subject)
                .AutoInclude();
        });

        // Modify models for ex. relationships between models
        modelBuilder.Entity<ApplicationUser>(builder =>
        {
            builder.HasOne(u => u.CreateObjectUser)
                .WithMany()
                .HasForeignKey(u => u.CreateObjectUserForeignKey)
                .OnDelete(DeleteBehavior.NoAction);
            builder
                .Navigation(u => u.Subject)
                .AutoInclude();
        });

        modelBuilder.Entity<ApplicationUser>()
            .HasOne(u => u.UpdateObjectUser)
            .WithMany()
            .HasForeignKey(u => u.UpdateObjectUserForeignKey)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<ApplicationUser>()
            .HasMany(u => u.RefreshTokens)
            .WithOne(r => r.User)
            .OnDelete(DeleteBehavior.Cascade);

        // hasMany and With One is normally not needed EF can determine it on the fly
        modelBuilder.Entity<Team>(builder =>
        {
            builder
                .Navigation(t => t.Members)
                .AutoInclude();
            builder
                .HasMany(t => t.Members)
                .WithOne(u => u.Team)
                .OnDelete(DeleteBehavior.NoAction);
        });

        modelBuilder.Entity<Place>(builder =>
        {
            builder
                .HasOne(p => p.PlacePoints)
                .WithOne(p => p.Place)
                .HasForeignKey<PlacePoints>(b => b.PlaceId);
        });

        modelBuilder.Entity<Place>()
            .HasOne(p => p.Subject)
            .WithMany(s => s.Places)
            .OnDelete(DeleteBehavior.SetNull);

        base.OnModelCreating(modelBuilder);
    }
    
    /// <summary>
    /// Automatically sets the CreateObjectDateTime and/or UpdateObjectDateTime for ITrackingEntity
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private static void OnEntityStateChanged(object? sender, EntityStateChangedEventArgs e)
    {
        if (e.Entry.Entity is not ITrackingEntity entity) return;
        switch (e.NewState)
        {
            case EntityState.Modified:
                entity.UpdateObjectDateTime = DateTime.Now;
                break;
            case EntityState.Added:
                entity.CreateObjectDateTime = DateTime.Now;
                entity.UpdateObjectDateTime = DateTime.Now;
                break;
        }
    }
}