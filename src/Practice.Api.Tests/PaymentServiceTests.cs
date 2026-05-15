using Microsoft.EntityFrameworkCore;
using Practice.Api.Data;
using Practice.Api.Dtos;
using Practice.Api.Entities;
using Practice.Api.Options;
using Practice.Api.Services;

namespace Practice.Api.Tests;

public class PaymentServiceTests
{
    private static PaymentService CreateSut(PracticeDbContext db, decimal? maxPaymentAmount = null)
    {
        var limits = new PaymentLimitsOptions
        {
            MaxPaymentAmount = maxPaymentAmount ?? PaymentLimitsOptions.DefaultMaxPaymentAmount,
        };
        return new PaymentService(db, Microsoft.Extensions.Options.Options.Create(limits));
    }

    private static PracticeDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<PracticeDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        var db = new PracticeDbContext(options);
        db.Database.EnsureCreated();
        return db;
    }

    [Fact]
    public async Task CreateAsync_rejects_non_positive_amount()
    {
        await using var db = CreateContext();
        var ph = NewPolicyholder();
        db.Policyholders.Add(ph);
        await db.SaveChangesAsync();

        var sut = CreateSut(db);
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
            sut.CreateAsync(new CreatePaymentRequest(ph.Id, 0, null), default));
    }

    [Fact]
    public async Task CreateAsync_rejects_amount_over_max()
    {
        await using var db = CreateContext();
        var ph = NewPolicyholder();
        db.Policyholders.Add(ph);
        await db.SaveChangesAsync();

        var sut = CreateSut(db);
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
            sut.CreateAsync(new CreatePaymentRequest(ph.Id, PaymentLimitsOptions.DefaultMaxPaymentAmount + 1, null), default));
    }

    [Fact]
    public async Task CreateAsync_rejects_unknown_policyholder()
    {
        await using var db = CreateContext();
        var sut = CreateSut(db);
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            sut.CreateAsync(new CreatePaymentRequest(Guid.NewGuid(), 10, null), default));
    }

    [Fact]
    public async Task CreateAsync_persists_pending_payment()
    {
        await using var db = CreateContext();
        var ph = NewPolicyholder();
        db.Policyholders.Add(ph);
        await db.SaveChangesAsync();

        var sut = CreateSut(db);
        var dto = await sut.CreateAsync(new CreatePaymentRequest(ph.Id, 42.5m, "note"), default);

        Assert.Equal(PaymentStatus.Pending, dto.Status);
        Assert.Equal(42.5m, dto.Amount);
        Assert.True(await db.Payments.AnyAsync(p => p.Id == dto.Id));
    }

    [Fact]
    public async Task UpdateStatusAsync_blocks_reopening_completed_payment()
    {
        await using var db = CreateContext();
        var ph = NewPolicyholder();
        db.Policyholders.Add(ph);
        var pay = new Payment
        {
            Id = Guid.NewGuid(),
            PolicyholderId = ph.Id,
            Amount = 10,
            Status = PaymentStatus.Completed,
            CreatedAtUtc = DateTime.UtcNow,
        };
        db.Payments.Add(pay);
        await db.SaveChangesAsync();

        var sut = CreateSut(db);
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            sut.UpdateStatusAsync(pay.Id, new UpdatePaymentStatusRequest(PaymentStatus.Pending), default));
    }

    [Fact]
    public async Task UpdateStatusAsync_allows_pending_to_completed()
    {
        await using var db = CreateContext();
        var ph = NewPolicyholder();
        db.Policyholders.Add(ph);
        var pay = new Payment
        {
            Id = Guid.NewGuid(),
            PolicyholderId = ph.Id,
            Amount = 10,
            Status = PaymentStatus.Pending,
            CreatedAtUtc = DateTime.UtcNow,
        };
        db.Payments.Add(pay);
        await db.SaveChangesAsync();

        var sut = CreateSut(db);
        var dto = await sut.UpdateStatusAsync(pay.Id, new UpdatePaymentStatusRequest(PaymentStatus.Completed), default);

        Assert.Equal(PaymentStatus.Completed, dto.Status);
    }

    private static Policyholder NewPolicyholder() => new()
    {
        Id = Guid.NewGuid(),
        Name = "Test Co",
        Email = $"t{Guid.NewGuid():N}@example.test",
        PolicyNumber = "POL-1",
        CreatedAtUtc = DateTime.UtcNow,
    };
}
