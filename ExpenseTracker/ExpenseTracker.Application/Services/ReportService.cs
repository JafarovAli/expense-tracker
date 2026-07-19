using ExpenseTracker.Application.DTOs.Report;
using ExpenseTracker.Application.Exceptions;
using ExpenseTracker.Application.Interfaces;
using ExpenseTracker.Application.Interfaces.Services;
using ExpenseTracker.Domain.Enums;

namespace ExpenseTracker.Application.Services;

public class ReportService(IUnitOfWork unitOfWork, ICurrentUserService currentUser) : IReportService
{
    public async Task<ReportSummaryDto> GetMonthlySummaryAsync(int month, int year)
    {
        if (month is < 1 or > 12)
            throw new BadRequestException("Ay 1-12 aralığında olmalıdır.");

        if (year < 2000)
            throw new BadRequestException("İl düzgün formatda deyil.");

        var baseQuery = unitOfWork.Transactions.Query()
            .Where(t => t.UserId == currentUser.UserId
                     && t.Date.Month == month
                     && t.Date.Year == year);

        var totalIncome = baseQuery
            .Where(t => t.Type == TransactionType.Income)
            .Sum(t => (decimal?)t.Amount) ?? 0;

        var totalExpense = baseQuery
            .Where(t => t.Type == TransactionType.Expense)
            .Sum(t => (decimal?)t.Amount) ?? 0;

        // 1-ci mərhələ: SQL-də icra olunan hissə — sadə anonim tip qaytarır
        var byCategoryRaw = baseQuery
            .GroupBy(t => new { t.CategoryId, t.Category.Name })
            .Select(g => new
            {
                g.Key.CategoryId,
                g.Key.Name,
                Total = g.Sum(t => t.Amount)
            })
            .OrderByDescending(x => x.Total)
            .ToList();   // 👈 burada SQL sorğusu icra olunur

        // 2-ci mərhələ: DTO-ya çevirmə artıq yaddaşda (C# tərəfində) baş verir
        var byCategory = byCategoryRaw
            .Select(x => new CategoryBreakdownDto(x.CategoryId, x.Name, x.Total))
            .ToList();

        return new ReportSummaryDto(totalIncome, totalExpense, totalIncome - totalExpense, byCategory);
    }
}