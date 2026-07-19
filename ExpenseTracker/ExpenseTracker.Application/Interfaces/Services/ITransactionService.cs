using ExpenseTracker.Application.Common;
using ExpenseTracker.Application.DTOs.Transaction;

namespace ExpenseTracker.Application.Interfaces.Services;

public interface ITransactionService
{
    Task<PagedResult<TransactionDto>> GetAllAsync(TransactionQueryParameters query);
    Task<TransactionDto> GetByIdAsync(Guid id);
    Task<TransactionDto> CreateAsync(CreateTransactionDto dto);
    Task UpdateAsync(Guid id, UpdateTransactionDto dto);
    Task DeleteAsync(Guid id);
}