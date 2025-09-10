using Baguette.Application.DTOs.Reports;
using Baguette.Application.Interfaces;
using Baguette.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Baguette.Backend.Controllers;

[Authorize(Roles = "Admin")]
[ApiController]
[Route("api/[controller]")]
public class ReportsController : ControllerBase
{
    private readonly IReportService _reportService;

    public ReportsController(IReportService reportService)
    {
        _reportService = reportService;
    }

    [HttpGet("inventory")]
    public async Task<ActionResult<List<InventoryItem>>> GetInventoryReport()
    {
        var result = await _reportService.GetInventoryReportAsync();
        return Ok(result);
    }

    [HttpGet("customer/{customerId}")]
    public async Task<ActionResult<CustomerReportDto>> GetCustomerReport(string customerId)
    {
        var result = await _reportService.GetCustomerReportAsync(customerId);
        return Ok(result);
    }

    [HttpGet("sales/{period}")]
    public async Task<ActionResult<SalesReportDto>> GetSalesReport(string period)
    {
        var result = await _reportService.GetSalesReportAsync(period);
        return Ok(result);
    }
}
