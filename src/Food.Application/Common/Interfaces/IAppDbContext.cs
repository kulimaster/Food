using Food.Domain.Entities;

namespace Food.Application.Common.Interfaces;

public interface IAppDbContext
{
    IQueryable<FoodItem> FoodItems { get; }
    IQueryable<DailyLogEntry> DailyLogEntries { get; }

    Task AddFoodItemAsync(FoodItem item, CancellationToken cancellationToken = default);
    Task AddDailyLogEntryAsync(DailyLogEntry entry, CancellationToken cancellationToken = default);

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
