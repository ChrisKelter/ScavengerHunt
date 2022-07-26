using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Schnitzel.Controllers;
using Schnitzel.Data.Model;

namespace Schnitzel.Data;

public class SchnitzelDbContext : IdentityDbContext<ApplicationUser>
{
    public SchnitzelDbContext(DbContextOptions<SchnitzelDbContext> options)
        : base(options)
    {
    }

    // Add DbSet of models here
    public DbSet<RefreshToken> RefreshTokens { get; set; } = null!;
    public DbSet<FileData> FileData { get; set; } = null!;
    public DbSet<Team> Team { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Modify models for ex. relationships between models
        modelBuilder.Entity<ApplicationUser>()
            .HasOne(u => u.CreateObjectUser)
            .WithMany()
            .HasForeignKey(u => u.CreateObjectUserForeignKey)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<ApplicationUser>()
            .HasOne(u => u.UpdateObjectUser)
            .WithMany()
            .HasForeignKey(u => u.UpdateObjectUserForeignKey)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<ApplicationUser>()
            .HasMany(u => u.RefreshTokens)
            .WithOne(r => r.User)
            .OnDelete(DeleteBehavior.Cascade);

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

        base.OnModelCreating(modelBuilder);
    }
}