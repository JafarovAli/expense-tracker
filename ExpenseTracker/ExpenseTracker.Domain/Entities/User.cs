using ExpenseTracker.Domain.Common;
using System.Transactions;

namespace ExpenseTracker.Domain.Entities;

public class User: BaseEntity
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;

    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
    public ICollection<Wallet> Wallets { get; set; } = new List<Wallet>();
    public ICollection<Category> Categories { get; set; } = new List<Category>();
    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();

}
