namespace Food.Api.Contracts.FoodItems;

public sealed record FoodItemResponse(
    Guid Id,
    string Name,
    decimal Kcal,
    decimal Proteins,
    decimal Carbs,
    decimal Fats,
    IReadOnlyCollection<string> Tags
);

