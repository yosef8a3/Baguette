namespace Baguette.Application.DTOs.Reports;

public record CustomerReportDto(
    string CustomerId,
    string Name,
    int OrdersCount,
    decimal TotalSpent,
    decimal CreditUsed,
    decimal CreditLimit
);
