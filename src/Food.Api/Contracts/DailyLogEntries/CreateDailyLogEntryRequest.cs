namespace Food.Api.Contracts.DailyLogEntries;

public sealed record CreateDailyLogEntryRequest(
    Guid ItemId,
    DateTime? LogDate
);

