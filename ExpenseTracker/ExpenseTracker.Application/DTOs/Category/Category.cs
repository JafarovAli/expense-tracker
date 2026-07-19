using ExpenseTracker.Domain.Enums;

namespace ExpenseTracker.Application.DTOs.Category;

public record CategoryDto(Guid Id, string Name, TransactionType Type);
public record CreateCategoryDto(string Name, TransactionType Type);
public record UpdateCategoryDto(string Name, TransactionType Type);