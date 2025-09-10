using Baguette.Application.DTOs.Reports;

namespace Baguette.Application.Interfaces;

public interface IDashboardService
{
    Task<DashboardReportDto> GetDashboardAsync();
}
