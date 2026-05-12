using Microsoft.EntityFrameworkCore;
using Practice.Api.Data;
using Practice.Api.Dtos;
using Practice.Api.Entities;

namespace Practice.Api.Services;

public interface IPolicyholderService
{
    Task<IReadOnlyList<PolicyholderDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<PolicyholderDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<PolicyholderDto> CreateAsync(CreatePolicyholderRequest request, CancellationToken cancellationToken = default);
}

public class PolicyholderService(PracticeDbContext db) : IPolicyholderService
{
    public async Task<IReadOnlyList<PolicyholderDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await db.Policyholders
            .AsNoTracking()
            .OrderBy(p => p.Name)
            .Select(p => new PolicyholderDto(p.Id, p.Name, p.Email, p.PolicyNumber, p.CreatedAtUtc))
            .ToListAsync(cancellationToken);
    }

    public async Task<PolicyholderDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var p = await db.Policyholders.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        return p is null ? null : new PolicyholderDto(p.Id, p.Name, p.Email, p.PolicyNumber, p.CreatedAtUtc);
    }

    public async Task<PolicyholderDto> CreateAsync(CreatePolicyholderRequest request, CancellationToken cancellationToken = default)
    {
        var entity = new Policyholder
        {
            Id = Guid.NewGuid(),
            Name = request.Name.Trim(),
            Email = request.Email.Trim(),
            PolicyNumber = request.PolicyNumber.Trim(),
            CreatedAtUtc = DateTime.UtcNow,
        };

        db.Policyholders.Add(entity);
        await db.SaveChangesAsync(cancellationToken);

        return new PolicyholderDto(entity.Id, entity.Name, entity.Email, entity.PolicyNumber, entity.CreatedAtUtc);
    }
}
