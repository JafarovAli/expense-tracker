using ExpenseTracker.Application.DTOs.Wallet;

namespace ExpenseTracker.Application.Interfaces.Services;

public interface IWalletService
{
    Task<List<WalletDto>> GetAllAsync();
    Task<WalletDto> GetByIdAsync(Guid id);
    Task<WalletDto> CreateAsync(CreateWalletDto dto);
    Task UpdateAsync(Guid id, UpdateWalletDto dto);
    Task DeleteAsync(Guid id);
}