namespace ExpenseTracker.Application.DTOs.Report;

public record ReportSummaryDto(decimal TotalIncome,
                               decimal TotalExpense,
                               decimal NetBalance,
                               List<CategoryBreakdownDto> ByCategory);

public record CategoryBreakdownDto(Guid CategoryId,
                                   string CategoryName,
                                   decimal TotalAmount);