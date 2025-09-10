using Baguette.Application.Interfaces;
using Baguette.Domain.Entities;
using MongoDB.Driver;

namespace Baguette.Infrastructure.Persistence.Repositories;

public class CustomerRepository : MongoRepository<Customer, Guid>, ICustomerRepository
{
    public CustomerRepository(IServiceProvider serviceProvider)
      : base(serviceProvider)
    {
    }
}
