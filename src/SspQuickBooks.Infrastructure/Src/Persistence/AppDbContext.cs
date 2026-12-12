// SspQuickBooks.Infrastructure/Persistence/AppDbContext.cs
using Microsoft.EntityFrameworkCore;
using SspQuickBooks.Domain.Src.Entities;

namespace SspQuickBooks.Infrastructure.Src.Persistence;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<WebhookEvent> WebhookDeliveries => Set<WebhookEvent>();
    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<WebhookEvent>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.EventId, x.Sequence }).IsUnique();
            e.Property(x => x.Status).HasConversion<string>();
        });
    }
}