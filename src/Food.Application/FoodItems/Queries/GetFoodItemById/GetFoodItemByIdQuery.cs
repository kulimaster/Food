using Food.Domain.Entities;
using MediatR;

namespace Food.Application.FoodItems.Queries.GetFoodItemById;

public sealed record GetFoodItemByIdQuery(Guid Id) : IRequest<FoodItem?>;

