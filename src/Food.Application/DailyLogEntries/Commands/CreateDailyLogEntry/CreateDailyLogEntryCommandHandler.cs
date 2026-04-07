using Food.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Food.Application.DailyLogEntries.Commands.CreateDailyLogEntry;

public sealed class CreateDailyLogEntryCommandHandler : IRequestHandler<CreateDailyLogEntryCommand, Guid>
{
    private readonly DbContext _context;

    public CreateDailyLogEntryCommandHandler(DbContext context)
    {
        _context = context;
    }

    public async Task<Guid> Handle(CreateDailyLogEntryCommand request, CancellationToken cancellationToken)
    {
        // Ensure the referenced FoodItem exists; treat this as an application-level integrity check
        var itemExists = await _context.Set<FoodItem>()
            .AsNoTracking()
            .AnyAsync(x => x.Id == request.ItemId, cancellationToken);

        if (!itemExists)
        {
            throw new InvalidOperationException($"FoodItem with id '{request.ItemId}' does not exist.");
        }

        var entity = new DailyLogEntry
        {
            Id = Guid.NewGuid(),
            ItemId = request.ItemId,
            LogDate = request.LogDate ?? DateTime.Today,
            CreatedAt = DateTime.UtcNow
        };

        await _context.Set<DailyLogEntry>().AddAsync(entity, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        return entity.Id;
    }
}


