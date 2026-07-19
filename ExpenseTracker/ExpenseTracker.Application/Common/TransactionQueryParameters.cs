namespace ExpenseTracker.Application.Common;

public class TransactionQueryParameters
{
    public Guid? CategoryId { get; set; }
    public Guid? WalletId { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string? SortBy { get; set; } = "date";
    public bool Descending { get; set; } = true;
    public DateTime? From { get; set; }
    public DateTime? To { get; set; }
}