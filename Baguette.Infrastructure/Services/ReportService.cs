using Baguette.Application.DTOs.Reports;
using Baguette.Application.Interfaces;
using Baguette.Domain.Entities;
using MongoDB.Driver;

namespace Baguette.Infrastructure.Services;

public class ReportService : IReportService
{
    private readonly IMongoCollection<InventoryItem> _inventory;
    private readonly IMongoCollection<Customer> _customers;
    private readonly IMongoCollection<Order> _orders;

    public ReportService(IMongoDatabase database)
    {
        _inventory = database.GetCollection<InventoryItem>("Inventory");
        _customers = database.GetCollection<Customer>("Customers");
        _orders = database.GetCollection<Order>("Orders");
    }

    public async Task<List<InventoryItem>> GetInventoryReportAsync()
    {
        return await _inventory.Find(_ => true).ToListAsync();
    }

    public async Task<CustomerReportDto> GetCustomerReportAsync(string customerId)
    {
        var customer = await _customers.Find(c => c.Id == customerId).FirstOrDefaultAsync();
        if (customer is null) throw new Exception("Customer not found");

        var orders = await _orders.Find(o => o.CustomerId == customerId).ToListAsync();

        var totalSpent = orders.Sum(o => o.TotalPrice);

        return new CustomerReportDto(
            customer.Id,
            customer.Name,
            orders.Count,
            totalSpent,
            customer.Credit.Used,
            customer.Credit.Limit
        );
    }

    public async Task<SalesReportDto> GetSalesReportAsync(string period)
    {
        DateTime fromDate = period.ToLower() switch
        {
            "daily" => DateTime.UtcNow.AddDays(-1),
            "weekly" => DateTime.UtcNow.AddDays(-7),
            "monthly" => DateTime.UtcNow.AddMonths(-1),
            _ => DateTime.UtcNow.AddDays(-1)
        };

        var orders = await _orders.Find(o => o.CreatedAt >= fromDate).ToListAsync();

        return new SalesReportDto(
            period,
            orders.Count,
            orders.Sum(o => o.TotalPrice)
        );
    }
}
