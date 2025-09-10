namespace Baguette.Application.DTOs.Reports;

public record SalesReportDto(
    string Period,
    int OrdersCount,
    decimal TotalRevenue
);
