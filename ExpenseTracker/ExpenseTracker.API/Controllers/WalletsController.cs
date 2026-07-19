using ExpenseTracker.Application.DTOs.Wallet;
using ExpenseTracker.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.API.Controllers;

[Route("api/wallets")]
[Authorize]
public class WalletsController(IWalletService walletService) : BaseController
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var wallets = await walletService.GetAllAsync();
        return Ok(wallets);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var wallet = await walletService.GetByIdAsync(id);
        return Ok(wallet);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateWalletDto dto)
    {
        var wallet = await walletService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = wallet.Id }, wallet);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, UpdateWalletDto dto)
    {
        await walletService.UpdateAsync(id, dto);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await walletService.DeleteAsync(id);
        return NoContent();
    }
}