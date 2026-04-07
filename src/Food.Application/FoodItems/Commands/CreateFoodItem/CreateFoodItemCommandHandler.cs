using Food.Application.Common.Interfaces;
using Food.Domain.Entities;
using MediatR;

namespace Food.Application.FoodItems.Commands.CreateFoodItem;

public sealed class CreateFoodItemCommandHandler : IRequestHandler<CreateFoodItemCommand, Guid>
{
    private readonly IAppDbContext _context;

    public CreateFoodItemCommandHandler(IAppDbContext context)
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

        await _context.AddFoodItemAsync(entity, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        return entity.Id;
    }
}


