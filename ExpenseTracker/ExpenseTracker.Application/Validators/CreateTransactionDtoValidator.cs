using ExpenseTracker.Application.DTOs.Transaction;
using FluentValidation;

namespace ExpenseTracker.Application.Validators;

public class CreateTransactionDtoValidator : AbstractValidator<CreateTransactionDto>
{
    public CreateTransactionDtoValidator()
    {
        RuleFor(x => x.Amount).GreaterThan(0);
        RuleFor(x => x.CategoryId).NotEmpty();
        RuleFor(x => x.WalletId).NotEmpty();
        RuleFor(x => x.Date).LessThanOrEqualTo(DateTime.UtcNow.AddMinutes(5))
            .When(x => x.Date.HasValue);
    }
}