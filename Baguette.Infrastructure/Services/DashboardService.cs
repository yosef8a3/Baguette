using Baguette.Application.DTOs.Reports;
using Baguette.Application.Interfaces;
using Baguette.Domain.Entities;
using Microsoft.Extensions.Caching.Memory;
using MongoDB.Driver;

namespace Baguette.Infrastructure.Services;

public class DashboardService : IDashboardService
{
    private readonly IMongoCollection<Order> _orders;
    private readonly IMongoCollection<InventoryItem> _inventory;
    private readonly IMemoryCache _cache;

    public DashboardService(IMongoDatabase database, IMemoryCache cache)
    {
        _orders = database.GetCollection<Order>("Orders");
        _inventory = database.GetCollection<InventoryItem>("Inventory");
        _cache = cache;
    }

    public async Task<DashboardReportDto> GetDashboardAsync()
    {
        // سعی کن از Cache بخونی
        if (_cache.TryGetValue("DashboardReport", out DashboardReportDto cachedReport))
            return cachedReport!;

        var today = DateTime.UtcNow.Date;

        // سفارش‌های امروز
        var todayOrders = await _orders.Find(o => o.CreatedAt.Date == today).ToListAsync();
        var ordersToday = todayOrders.Count;
        var revenueToday = todayOrders.Sum(o => o.TotalPrice);

        // سفارش‌های پرداخت‌نشده
        var unpaidOrders = await _orders.Find(o => o.PaymentStatus == Domain.Enums.PaymentStatus.Pending).CountDocumentsAsync();

        // سفارش‌های معوق (فرض: بیشتر از 30 روز)
        var overdueOrders = await _orders.Find(o =>
            o.PaymentStatus == Domain.Enums.PaymentStatus.Pending &&
            o.CreatedAt < DateTime.UtcNow.AddDays(-30)).CountDocumentsAsync();

        // موجودی‌های بحرانی
        var lowStockItems = await _inventory.Find(i => i.Quantity < i.MinThreshold).ToListAsync();
        var lowStockList = lowStockItems.Select(i => $"{i.MaterialName}: {i.Quantity}{i.Unit}").ToList();

        var report = new DashboardReportDto(
            ordersToday,
            revenueToday,
            (int)unpaidOrders,
            (int)overdueOrders,
            lowStockList
        );

        // ذخیره در Cache برای 1 دقیقه
        _cache.Set("DashboardReport", report, TimeSpan.FromMinutes(1));

        return report;
    }
}
