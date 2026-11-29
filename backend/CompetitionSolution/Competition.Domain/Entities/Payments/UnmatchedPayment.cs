using NodaTime;

namespace Competition.Domain.Entities.Payments;

/// <summary>A paid Stripe session that matched no transaction, kept for manual review instead of being dropped.</summary>
public class UnmatchedPayment : BaseEntity
{
    public string StripeSessionId { get; set; } = string.Empty;
    public string? ClientReferenceId { get; set; }
    public string? StripePaymentIntentId { get; set; }
    public long AmountCents { get; set; }
    public string Currency { get; set; } = string.Empty;
    public string? CustomerEmail { get; set; }
    public Instant ReceivedAt { get; set; }
}
