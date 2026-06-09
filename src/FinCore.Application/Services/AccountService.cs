using FinCore.Application.DTOs.Accounts;
using FinCore.Application.DTOs.Common;
using FinCore.Application.Exceptions;
using FinCore.Application.Interfaces;
using FinCore.Application.Mappings;
using FinCore.Domain.Entities;
using FinCore.Domain.Enums;
using FinCore.Domain.Repositories;

namespace FinCore.Application.Services;

public class AccountService : IAccountService
{
    private readonly IAccountRepository _accountRepository;
    private readonly IUnitOfWork _unitOfWork;

    public AccountService(IAccountRepository accountRepository, IUnitOfWork unitOfWork)
    {
        _accountRepository = accountRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<PagedResultDto<AccountDto>> GetPagedAsync(
        string? search, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        ValidatePagination(page, pageSize);
        var result = await _accountRepository.GetPagedAsync(search, page, pageSize, cancellationToken);
        return ToPagedDto(result, AccountMapper.ToDto);
    }

    public async Task<AccountDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var account = await _accountRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("La cuenta solicitada no existe.");

        return AccountMapper.ToDto(account);
    }

    public async Task<IReadOnlyList<AccountDto>> GetActiveAccountsAsync(CancellationToken cancellationToken = default)
    {
        var accounts = await _accountRepository.GetActiveAccountsAsync(cancellationToken);
        return accounts.Select(AccountMapper.ToDto).ToList();
    }

    public async Task<AccountDto> CreateAsync(CreateAccountDto dto, CancellationToken cancellationToken = default)
    {
        ValidateCreate(dto);

        if (await _accountRepository.AccountNumberExistsAsync(dto.AccountNumber, cancellationToken: cancellationToken))
        {
            throw new ValidationException("El número de cuenta ya está registrado.");
        }

        var now = DateTime.UtcNow;
        var account = new Account
        {
            Id = Guid.NewGuid(),
            AccountNumber = dto.AccountNumber.Trim(),
            HolderName = dto.HolderName.Trim(),
            Currency = dto.Currency.Trim().ToUpperInvariant(),
            Balance = dto.InitialBalance,
            Status = AccountStatus.Active,
            CreatedAt = now,
            UpdatedAt = now
        };

        await _accountRepository.AddAsync(account, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return AccountMapper.ToDto(account);
    }

    public async Task<AccountDto> UpdateAsync(Guid id, UpdateAccountDto dto, CancellationToken cancellationToken = default)
    {
        ValidateUpdate(dto);

        var account = await _accountRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("La cuenta solicitada no existe.");

        account.HolderName = dto.HolderName.Trim();
        account.Currency = dto.Currency.Trim().ToUpperInvariant();
        account.UpdatedAt = DateTime.UtcNow;

        _accountRepository.Update(account);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return AccountMapper.ToDto(account);
    }

    public async Task<AccountDto> DeactivateAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var account = await _accountRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("La cuenta solicitada no existe.");

        if (account.Status == AccountStatus.Inactive)
        {
            throw new BusinessRuleException("La cuenta ya está inactiva.");
        }

        account.Status = AccountStatus.Inactive;
        account.UpdatedAt = DateTime.UtcNow;

        _accountRepository.Update(account);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return AccountMapper.ToDto(account);
    }

    private static void ValidateCreate(CreateAccountDto dto)
    {
        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(dto.AccountNumber))
            errors["accountNumber"] = new[] { "El número de cuenta es obligatorio." };

        if (string.IsNullOrWhiteSpace(dto.HolderName))
            errors["holderName"] = new[] { "El titular es obligatorio." };

        if (string.IsNullOrWhiteSpace(dto.Currency) || dto.Currency.Trim().Length != 3)
            errors["currency"] = new[] { "La moneda debe tener 3 caracteres (ej. USD)." };

        if (dto.InitialBalance < 0)
            errors["initialBalance"] = new[] { "El saldo inicial no puede ser negativo." };

        if (errors.Count > 0)
            throw new ValidationException(errors);
    }

    private static void ValidateUpdate(UpdateAccountDto dto)
    {
        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(dto.HolderName))
            errors["holderName"] = new[] { "El titular es obligatorio." };

        if (string.IsNullOrWhiteSpace(dto.Currency) || dto.Currency.Trim().Length != 3)
            errors["currency"] = new[] { "La moneda debe tener 3 caracteres (ej. USD)." };

        if (errors.Count > 0)
            throw new ValidationException(errors);
    }

    private static void ValidatePagination(int page, int pageSize)
    {
        if (page < 1 || pageSize < 1 || pageSize > 100)
        {
            throw new ValidationException("Los parámetros de paginación no son válidos.");
        }
    }

    private static PagedResultDto<TDto> ToPagedDto<TEntity, TDto>(
        Domain.Common.PagedResult<TEntity> result,
        Func<TEntity, TDto> mapper) =>
        new(
            result.Items.Select(mapper).ToList(),
            result.Page,
            result.PageSize,
            result.TotalCount,
            result.TotalPages);
}
