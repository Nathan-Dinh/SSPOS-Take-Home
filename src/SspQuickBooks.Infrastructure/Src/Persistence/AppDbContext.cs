// SspQuickBooks.Infrastructure/Persistence/AppDbContext.cs
using Microsoft.EntityFrameworkCore;
using SspQuickBooks.Domain.Src.Entities;

namespace SspQuickBooks.Infrastructure.Src.Persistence;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<WebhookEvent> WebhookDeliveries => Set<WebhookEvent>(); public DbSet<Installation> Installations => Set<Installation>();
    public DbSet<Location> Locations => Set<Location>();
    public DbSet<EndOfDaySummary> EndOfDaySummaries => Set<EndOfDaySummary>();
    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<EndOfDaySummary>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.InstallationId, x.BusinessDate }).IsUnique();
            e.HasOne<Installation>()
                .WithMany()
                .HasForeignKey(x => x.InstallationId)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasOne<Location>()
                .WithMany()
                .HasForeignKey(x => x.LocationId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        b.Entity<Installation>(e =>
        {
            e.HasKey(x => x.InstallationId);
            e.Property(x => x.InstallationId).ValueGeneratedNever();
            e.Property(x => x.Status).HasConversion<string>();
            e.HasOne<Location>()
                .WithMany()
                .HasForeignKey(x => x.LocationId)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(x => x.LocationId)
                .IsUnique()
                .HasFilter("\"Status\" = 'Active'");
        });

        b.Entity<Location>(e =>
        {
            e.HasKey(x => x.LocationId);
            e.Property(x => x.LocationId).ValueGeneratedNever();
        });

        b.Entity<WebhookEvent>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.EventId, x.Sequence }).IsUnique();
        });
    }
}