using AutoMapper;
using ExpenseTracker.Application.Common;
using ExpenseTracker.Application.DTOs.Transaction;
using ExpenseTracker.Application.Exceptions;
using ExpenseTracker.Application.Interfaces;
using ExpenseTracker.Application.Interfaces.Services;
using ExpenseTracker.Domain.Entities;
using ExpenseTracker.Domain.Enums;

namespace ExpenseTracker.Application.Services;

public class TransactionService(IUnitOfWork unitOfWork, IMapper mapper, ICurrentUserService currentUser) : ITransactionService
{
    public async Task<PagedResult<TransactionDto>> GetAllAsync(TransactionQueryParameters query)
    {
        var transactions = unitOfWork.Transactions.Query()
            .Where(t => t.UserId == currentUser.UserId);

        if (query.CategoryId.HasValue)
            transactions = transactions.Where(t => t.CategoryId == query.CategoryId);

        if (query.WalletId.HasValue)
            transactions = transactions.Where(t => t.WalletId == query.WalletId);

        if (query.From.HasValue)
            transactions = transactions.Where(t => t.Date >= query.From);

        if (query.To.HasValue)
            transactions = transactions.Where(t => t.Date <= query.To);

        transactions = query.SortBy?.ToLower() switch
        {
            "amount" => query.Descending
                ? transactions.OrderByDescending(t => t.Amount)
                : transactions.OrderBy(t => t.Amount),
            _ => query.Descending
                ? transactions.OrderByDescending(t => t.Date)
                : transactions.OrderBy(t => t.Date)
        };

        var totalCount = transactions.Count();

        var items = transactions
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToList();

        return new PagedResult<TransactionDto>
        {
            Items = mapper.Map<List<TransactionDto>>(items),
            TotalCount = totalCount,
            PageNumber = query.PageNumber,
            PageSize = query.PageSize
        };
    }

    public async Task<TransactionDto> GetByIdAsync(Guid id)
    {
        var transaction = await GetOwnedTransactionAsync(id);
        return mapper.Map<TransactionDto>(transaction);
    }

    public async Task<TransactionDto> CreateAsync(CreateTransactionDto dto)
    {
        var category = await unitOfWork.Categories.GetByIdAsync(dto.CategoryId);
        if (category is null || category.UserId != currentUser.UserId)
            throw new NotFoundException("Kateqoriya tapılmadı.");

        var wallet = await unitOfWork.Wallets.GetByIdAsync(dto.WalletId);
        if (wallet is null || wallet.UserId != currentUser.UserId)
            throw new NotFoundException("Cüzdan tapılmadı.");

        var transaction = mapper.Map<Transaction>(dto);
        transaction.UserId = currentUser.UserId;
        transaction.Date = dto.Date ?? DateTime.UtcNow;

        ApplyBalanceChange(wallet, transaction.Type, transaction.Amount, isReverse: false);

        await unitOfWork.Transactions.AddAsync(transaction);
        unitOfWork.Wallets.Update(wallet);
        await unitOfWork.SaveChangesAsync();

        return mapper.Map<TransactionDto>(transaction);
    }

    public async Task UpdateAsync(Guid id, UpdateTransactionDto dto)
    {
        var transaction = await GetOwnedTransactionAsync(id);
        var wallet = await unitOfWork.Wallets.GetByIdAsync(transaction.WalletId)
            ?? throw new NotFoundException("Cüzdan tapılmadı.");

        // köhnə məbləği geri qaytar
        ApplyBalanceChange(wallet, transaction.Type, transaction.Amount, isReverse: true);

        transaction.Amount = dto.Amount;
        transaction.Description = dto.Description;
        transaction.Date = dto.Date;
        transaction.CategoryId = dto.CategoryId;

        // yeni məbləği tətbiq et
        ApplyBalanceChange(wallet, transaction.Type, transaction.Amount, isReverse: false);

        unitOfWork.Transactions.Update(transaction);
        unitOfWork.Wallets.Update(wallet);
        await unitOfWork.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var transaction = await GetOwnedTransactionAsync(id);
        var wallet = await unitOfWork.Wallets.GetByIdAsync(transaction.WalletId);

        if (wallet is not null)
        {
            ApplyBalanceChange(wallet, transaction.Type, transaction.Amount, isReverse: true);
            unitOfWork.Wallets.Update(wallet);
        }

        unitOfWork.Transactions.Delete(transaction);
        await unitOfWork.SaveChangesAsync();
    }

    /// <summary>
    /// Wallet balansına təsir edir. isReverse=true olduqda əməliyyatın effektini geri götürür
    /// (Update/Delete zamanı istifadə olunur).
    /// </summary>
    private void ApplyBalanceChange(Wallet wallet, TransactionType type, decimal amount, bool isReverse)
    {
        var sign = type == TransactionType.Income ? 1 : -1;
        if (isReverse) sign *= -1;

        wallet.Balance += sign * amount;
    }

    private async Task<Transaction> GetOwnedTransactionAsync(Guid id)
    {
        var transaction = await unitOfWork.Transactions.GetByIdAsync(id);

        if (transaction is null)
            throw new NotFoundException("Əməliyyat tapılmadı.");

        if (transaction.UserId != currentUser.UserId)
            throw new UnauthorizedAccessException("Bu əməliyyata çıxışınız yoxdur.");

        return transaction;
    }
}