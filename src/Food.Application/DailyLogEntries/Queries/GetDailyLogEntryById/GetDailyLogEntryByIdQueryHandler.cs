using Food.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Food.Application.DailyLogEntries.Queries.GetDailyLogEntryById;

public sealed class GetDailyLogEntryByIdQueryHandler : IRequestHandler<GetDailyLogEntryByIdQuery, DailyLogEntry?>
{
    private readonly DbContext _context;

    public GetDailyLogEntryByIdQueryHandler(DbContext context)
    {
        _context = context;
    }

    public async Task<DailyLogEntry?> Handle(GetDailyLogEntryByIdQuery request, CancellationToken cancellationToken)
    {
        return await _context.Set<DailyLogEntry>()
            .AsNoTracking()
            .Include(x => x.Item)
            .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);
    }
}

