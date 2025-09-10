using Baguette.Application.Interfaces;
using Baguette.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Baguette.Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class AuditLogsController : BaguetteControllerBase
{
    private readonly IAuditLogRepository _repository;

    public AuditLogsController(IAuditLogRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<IActionResult> GetLogs()
    {
        var logs = await _repository.GetAllAsync();
        return BaguetteFindOk(logs);
    }
}
