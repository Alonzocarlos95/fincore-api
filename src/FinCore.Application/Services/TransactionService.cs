using FinCore.Application.DTOs.Common;
using FinCore.Application.DTOs.Transactions;
using FinCore.Application.Exceptions;
using FinCore.Application.Interfaces;
using FinCore.Application.Mappings;
using FinCore.Domain.Entities;
using FinCore.Domain.Enums;
using FinCore.Domain.Repositories;

namespace FinCore.Application.Services;

public class TransactionService : ITransactionService
{
    private readonly ITransactionRepository _transactionRepository;
    private readonly IAccountRepository _accountRepository;
    private readonly IAuditLogRepository _auditLogRepository;
    private readonly IUnitOfWork _unitOfWork;

    public TransactionService(
        ITransactionRepository transactionRepository,
        IAccountRepository accountRepository,
        IAuditLogRepository auditLogRepository,
        IUnitOfWork unitOfWork)
    {
        _transactionRepository = transactionRepository;
        _accountRepository = accountRepository;
        _auditLogRepository = auditLogRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<PagedResultDto<TransactionDto>> GetPagedAsync(
        TransactionStatus? status,
        TransactionType? type,
        DateTime? fromDate,
        DateTime? toDate,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        ValidatePagination(page, pageSize);
        ValidateDateRange(fromDate, toDate);

        var result = await _transactionRepository.GetPagedAsync(
            status, type, fromDate, toDate, page, pageSize, cancellationToken);

        return new PagedResultDto<TransactionDto>(
            result.Items.Select(TransactionMapper.ToDto).ToList(),
            result.Page,
            result.PageSize,
            result.TotalCount,
            result.TotalPages);
    }

    public async Task<TransactionDetailDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var transaction = await _transactionRepository.GetByIdWithDetailsAsync(id, cancellationToken)
            ?? throw new NotFoundException("La transacción solicitada no existe.");

        var auditLogs = await _auditLogRepository.GetByTransactionIdAsync(id, cancellationToken);
        return TransactionMapper.ToDetailDto(transaction, auditLogs);
    }

    public async Task<TransactionDto> CreateAsync(CreateTransactionDto dto, CancellationToken cancellationToken = default)
    {
        ValidateCreate(dto);

        if (dto.SourceAccountId == dto.DestinationAccountId)
        {
            throw new ValidationException("La cuenta origen y destino deben ser diferentes.");
        }

        var source = await _accountRepository.GetByIdAsync(dto.SourceAccountId, cancellationToken)
            ?? throw new NotFoundException("La cuenta origen no existe.");

        var destination = await _accountRepository.GetByIdAsync(dto.DestinationAccountId, cancellationToken)
            ?? throw new NotFoundException("La cuenta destino no existe.");

        if (source.Status != AccountStatus.Active)
        {
            throw new BusinessRuleException("La cuenta origen debe estar activa.");
        }

        if (destination.Status != AccountStatus.Active)
        {
            throw new BusinessRuleException("La cuenta destino debe estar activa.");
        }

        if (source.Currency != destination.Currency)
        {
            throw new BusinessRuleException("Las cuentas deben tener la misma moneda.");
        }

        if (source.Balance < dto.Amount)
        {
            throw new BusinessRuleException("La cuenta origen no tiene saldo suficiente.");
        }

        var transaction = new Transaction
        {
            Id = Guid.NewGuid(),
            SourceAccountId = dto.SourceAccountId,
            DestinationAccountId = dto.DestinationAccountId,
            Type = dto.Type,
            Amount = dto.Amount,
            Status = TransactionStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };

        await _transactionRepository.AddAsync(transaction, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var created = await _transactionRepository.GetByIdWithDetailsAsync(transaction.Id, cancellationToken)
            ?? throw new NotFoundException("No se pudo recuperar la transacción creada.");

        return TransactionMapper.ToDto(created);
    }

    public async Task<TransactionDto> ApproveAsync(Guid id, string performedBy, CancellationToken cancellationToken = default)
    {
        return await ChangeStatusAsync(id, TransactionStatus.Completed, performedBy, cancellationToken);
    }

    public async Task<TransactionDto> RejectAsync(Guid id, string performedBy, CancellationToken cancellationToken = default)
    {
        return await ChangeStatusAsync(id, TransactionStatus.Rejected, performedBy, cancellationToken);
    }

    private async Task<TransactionDto> ChangeStatusAsync(
        Guid id,
        TransactionStatus newStatus,
        string performedBy,
        CancellationToken cancellationToken)
    {
        var transaction = await _transactionRepository.GetByIdWithDetailsAsync(id, cancellationToken)
            ?? throw new NotFoundException("La transacción solicitada no existe.");

        if (transaction.Status != TransactionStatus.Pending)
        {
            throw new BusinessRuleException("Solo las transacciones pendientes pueden cambiar de estado.");
        }

        var previousStatus = transaction.Status;

        if (newStatus == TransactionStatus.Completed)
        {
            var source = await _accountRepository.GetByIdAsync(transaction.SourceAccountId, cancellationToken)
                ?? throw new NotFoundException("La cuenta origen no existe.");

            var destination = await _accountRepository.GetByIdAsync(transaction.DestinationAccountId, cancellationToken)
                ?? throw new NotFoundException("La cuenta destino no existe.");

            if (source.Balance < transaction.Amount)
            {
                throw new BusinessRuleException("La cuenta origen no tiene saldo suficiente para completar la transacción.");
            }

            source.Balance -= transaction.Amount;
            destination.Balance += transaction.Amount;
            source.UpdatedAt = DateTime.UtcNow;
            destination.UpdatedAt = DateTime.UtcNow;

            _accountRepository.Update(source);
            _accountRepository.Update(destination);
        }

        transaction.Status = newStatus;
        _transactionRepository.Update(transaction);

        await _auditLogRepository.AddAsync(new AuditLog
        {
            Id = Guid.NewGuid(),
            TransactionId = transaction.Id,
            PerformedBy = performedBy,
            PreviousStatus = previousStatus,
            NewStatus = newStatus,
            Timestamp = DateTime.UtcNow
        }, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return TransactionMapper.ToDto(transaction);
    }

    private static void ValidateCreate(CreateTransactionDto dto)
    {
        var errors = new Dictionary<string, string[]>();

        if (dto.SourceAccountId == Guid.Empty)
            errors["sourceAccountId"] = new[] { "La cuenta origen es obligatoria." };

        if (dto.DestinationAccountId == Guid.Empty)
            errors["destinationAccountId"] = new[] { "La cuenta destino es obligatoria." };

        if (!Enum.IsDefined(typeof(TransactionType), dto.Type))
            errors["type"] = new[] { "El tipo de transacción no es válido." };

        if (dto.Amount <= 0)
            errors["amount"] = new[] { "El monto debe ser mayor a cero." };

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

    private static void ValidateDateRange(DateTime? fromDate, DateTime? toDate)
    {
        if (fromDate.HasValue && toDate.HasValue && fromDate > toDate)
        {
            throw new ValidationException("La fecha inicial no puede ser posterior a la fecha final.");
        }
    }
}
