using Food.Application.Common.Interfaces;
using Food.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Food.Infrastructure.Persistence.Contexts;

public class AppDbContext : DbContext, IAppDbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<FoodItem> FoodItems { get; set; } = null!;

    public DbSet<DailyLogEntry> DailyLogEntries { get; set; } = null!;

    IQueryable<FoodItem> IAppDbContext.FoodItems => FoodItems;

    IQueryable<DailyLogEntry> IAppDbContext.DailyLogEntries => DailyLogEntries;

    public Task AddFoodItemAsync(FoodItem item, CancellationToken cancellationToken = default)
    {
        return FoodItems.AddAsync(item, cancellationToken).AsTask();
    }

    public Task AddDailyLogEntryAsync(DailyLogEntry entry, CancellationToken cancellationToken = default)
    {
        return DailyLogEntries.AddAsync(entry, cancellationToken).AsTask();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
