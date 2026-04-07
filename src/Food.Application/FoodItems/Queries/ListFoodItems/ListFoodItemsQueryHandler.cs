using Food.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Food.Application.FoodItems.Queries.ListFoodItems;

public sealed class ListFoodItemsQueryHandler : IRequestHandler<ListFoodItemsQuery, IReadOnlyList<FoodItem>>
{
    private readonly DbContext _context;

    public ListFoodItemsQueryHandler(DbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<FoodItem>> Handle(ListFoodItemsQuery request, CancellationToken cancellationToken)
    {
        var items = await _context.Set<FoodItem>()
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return items;
    }
}

