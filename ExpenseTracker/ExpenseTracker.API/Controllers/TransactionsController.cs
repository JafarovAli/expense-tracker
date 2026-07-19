using ExpenseTracker.Application.Common;
using ExpenseTracker.Application.DTOs.Transaction;
using ExpenseTracker.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.API.Controllers;

[Route("api/transactions")]
[Authorize]
public class TransactionsController(ITransactionService transactionService) : BaseController
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] TransactionQueryParameters query)
    {
        var result = await transactionService.GetAllAsync(query);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var transaction = await transactionService.GetByIdAsync(id);
        return Ok(transaction);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateTransactionDto dto)
    {
        var transaction = await transactionService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = transaction.Id }, transaction);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, UpdateTransactionDto dto)
    {
        await transactionService.UpdateAsync(id, dto);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await transactionService.DeleteAsync(id);
        return NoContent();
    }
}