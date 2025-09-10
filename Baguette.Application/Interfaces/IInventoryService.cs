using Baguette.Domain.Entities;

namespace Baguette.Application.Interfaces;

public interface IInventoryService
{
    Task ConsumeForProductAsync(Product product);
}
