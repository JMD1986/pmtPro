namespace Practice.Api.Entities;

public class Payment
{
    public Guid Id { get; set; }
    public Guid PolicyholderId { get; set; }
    public Policyholder Policyholder { get; set; } = null!;
    public decimal Amount { get; set; }
    public PaymentStatus Status { get; set; }
    public string? Note { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}
