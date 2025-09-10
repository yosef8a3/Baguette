using Baguette.Application.Interfaces;
using Baguette.Domain.Entities;

namespace Baguette.Infrastructure.Persistence.Repositories
{
    public class UserRepository : MongoRepository<User, Guid>, IUserRepository
    {
        public UserRepository(IServiceProvider serviceProvider)
          : base(serviceProvider)
        {
        }
    }
}
