using Microsoft.EntityFrameworkCore;
using UrlShortener.Api.Models;

namespace UrlShortener.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<UrlMapping> UrlMappings => Set<UrlMapping>();
    public DbSet<ClickEvent> ClickEvents => Set<ClickEvent>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>()
            .HasIndex(user => user.Username)
            .IsUnique();

        modelBuilder.Entity<UrlMapping>()
            .HasIndex(mapping => mapping.ShortUrl)
            .IsUnique();

        modelBuilder.Entity<UrlMapping>()
            .HasOne(mapping => mapping.User)
            .WithMany(user => user.UrlMappings)
            .HasForeignKey(mapping => mapping.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ClickEvent>()
            .HasOne(click => click.UrlMapping)
            .WithMany(mapping => mapping.ClickEvents)
            .HasForeignKey(click => click.UrlMappingId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
