using Baguette.Application.Interfaces;
using Baguette.Domain.Entities;
using MongoDB.Driver;

namespace Baguette.Infrastructure.Persistence.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly IMongoCollection<Order> _collection;

    public OrderRepository(IMongoDatabase database)
    {
        _collection = database.GetCollection<Order>("Orders");
    }

    public async Task CreateAsync(Order order) =>
        await _collection.InsertOneAsync(order);

    public async Task<Order?> GetByIdAsync(string id) =>
        await _collection.Find(o => o.Id == id).FirstOrDefaultAsync();

    public async Task<List<Order>> GetByCustomerIdAsync(string customerId) =>
        await _collection.Find(o => o.CustomerId == customerId).ToListAsync();

    public async Task<List<Order>> GetAllAsync() =>
    await _collection.Find(_ => true).ToListAsync();

    public async Task<List<Order>> GetUnpaidAsync() =>
    await _collection.Find(o => o.PaymentStatus == Domain.Enums.PaymentStatus.Pending).ToListAsync();

    public async Task UpdateAsync(Order order) =>
        await _collection.ReplaceOneAsync(o => o.Id == order.Id, order);

    public async Task<List<Order>> GetOverdueAsync(DateTime now)
    {
        return await _collection.Find(o =>
            o.PaymentStatus == Domain.Enums.PaymentStatus.Pending &&
            o.CreatedAt < now.AddDays(-30) // فرض: سررسید 30 روزه
        ).ToListAsync();
    }

}
