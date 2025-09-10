using Baguette.Application.Interfaces;
using Baguette.Domain.Entities;
using Baguette.Infrastructure.Persistence.Repositories;

namespace Baguette.Infrastructure.Perstence.Repositories;

public class InventoryRepository : MongoRepository<InventoryItem, Guid>, IInventoryRepository
{
    public InventoryRepository(IServiceProvider serviceProvider)
       : base(serviceProvider)
    {
    }
}
