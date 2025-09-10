using Baguette.Domain;
using Baguette.Domain.Entities;

namespace Baguette.Application.Interfaces;

public interface IInventoryRepository : IMongoRepository<InventoryItem, Guid>
{
}
