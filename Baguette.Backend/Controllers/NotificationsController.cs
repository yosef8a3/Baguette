using Baguette.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Baguette.Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NotificationsController : ControllerBase
{
    private readonly INotificationService _notificationService;

    public NotificationsController(INotificationService notificationService)
    {
        _notificationService = notificationService;
    }

    [HttpGet("inventory")]
    public async Task<ActionResult<List<string>>> GetInventoryAlerts()
    {
        var alerts = await _notificationService.GetInventoryAlertsAsync();
        return Ok(alerts);
    }

    [HttpGet("customers")]
    public async Task<ActionResult<List<string>>> GetCustomerAlerts()
    {
        var alerts = await _notificationService.GetCustomerAlertsAsync();
        return Ok(alerts);
    }
}
