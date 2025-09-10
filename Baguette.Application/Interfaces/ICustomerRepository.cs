using Baguette.Domain;
using Baguette.Domain.Entities;

namespace Baguette.Application.Interfaces;

public interface ICustomerRepository : IMongoRepository<Customer, Guid>
{
}

