using MediatR;
using Baguette.Domain.Entities;
using Baguette.Application.Interfaces;

namespace Baguette.Application.Commands.Inventory;

public record AddInventoryItemCommand(string MaterialName, double Quantity, string Unit, double MinThreshold)
    : IRequest<string>;

public class AddInventoryItemCommandHandler : IRequestHandler<AddInventoryItemCommand, string>
{
    private readonly IInventoryRepository _repository;

    public AddInventoryItemCommandHandler(IInventoryRepository repository)
    {
        _repository = repository;
    }

    public async Task<string> Handle(AddInventoryItemCommand request, CancellationToken cancellationToken)
    {
        var item = new InventoryItem(request.MaterialName, request.Quantity, request.Unit, request.MinThreshold);
        await _repository.AddAsync(item);
        return item.Id;
    }
}
