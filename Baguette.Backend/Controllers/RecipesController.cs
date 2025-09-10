using Baguette.Application.Commands.Recipes;
using Baguette.Domain.ValueObjects;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Baguette.Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RecipesController : ControllerBase
{
    private readonly IMediator _mediator;

    public RecipesController(IMediator mediator) => _mediator = mediator;

    [HttpPost]
    public async Task<ActionResult<string>> Create([FromBody] CreateRecipeCommand command)
    {
        var result = await _mediator.Send(command);
        return Ok(result);
    }
}
