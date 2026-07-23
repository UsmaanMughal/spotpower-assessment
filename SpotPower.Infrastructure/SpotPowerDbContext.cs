using Microsoft.EntityFrameworkCore;
using SpotPower.Core;

namespace SpotPower.Infrastructure;

public class SpotPowerDbContext : DbContext
{
    public SpotPowerDbContext(DbContextOptions<SpotPowerDbContext> options)
        : base(options)
    {
    }

    public DbSet<AuctionResult> AuctionResults => Set<AuctionResult>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AuctionResult>()
            .HasIndex(result => new { result.DeliveryDate, result.Period })
            .IsUnique();

        base.OnModelCreating(modelBuilder);
    }
}
