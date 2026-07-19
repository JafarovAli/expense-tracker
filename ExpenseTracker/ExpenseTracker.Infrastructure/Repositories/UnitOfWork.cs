using ExpenseTracker.Application.Interfaces;
using ExpenseTracker.Application.Interfaces.Repositories;
using ExpenseTracker.Infrastructure.Persistence;

namespace ExpenseTracker.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext context;

    public IUserRepository Users { get; }
    public ICategoryRepository Categories { get; }
    public IWalletRepository Wallets { get; }
    public ITransactionRepository Transactions { get; }
    public IRefreshTokenRepository RefreshTokens { get; }

    public UnitOfWork(AppDbContext context)
    {
        this.context = context;
        Users = new UserRepository(context);
        Categories = new CategoryRepository(context);
        Wallets = new WalletRepository(context);
        Transactions = new TransactionRepository(context);
        RefreshTokens = new RefreshTokenRepository(context);
    }

    public async Task<int> SaveChangesAsync() => await context.SaveChangesAsync();
}