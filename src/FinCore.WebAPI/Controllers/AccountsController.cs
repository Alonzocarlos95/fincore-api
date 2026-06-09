using FinCore.Application.DTOs.Accounts;
using FinCore.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinCore.WebAPI.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class AccountsController : ControllerBase
{
    private readonly IAccountService _accountService;

    public AccountsController(IAccountService accountService)
    {
        _accountService = accountService;
    }

    [HttpGet]
    public async Task<IActionResult> GetPaged(
        [FromQuery] string? search,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        var result = await _accountService.GetPagedAsync(search, page, pageSize, cancellationToken);
        return Ok(result);
    }

    [HttpGet("active")]
    public async Task<IActionResult> GetActive(CancellationToken cancellationToken = default)
    {
        var accounts = await _accountService.GetActiveAccountsAsync(cancellationToken);
        return Ok(accounts);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken = default)
    {
        var account = await _accountService.GetByIdAsync(id, cancellationToken);
        return Ok(account);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateAccountDto request,
        CancellationToken cancellationToken = default)
    {
        var account = await _accountService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = account.Id }, account);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateAccountDto request,
        CancellationToken cancellationToken = default)
    {
        var account = await _accountService.UpdateAsync(id, request, cancellationToken);
        return Ok(account);
    }

    [HttpPatch("{id:guid}/deactivate")]
    public async Task<IActionResult> Deactivate(Guid id, CancellationToken cancellationToken = default)
    {
        var account = await _accountService.DeactivateAsync(id, cancellationToken);
        return Ok(account);
    }
}
