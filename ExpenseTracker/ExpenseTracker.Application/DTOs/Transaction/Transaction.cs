using ExpenseTracker.Domain.Enums;

namespace ExpenseTracker.Application.DTOs.Transaction;

public record TransactionDto(Guid Id,
                             decimal Amount,
                             TransactionType Type,
                             string? Description,
                             DateTime Date,
                             Guid CategoryId,
                             Guid WalletId);

public record CreateTransactionDto(decimal Amount,
                                   TransactionType Type,
                                   string? Description,
                                   DateTime? Date,
                                   Guid CategoryId,
                                   Guid WalletId);

public record UpdateTransactionDto(decimal Amount,
                                   string? Description,
                                   DateTime Date,
                                   Guid CategoryId);