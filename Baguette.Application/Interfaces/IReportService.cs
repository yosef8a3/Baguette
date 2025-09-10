using Baguette.Application.DTOs.Reports;
using Baguette.Domain.Entities;

namespace Baguette.Application.Interfaces;

public interface IReportService
{
    Task<List<InventoryItem>> GetInventoryReportAsync();
    Task<CustomerReportDto> GetCustomerReportAsync(string customerId);
    Task<SalesReportDto> GetSalesReportAsync(string period); // daily, weekly, monthly
}
