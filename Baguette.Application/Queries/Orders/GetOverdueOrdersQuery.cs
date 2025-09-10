using MediatR;
using Baguette.Application.DTOs;
using Baguette.Application.Interfaces;

namespace Baguette.Application.Queries.Orders;

public record GetOverdueOrdersQuery() : IRequest<List<OrderDto>>;

public class GetOverdueOrdersQueryHandler : IRequestHandler<GetOverdueOrdersQuery, List<OrderDto>>
{
    private readonly IOrderRepository _repository;

    public GetOverdueOrdersQueryHandler(IOrderRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<OrderDto>> Handle(GetOverdueOrdersQuery request, CancellationToken cancellationToken)
    {
        var overdueOrders = await _repository.GetOverdueAsync(DateTime.UtcNow);
        return overdueOrders.Select(o => new OrderDto(
            o.Id, o.CustomerId, o.TotalPrice,
            o.PaymentStatus.ToString(), o.OrderStatus.ToString(), o.CreatedAt
        )).ToList();
    }
}
