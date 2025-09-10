using MediatR;
using Baguette.Application.DTOs;
using Baguette.Application.Interfaces;

namespace Baguette.Application.Queries.Orders;

public record GetAllOrdersQuery() : IRequest<List<OrderDto>>;

public class GetAllOrdersQueryHandler : IRequestHandler<GetAllOrdersQuery, List<OrderDto>>
{
    private readonly IOrderRepository _repository;

    public GetAllOrdersQueryHandler(IOrderRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<OrderDto>> Handle(GetAllOrdersQuery request, CancellationToken cancellationToken)
    {
        var orders = await _repository.GetAllAsync();
        return orders.Select(o => new OrderDto(o.Id, o.CustomerId, o.TotalPrice,
            o.PaymentStatus.ToString(), o.OrderStatus.ToString(), o.CreatedAt)).ToList();
    }
}
