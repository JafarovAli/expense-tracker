using ExpenseTracker.Application.DTOs.Report;

namespace ExpenseTracker.Application.Interfaces.Services;

public interface IReportService
{
    Task<ReportSummaryDto> GetMonthlySummaryAsync(int month, int year);
}