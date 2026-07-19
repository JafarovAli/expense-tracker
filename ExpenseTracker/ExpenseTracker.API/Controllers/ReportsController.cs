using ExpenseTracker.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.API.Controllers;

[Route("api/reports")]
[Authorize]
public class ReportsController(IReportService reportService) : BaseController
{
    [HttpGet("summary")]
    public async Task<IActionResult> GetSummary([FromQuery] int month, [FromQuery] int year)
    {
        var summary = await reportService.GetMonthlySummaryAsync(month, year);
        return Ok(summary);
    }
}