using Food.Domain.Entities;
using MediatR;

namespace Food.Application.DailyLogEntries.Queries.GetDailyLogEntryById;

public sealed record GetDailyLogEntryByIdQuery(Guid Id) : IRequest<DailyLogEntry?>;

