using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Practice.Api.Data;
using Practice.Api.Dtos;
using Practice.Api.Entities;
using Practice.Api.Options;

namespace Practice.Api.Services;

public interface IPaymentService
{
    Task<IReadOnlyList<PaymentDto>> GetFilteredAsync(
        Guid? policyholderId,
        DateTime? fromUtc,
        DateTime? toUtc,
        CancellationToken cancellationToken = default);

    Task<PaymentDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<PaymentDto> CreateAsync(CreatePaymentRequest request, CancellationToken cancellationToken = default);
    Task<PaymentDto> UpdateStatusAsync(Guid id, UpdatePaymentStatusRequest request, CancellationToken cancellationToken = default);
}

public class PaymentService(PracticeDbContext db, IOptions<PaymentLimitsOptions> paymentLimits) : IPaymentService
{
    private decimal MaxPaymentAmount => paymentLimits.Value.MaxPaymentAmount;

    public async Task<IReadOnlyList<PaymentDto>> GetFilteredAsync(
        Guid? policyholderId,
        DateTime? fromUtc,
        DateTime? toUtc,
        CancellationToken cancellationToken = default)
    {
        var query = db.Payments.AsNoTracking().Include(p => p.Policyholder).AsQueryable();

        if (policyholderId is { } phId)
            query = query.Where(p => p.PolicyholderId == phId);

        if (fromUtc is { } from)
            query = query.Where(p => p.CreatedAtUtc >= from);

        if (toUtc is { } to)
            query = query.Where(p => p.CreatedAtUtc <= to);

        return await query
            .OrderByDescending(p => p.CreatedAtUtc)
            .Select(p => new PaymentDto(
                p.Id,
                p.PolicyholderId,
                p.Policyholder.Name,
                p.Amount,
                p.Status,
                p.Note,
                p.CreatedAtUtc))
            .ToListAsync(cancellationToken);
    }

    public async Task<PaymentDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var p = await db.Payments
            .AsNoTracking()
            .Include(x => x.Policyholder)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return p is null
            ? null
            : new PaymentDto(p.Id, p.PolicyholderId, p.Policyholder.Name, p.Amount, p.Status, p.Note, p.CreatedAtUtc);
    }

    public async Task<PaymentDto> CreateAsync(CreatePaymentRequest request, CancellationToken cancellationToken = default)
    {
        if (request.Amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(request), "Amount must be greater than zero.");

        if (request.Amount > MaxPaymentAmount)
            throw new ArgumentOutOfRangeException(nameof(request), $"Amount cannot exceed {MaxPaymentAmount:N0}.");

        var policyholderExists = await db.Policyholders.AnyAsync(p => p.Id == request.PolicyholderId, cancellationToken);
        if (!policyholderExists)
            throw new InvalidOperationException("Policyholder not found.");

        var entity = new Payment
        {
            Id = Guid.NewGuid(),
            PolicyholderId = request.PolicyholderId,
            Amount = request.Amount,
            Status = PaymentStatus.Pending,
            Note = string.IsNullOrWhiteSpace(request.Note) ? null : request.Note.Trim(),
            CreatedAtUtc = DateTime.UtcNow,
        };

        db.Payments.Add(entity);
        await db.SaveChangesAsync(cancellationToken);

        var name = await db.Policyholders
            .Where(p => p.Id == entity.PolicyholderId)
            .Select(p => p.Name)
            .FirstAsync(cancellationToken);

        return new PaymentDto(entity.Id, entity.PolicyholderId, name, entity.Amount, entity.Status, entity.Note, entity.CreatedAtUtc);
    }

    public async Task<PaymentDto> UpdateStatusAsync(Guid id, UpdatePaymentStatusRequest request, CancellationToken cancellationToken = default)
    {
        var entity = await db.Payments.Include(p => p.Policyholder).FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        if (entity is null)
            throw new InvalidOperationException("Payment not found.");

        if (entity.Status == PaymentStatus.Completed && request.Status != PaymentStatus.Completed)
            throw new InvalidOperationException("Cannot change status of a completed payment.");

        entity.Status = request.Status;
        await db.SaveChangesAsync(cancellationToken);

        return new PaymentDto(
            entity.Id,
            entity.PolicyholderId,
            entity.Policyholder.Name,
            entity.Amount,
            entity.Status,
            entity.Note,
            entity.CreatedAtUtc);
    }
}
