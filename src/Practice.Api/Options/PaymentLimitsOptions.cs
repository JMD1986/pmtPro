namespace Practice.Api.Options;

public class PaymentLimitsOptions
{
    public const string SectionName = "PaymentLimits";

    public const decimal DefaultMaxPaymentAmount = 100_000m;

    public decimal MaxPaymentAmount { get; set; } = DefaultMaxPaymentAmount;
}
