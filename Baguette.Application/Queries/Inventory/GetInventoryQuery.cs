using MediatR;
using Baguette.Domain.Entities;
using Baguette.Application.Interfaces;

namespace Baguette.Application.Queries.Inventory;

public record GetInventoryQuery() : IRequest<List<InventoryItem>>;

public class GetInventoryQueryHandler : IRequestHandler<GetInventoryQuery, List<InventoryItem>>
{
    private readonly IInventoryRepository _repository;

    public GetInventoryQueryHandler(IInventoryRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<InventoryItem>> Handle(GetInventoryQuery request, CancellationToken cancellationToken)
    {
        return await _repository.GetAllAsync();
    }
}
