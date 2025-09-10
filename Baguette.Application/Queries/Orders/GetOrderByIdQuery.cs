using MediatR;
using Baguette.Application.DTOs;
using Baguette.Application.Interfaces;

namespace Baguette.Application.Queries.Orders;

public record GetOrderByIdQuery(string Id) : IRequest<OrderDto?>;

public class GetOrderByIdQueryHandler : IRequestHandler<GetOrderByIdQuery, OrderDto?>
{
    private readonly IOrderRepository _orderRepository;

    public GetOrderByIdQueryHandler(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task<OrderDto?> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
    {
        var order = await _orderRepository.GetByIdAsync(request.Id);
        if (order is null) return null;

        return new OrderDto(order.Id, order.CustomerId, order.TotalPrice,
            order.PaymentStatus.ToString(), order.OrderStatus.ToString(), order.CreatedAt);
    }
}
