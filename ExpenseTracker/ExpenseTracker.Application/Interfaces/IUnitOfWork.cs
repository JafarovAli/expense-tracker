using ExpenseTracker.Application.Interfaces.Repositories;

namespace ExpenseTracker.Application.Interfaces;

public interface IUnitOfWork
{
    IUserRepository Users { get; }
    ICategoryRepository Categories { get; }
    IWalletRepository Wallets { get; }
    ITransactionRepository Transactions { get; }
    IRefreshTokenRepository RefreshTokens { get; }

    Task<int> SaveChangesAsync();
}