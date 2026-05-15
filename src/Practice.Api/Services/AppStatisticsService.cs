using Microsoft.EntityFrameworkCore;
using Practice.Api.Data;
using Practice.Api.Dtos;

namespace Practice.Api.Services;

public interface IAppStatisticsService
{
    Task<StatisticsSummaryDto> GetSummaryAsync(CancellationToken cancellationToken = default);
}

/// <summary>
/// Uses <see cref="IDbContextFactory{TContext}"/> for short-lived reads instead of the request-scoped <see cref="PracticeDbContext"/>.
/// </summary>
public sealed class AppStatisticsService(IDbContextFactory<PracticeDbContext> dbFactory) : IAppStatisticsService
{
    public async Task<StatisticsSummaryDto> GetSummaryAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        var policyholderCount = await db.Policyholders.AsNoTracking().CountAsync(cancellationToken);
        var paymentCount = await db.Payments.AsNoTracking().CountAsync(cancellationToken);
        return new StatisticsSummaryDto(policyholderCount, paymentCount);
    }
}
