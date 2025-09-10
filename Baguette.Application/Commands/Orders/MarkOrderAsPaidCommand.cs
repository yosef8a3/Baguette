using MediatR;
using Baguette.Application.DTOs;
using Baguette.Application.Interfaces;
using Baguette.Domain.Enums;
using Baguette.Domain.Exceptions;

namespace Baguette.Application.Commands.Orders;

public record MarkOrderAsPaidCommand(string OrderId) : IRequest<OrderDto>;

public class MarkOrderAsPaidCommandHandler : IRequestHandler<MarkOrderAsPaidCommand, OrderDto>
{
    private readonly IOrderRepository _repository;

    public MarkOrderAsPaidCommandHandler(IOrderRepository repository)
    {
        _repository = repository;
    }

    public async Task<OrderDto> Handle(MarkOrderAsPaidCommand request, CancellationToken cancellationToken)
    {
        var order = await _repository.GetByIdAsync(request.OrderId);
        if (order is null)
            throw new DomainException("Order not found");

        order.MarkAsPaid();
        await _repository.UpdateAsync(order);

        return new OrderDto(order.Id, order.CustomerId, order.TotalPrice,
            order.PaymentStatus.ToString(), order.OrderStatus.ToString(), order.CreatedAt);
    }
}
