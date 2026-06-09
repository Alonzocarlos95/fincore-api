using System.Security.Claims;
using FinCore.Application.DTOs.Transactions;
using FinCore.Application.Interfaces;
using FinCore.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinCore.WebAPI.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class TransactionsController : ControllerBase
{
    private readonly ITransactionService _transactionService;

    public TransactionsController(ITransactionService transactionService)
    {
        _transactionService = transactionService;
    }

    [HttpGet]
    public async Task<IActionResult> GetPaged(
        [FromQuery] TransactionStatus? status,
        [FromQuery] TransactionType? type,
        [FromQuery] DateTime? fromDate,
        [FromQuery] DateTime? toDate,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        var result = await _transactionService.GetPagedAsync(
            status, type, fromDate, toDate, page, pageSize, cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken = default)
    {
        var transaction = await _transactionService.GetByIdAsync(id, cancellationToken);
        return Ok(transaction);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateTransactionDto request,
        CancellationToken cancellationToken = default)
    {
        var transaction = await _transactionService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = transaction.Id }, transaction);
    }

    [HttpPatch("{id:guid}/approve")]
    public async Task<IActionResult> Approve(Guid id, CancellationToken cancellationToken = default)
    {
        var transaction = await _transactionService.ApproveAsync(id, GetCurrentUser(), cancellationToken);
        return Ok(transaction);
    }

    [HttpPatch("{id:guid}/reject")]
    public async Task<IActionResult> Reject(Guid id, CancellationToken cancellationToken = default)
    {
        var transaction = await _transactionService.RejectAsync(id, GetCurrentUser(), cancellationToken);
        return Ok(transaction);
    }

    private string GetCurrentUser() =>
        User.FindFirstValue(ClaimTypes.Name) ?? "operador";
}
