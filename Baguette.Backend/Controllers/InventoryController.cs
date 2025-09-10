using Baguette.Application.Commands.Inventory;
using Baguette.Application.Queries.Inventory;
using Baguette.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Baguette.Backend.Controllers;


[ApiController]
[Route("api/[controller]")]
public class InventoryController : ControllerBase
{
    private readonly IMediator _mediator;

    public InventoryController(IMediator mediator) => _mediator = mediator;

    [HttpPost]
    public async Task<ActionResult<string>> AddItem([FromBody] AddInventoryItemCommand command)
    {
        var result = await _mediator.Send(command);
        return Ok(result);
    }

    [HttpGet]
    public async Task<ActionResult<List<InventoryItem>>> GetAll()
    {
        var result = await _mediator.Send(new GetInventoryQuery());
        return Ok(result);
    }
}
