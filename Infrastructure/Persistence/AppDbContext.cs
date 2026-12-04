using Microsoft.EntityFrameworkCore;
using SmartQueue.Domain.Entities;

namespace SmartQueue.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<QueueItem> QueueItems => Set<QueueItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<QueueItem>(entity =>
        {
            entity.ToTable("QueueItems");
            entity.HasKey(x => x.Id);

            entity.Property(x => x.Name)
                  .IsRequired()
                  .HasMaxLength(150);

            entity.Property(x => x.CreatedAt)
                  .IsRequired();

            entity.Property(x => x.Status)
                  .IsRequired()
                  .HasConversion<string>()
                  .HasMaxLength(20);

            entity.HasIndex(x => new { x.Status, x.CreatedAt });
        });
    }
}
