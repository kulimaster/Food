using Food.Domain.Entities;
using MediatR;

namespace Food.Application.FoodItems.Queries.ListFoodItems;

public sealed record ListFoodItemsQuery() : IRequest<IReadOnlyList<FoodItem>>;

