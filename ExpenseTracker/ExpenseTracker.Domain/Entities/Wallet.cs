using ExpenseTracker.Domain.Common;

namespace ExpenseTracker.Domain.Entities;

public class Wallet : BaseEntity
{
    public Guid UserId { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Balance { get; set; } = 0;

    public User User { get; set; } = null!; 
    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
}