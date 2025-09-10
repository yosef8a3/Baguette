using Baguette.Domain;
using Baguette.Domain.Entities;

namespace Baguette.Application.Interfaces;

public interface IAuditLogRepository : IMongoRepository<AuditLog, Guid>
{
}
