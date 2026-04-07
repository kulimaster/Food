using Food.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Food.Application.DailyLogEntries.Queries.ListDailyLogEntriesByItem;

public sealed class ListDailyLogEntriesByItemQueryHandler : IRequestHandler<ListDailyLogEntriesByItemQuery, IReadOnlyList<DailyLogEntry>>
{
    private readonly DbContext _context;

    public ListDailyLogEntriesByItemQueryHandler(DbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<DailyLogEntry>> Handle(ListDailyLogEntriesByItemQuery request, CancellationToken cancellationToken)
    {
        var entries = await _context.Set<DailyLogEntry>()
            .AsNoTracking()
            .Where(x => x.ItemId == request.ItemId)
            .Include(x => x.Item)
            .ToListAsync(cancellationToken);

        return entries;
    }
}

