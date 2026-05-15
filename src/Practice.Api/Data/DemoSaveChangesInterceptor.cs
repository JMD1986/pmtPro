using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Practice.Api.Data;

/// <summary>
/// EF Core interceptor resolved from DI to demonstrate composing cross-cutting behavior via the host.
/// </summary>
public sealed class DemoSaveChangesInterceptor(ILogger<DemoSaveChangesInterceptor> logger) : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        LogStart(eventData);
        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        LogStart(eventData);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    public override int SavedChanges(SaveChangesCompletedEventData eventData, int result)
    {
        logger.LogInformation(
            "SaveChanges completed on {ContextType}: {RowCount} row(s) affected.",
            eventData.Context?.GetType().Name ?? "(null)",
            result);
        return base.SavedChanges(eventData, result);
    }

    public override ValueTask<int> SavedChangesAsync(
        SaveChangesCompletedEventData eventData,
        int result,
        CancellationToken cancellationToken = default)
    {
        logger.LogInformation(
            "SaveChangesAsync completed on {ContextType}: {RowCount} row(s) affected.",
            eventData.Context?.GetType().Name ?? "(null)",
            result);
        return base.SavedChangesAsync(eventData, result, cancellationToken);
    }

    private void LogStart(DbContextEventData eventData)
    {
        logger.LogDebug(
            "SaveChanges starting on {ContextType}.",
            eventData.Context?.GetType().Name ?? "(null)");
    }
}
