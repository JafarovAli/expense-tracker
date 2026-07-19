using ExpenseTracker.Application.DTOs.Wallet;
using FluentValidation;

namespace ExpenseTracker.Application.Validators;

public class CreateWalletDtoValidator : AbstractValidator<CreateWalletDto>
{
    public CreateWalletDtoValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(50);
    }
}