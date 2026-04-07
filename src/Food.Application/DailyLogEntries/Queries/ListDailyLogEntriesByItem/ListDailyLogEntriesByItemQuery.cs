using Food.Domain.Entities;
using MediatR;

namespace Food.Application.DailyLogEntries.Queries.ListDailyLogEntriesByItem;

public sealed record ListDailyLogEntriesByItemQuery(Guid ItemId) : IRequest<IReadOnlyList<DailyLogEntry>>;

