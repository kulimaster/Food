using MediatR;

namespace Food.Application.DailyLogEntries.Commands.CreateDailyLogEntry;

public sealed record CreateDailyLogEntryCommand(
    Guid ItemId,
    DateTime? LogDate
) : IRequest<Guid>;

