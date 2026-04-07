namespace Food.Api.Contracts.DailyLogEntries;

public sealed record DailyLogEntryResponse(
    Guid Id,
    Guid ItemId,
    DateTime LogDate,
    DateTime CreatedAt,
    string? ItemName
);

