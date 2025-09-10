using MediatR;
using Baguette.Application.DTOs;
using Baguette.Application.Interfaces;

namespace Baguette.Application.Queries.Orders;

public record GetUnpaidOrdersQuery() : IRequest<List<OrderDto>>;

public class GetUnpaidOrdersQueryHandler : IRequestHandler<GetUnpaidOrdersQuery, List<OrderDto>>
{
    private readonly IOrderRepository _repository;

    public GetUnpaidOrdersQueryHandler(IOrderRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<OrderDto>> Handle(GetUnpaidOrdersQuery request, CancellationToken cancellationToken)
    {
        var orders = await _repository.GetUnpaidAsync();
        return orders.Select(o => new OrderDto(o.Id, o.CustomerId, o.TotalPrice,
            o.PaymentStatus.ToString(), o.OrderStatus.ToString(), o.CreatedAt)).ToList();
    }
}
