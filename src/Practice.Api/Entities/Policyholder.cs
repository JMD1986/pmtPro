namespace Practice.Api.Entities;

public class Policyholder
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PolicyNumber { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
}
