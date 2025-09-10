using Baguette.Application.Interfaces;
using Baguette.Domain.Entities;
using MongoDB.Driver;

namespace Baguette.Infrastructure.Services;

public class NotificationService : INotificationService
{
    private readonly IMongoCollection<InventoryItem> _inventory;
    private readonly IMongoCollection<Customer> _customers;
    private readonly IMongoCollection<Order> _orders;   // ✅ این خط اضافه بشه

    public NotificationService(IMongoDatabase database)
    {
        _inventory = database.GetCollection<InventoryItem>("Inventory");
        _customers = database.GetCollection<Customer>("Customers");
        _orders = database.GetCollection<Order>("Orders"); // ✅ این خط هم اضافه بشه
    }

    public async Task<List<string>> GetInventoryAlertsAsync()
    {
        var alerts = new List<string>();
        var items = await _inventory.Find(_ => true).ToListAsync();

        foreach (var item in items)
        {
            if (item.Quantity < item.MinThreshold)
                alerts.Add($"⚠️ Inventory low: {item.MaterialName} ({item.Quantity}{item.Unit})");
        }

        return alerts;
    }

    public async Task<List<string>> GetCustomerAlertsAsync()
    {
        var alerts = new List<string>();
        var customers = await _customers.Find(_ => true).ToListAsync();
        var now = DateTime.UtcNow;

        foreach (var customer in customers)
        {
            if (customer.PaymentTerms.DueDate.Date <= now.Date)
                alerts.Add($"⚠️ Payment due for customer {customer.Name} (Phone: {customer.PhoneNumber})");
        }

        // 🔥 سفارش‌های معوق
        var overdueOrders = await _orders.Find(o =>
            o.PaymentStatus == Domain.Enums.PaymentStatus.Pending &&
            o.CreatedAt < now.AddDays(-30)
        ).ToListAsync();

        foreach (var order in overdueOrders)
        {
            alerts.Add($"🚨 Overdue Order: {order.Id} for Customer {order.CustomerId}, Amount {order.TotalPrice}");
        }

        return alerts;
    }
}
