using Baguette.Domain.Entities;

namespace Baguette.Application.Interfaces;

public interface IOrderRepository
{
    Task CreateAsync(Order order);
    Task<Order?> GetByIdAsync(string id);
    Task<List<Order>> GetByCustomerIdAsync(string customerId);
    Task<List<Order>> GetAllAsync();
    Task<List<Order>> GetUnpaidAsync();
    Task UpdateAsync(Order order);
    Task<List<Order>> GetOverdueAsync(DateTime now);
}
