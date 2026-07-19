namespace ExpenseTracker.Application.DTOs.Wallet;

public record WalletDto(Guid Id, string Name, decimal Balance);

public record CreateWalletDto(string Name);

public record UpdateWalletDto(string Name);