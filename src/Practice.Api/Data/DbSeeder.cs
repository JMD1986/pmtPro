using Microsoft.EntityFrameworkCore;
using Practice.Api.Entities;

namespace Practice.Api.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(PracticeDbContext db, CancellationToken cancellationToken = default)
    {
        if (await db.Policyholders.AnyAsync(cancellationToken))
            return;

        var ph = new Policyholder
        {
            Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
            Name = "Acme Insurance Co.",
            Email = "billing@acme.example",
            PolicyNumber = "POL-10001",
            CreatedAtUtc = DateTime.UtcNow,
        };

        db.Policyholders.Add(ph);
        db.Payments.AddRange(
            new Payment
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                PolicyholderId = ph.Id,
                Amount = 250.00m,
                Status = PaymentStatus.Completed,
                Note = "Premium — Q1",
                CreatedAtUtc = DateTime.UtcNow.AddDays(-14),
            },
            new Payment
            {
                Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                PolicyholderId = ph.Id,
                Amount = 89.50m,
                Status = PaymentStatus.Pending,
                Note = "Endorsement fee",
                CreatedAtUtc = DateTime.UtcNow.AddDays(-1),
            });

        await db.SaveChangesAsync(cancellationToken);
    }
}
