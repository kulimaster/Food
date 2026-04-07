using MediatR;

namespace Food.Application.FoodItems.Commands.CreateFoodItem;

public sealed record CreateFoodItemCommand(
    string Name,
    decimal Kcal,
    decimal Proteins,
    decimal Carbs,
    decimal Fats,
    IReadOnlyCollection<string> Tags
) : IRequest<Guid>;

