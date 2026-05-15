using Practice.Api.Entities;

namespace Practice.Api.Dtos;

public record PolicyholderDto(Guid Id, string Name, string Email, string PolicyNumber, DateTime CreatedAtUtc);

public record CreatePolicyholderRequest(string Name, string Email, string PolicyNumber);

public record PaymentDto(
    Guid Id,
    Guid PolicyholderId,
    string PolicyholderName,
    decimal Amount,
    PaymentStatus Status,
    string? Note,
    DateTime CreatedAtUtc);

public record CreatePaymentRequest(Guid PolicyholderId, decimal Amount, string? Note);

public record UpdatePaymentStatusRequest(PaymentStatus Status);

public record StatisticsSummaryDto(int PolicyholderCount, int PaymentCount);
