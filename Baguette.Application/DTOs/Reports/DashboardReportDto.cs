namespace Baguette.Application.DTOs.Reports;

public record DashboardReportDto(
    int OrdersToday,
    decimal RevenueToday,
    int UnpaidOrders,
    int OverdueOrders,
    List<string> LowStockItems
);
