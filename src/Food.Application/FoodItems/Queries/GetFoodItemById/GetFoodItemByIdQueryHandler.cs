using Food.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Food.Application.FoodItems.Queries.GetFoodItemById;

public sealed class GetFoodItemByIdQueryHandler : IRequestHandler<GetFoodItemByIdQuery, FoodItem?>
{
    private readonly DbContext _context;

    public GetFoodItemByIdQueryHandler(DbContext context)
    {
        _context = context;
    }

    public async Task<FoodItem?> Handle(GetFoodItemByIdQuery request, CancellationToken cancellationToken)
    {
        return await _context.Set<FoodItem>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);
    }
}

