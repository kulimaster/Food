using Food.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Food.Infrastructure.Persistence.Contexts;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<FoodItem> FoodItems { get; set; } = null!;

    public DbSet<DailyLogEntry> DailyLogEntries { get; set; } = null!;


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
