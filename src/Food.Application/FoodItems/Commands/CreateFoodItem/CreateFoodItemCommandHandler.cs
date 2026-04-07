using Food.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Food.Application.FoodItems.Commands.CreateFoodItem;

public sealed class CreateFoodItemCommandHandler : IRequestHandler<CreateFoodItemCommand, Guid>
{
    private readonly DbContext _context;

    public CreateFoodItemCommandHandler(DbContext context)
    {
        _context = context;
    }

    public async Task<Guid> Handle(CreateFoodItemCommand request, CancellationToken cancellationToken)
    {
        var entity = new FoodItem
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Kcal = request.Kcal,
            Proteins = request.Proteins,
            Carbs = request.Carbs,
            Fats = request.Fats,
            Tags = request.Tags.ToList()
        };

        await _context.Set<FoodItem>().AddAsync(entity, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        return entity.Id;
    }
}


