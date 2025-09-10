using Baguette.Application.Commands.Orders;
using Baguette.Application.DTOs;
using Baguette.Application.Queries.Orders;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Baguette.Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly IMediator _mediator;

    public OrdersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    [Authorize(Roles = "Customer")]
    public async Task<ActionResult<OrderDto>> Create([FromBody] CreateOrderCommand command)
    {
        var CustomerId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var cmd = command with { CustomerId = CustomerId };

        var result = await _mediator.Send(cmd);
        return Ok(result);
    }

    [HttpGet("my")]
    [Authorize(Roles = "Customer")]
    public async Task<ActionResult<List<OrderDto>>> GetMyOrders([FromQuery] GetOrdersByCustomerIdQuery command)
    {
        //var customerId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
//var cmd = command with { CustomerId = customerId! };
        var result = await _mediator.Send(command);
        return Ok(result);
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<List<OrderDto>>> GetAllOrders()
    {
        var result = await _mediator.Send(new GetAllOrdersQuery());
        return Ok(result);
    }

    [HttpGet("{id}")]
    [Authorize(Roles = "Admin,Customer")]
    public async Task<ActionResult<OrderDto>> GetById(string id)
    {
        var result = await _mediator.Send(new GetOrderByIdQuery(id));
        if (result is null) return NotFound();
        return Ok(result);
    }

    [HttpPut("{id}/pay")]
    [Authorize(Roles = "Admin,Customer")]
    public async Task<ActionResult<OrderDto>> MarkAsPaid(string id)
    {
        var result = await _mediator.Send(new MarkOrderAsPaidCommand(id));
        return Ok(result);
    }

    [HttpGet("unpaid")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<List<OrderDto>>> GetUnpaidOrders()
    {
        var result = await _mediator.Send(new GetUnpaidOrdersQuery());
        return Ok(result);
    }

    [HttpGet("overdue")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<List<OrderDto>>> GetOverdueOrders()
    {
        var result = await _mediator.Send(new GetOverdueOrdersQuery());
        return Ok(result);
    }
}
