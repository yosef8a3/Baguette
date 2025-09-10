using Baguette.Application.Interfaces;
using Baguette.Domain.Entities;
using MongoDB.Driver;

namespace Baguette.Infrastructure.Persistence.Repositories;

public class AuditLogRepository :  MongoRepository<AuditLog, Guid>, IAuditLogRepository
{
    public AuditLogRepository(IServiceProvider serviceProvider)
      : base(serviceProvider)
    {
    }
}
