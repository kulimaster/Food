using Food.Api.Contracts.DailyLogEntries;
using Food.Application.DailyLogEntries.Commands.CreateDailyLogEntry;
using Food.Application.DailyLogEntries.Queries.GetDailyLogEntryById;
using Food.Application.DailyLogEntries.Queries.ListDailyLogEntriesByItem;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Food.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class DailyLogEntriesController : ControllerBase
{
    private readonly IMediator _mediator;

    public DailyLogEntriesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<ActionResult<DailyLogEntryResponse>> Create([FromBody] CreateDailyLogEntryRequest request, CancellationToken cancellationToken)
    {
        var id = await _mediator.Send(
            new CreateDailyLogEntryCommand(
                request.ItemId,
                request.LogDate
            ),
            cancellationToken);

        // We can either re-query, or construct from request + now; here we keep it simple
        var created = new DailyLogEntryResponse(
            id,
            request.ItemId,
            request.LogDate ?? DateTime.Today,
            DateTime.UtcNow,
            null
        );

        return CreatedAtAction(nameof(GetById), new { id }, created);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<DailyLogEntryResponse>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var entry = await _mediator.Send(new GetDailyLogEntryByIdQuery(id), cancellationToken);

        if (entry is null)
        {
            return NotFound();
        }

        var response = new DailyLogEntryResponse(
            entry.Id,
            entry.ItemId,
            entry.LogDate,
            entry.CreatedAt,
            entry.Item?.Name
        );

        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyCollection<DailyLogEntryResponse>>> GetByItem([FromQuery] Guid itemId, CancellationToken cancellationToken)
    {
        if (itemId == Guid.Empty)
        {
            return BadRequest("itemId is required.");
        }

        var entries = await _mediator.Send(new ListDailyLogEntriesByItemQuery(itemId), cancellationToken);

        var response = entries
            .Select(x => new DailyLogEntryResponse(
                x.Id,
                x.ItemId,
                x.LogDate,
                x.CreatedAt,
                x.Item?.Name))
            .ToList();

        return Ok(response);
    }
}

