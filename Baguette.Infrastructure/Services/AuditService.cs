using Baguette.Application.Interfaces;
using Baguette.Domain.Entities;
using System.Security.Claims;

namespace Baguette.Infrastructure.Services;

public class AuditService
{
    private readonly IAuditLogRepository _repository;

    public AuditService(IAuditLogRepository repository)
    {
        _repository = repository;
    }

    public async Task LogAsync(ClaimsPrincipal user, string action, string details)
    {
        var log = new AuditLog
        {
            Action = action,
            UserId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "Unknown",
            Role = user.FindFirst(ClaimTypes.Role)?.Value ?? "Unknown",
            Details = details
        };

        await _repository.AddAsync(log);
    }
}
