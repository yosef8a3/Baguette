using Baguette.Domain;
using Baguette.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Baguette.Application.Interfaces
{
    public interface IUserRepository : IMongoRepository<User, Guid>
    {
    }
}
