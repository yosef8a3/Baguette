using Baguette.Domain.Entities;

namespace Baguette.Application.Interfaces;

public interface INotificationService
{
    Task<List<string>> GetInventoryAlertsAsync();
    Task<List<string>> GetCustomerAlertsAsync();
}
