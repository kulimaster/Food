using Food.Api.Contracts.FoodItems;
using Food.Application.FoodItems.Commands.CreateFoodItem;
using Food.Application.FoodItems.Queries.GetFoodItemById;
using Food.Application.FoodItems.Queries.ListFoodItems;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Food.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class FoodItemsController : ControllerBase
{
    private readonly IMediator _mediator;

    public FoodItemsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<ActionResult<FoodItemResponse>> Create([FromBody] CreateFoodItemRequest request, CancellationToken cancellationToken)
    {
        var id = await _mediator.Send(
            new CreateFoodItemCommand(
                request.Name,
                request.Kcal,
                request.Proteins,
                request.Carbs,
                request.Fats,
                request.Tags
            ),
            cancellationToken);

        var created = new FoodItemResponse(
            id,
            request.Name,
            request.Kcal,
            request.Proteins,
            request.Carbs,
            request.Fats,
            request.Tags
        );

        return CreatedAtAction(nameof(GetById), new { id }, created);
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyCollection<FoodItemResponse>>> GetAll(CancellationToken cancellationToken)
    {
        var items = await _mediator.Send(new ListFoodItemsQuery(), cancellationToken);

        var response = items
            .Select(x => new FoodItemResponse(
                x.Id,
                x.Name,
                x.Kcal,
                x.Proteins,
                x.Carbs,
                x.Fats,
                x.Tags))
            .ToList();

        return Ok(response);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<FoodItemResponse>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var item = await _mediator.Send(new GetFoodItemByIdQuery(id), cancellationToken);

        if (item is null)
        {
            return NotFound();
        }

        var response = new FoodItemResponse(
            item.Id,
            item.Name,
            item.Kcal,
            item.Proteins,
            item.Carbs,
            item.Fats,
            item.Tags
        );

        return Ok(response);
    }
}

