namespace Food.Api.Contracts.FoodItems;

public sealed record CreateFoodItemRequest(
    string Name,
    decimal Kcal,
    decimal Proteins,
    decimal Carbs,
    decimal Fats,
    IReadOnlyCollection<string> Tags
);

