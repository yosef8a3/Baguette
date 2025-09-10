using MediatR;
using Baguette.Application.DTOs;
using Baguette.Application.Interfaces;

namespace Baguette.Application.Queries.Orders;

public record GetOrdersByCustomerIdQuery(string CustomerId) : IRequest<List<OrderDto>>;

public class GetOrdersByCustomerIdQueryHandler : IRequestHandler<GetOrdersByCustomerIdQuery, List<OrderDto>>
{
    private readonly IOrderRepository _repository;

    public GetOrdersByCustomerIdQueryHandler(IOrderRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<OrderDto>> Handle(GetOrdersByCustomerIdQuery request, CancellationToken cancellationToken)
    {
        var orders = await _repository.GetByCustomerIdAsync(request.CustomerId);
        return orders.Select(o => new OrderDto(o.Id, o.CustomerId, o.TotalPrice,
            o.PaymentStatus.ToString(), o.OrderStatus.ToString(), o.CreatedAt, o.Number)).ToList();
    }
}
