using AutoMapper;
using ExpenseTracker.Application.DTOs.Wallet;
using ExpenseTracker.Application.Exceptions;
using ExpenseTracker.Application.Interfaces;
using ExpenseTracker.Application.Interfaces.Services;
using ExpenseTracker.Domain.Entities;

namespace ExpenseTracker.Application.Services;

public class WalletService(IUnitOfWork unitOfWork,
                           IMapper mapper,
                           ICurrentUserService currentUser) : IWalletService
{
    public async Task<List<WalletDto>> GetAllAsync()
    {
        var wallets = unitOfWork.Wallets.Query()
            .Where(w => w.UserId == currentUser.UserId)
            .ToList();

        return mapper.Map<List<WalletDto>>(wallets);
    }

    public async Task<WalletDto> GetByIdAsync(Guid id)
    {
        var wallet = await GetOwnedWalletAsync(id);
        return mapper.Map<WalletDto>(wallet);
    }

    public async Task<WalletDto> CreateAsync(CreateWalletDto dto)
    {
        var wallet = mapper.Map<Wallet>(dto);
        wallet.UserId = currentUser.UserId;
        wallet.Balance = 0;

        await unitOfWork.Wallets.AddAsync(wallet);
        await unitOfWork.SaveChangesAsync();

        return mapper.Map<WalletDto>(wallet);
    }

    public async Task UpdateAsync(Guid id, UpdateWalletDto dto)
    {
        var wallet = await GetOwnedWalletAsync(id);
        wallet.Name = dto.Name;

        unitOfWork.Wallets.Update(wallet);
        await unitOfWork.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var wallet = await GetOwnedWalletAsync(id);
        unitOfWork.Wallets.Delete(wallet);
        await unitOfWork.SaveChangesAsync();
    }

    private async Task<Wallet> GetOwnedWalletAsync(Guid id)
    {
        var wallet = await unitOfWork.Wallets.GetByIdAsync(id);

        if (wallet is null)
            throw new NotFoundException("Cüzdan tapılmadı.");

        if (wallet.UserId != currentUser.UserId)
            throw new UnauthorizedAccessException("Bu cüzdana çıxışınız yoxdur.");

        return wallet;
    }
}