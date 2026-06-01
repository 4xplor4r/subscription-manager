using subscription_manager.model;

namespace subscription_manager.dto.request;

/// <summary>
/// Запрос на регистрацию платежа по подписке.
/// </summary>
public record CreatePaymentRequest
{
    public Guid? Id { get; init; }
    public Guid SubscriptionId { get; init; }
    public decimal Amount { get; init; }
    public DateTime PaymentDate { get; init; }
    public PaymentPeriod Period { get; init; } = PaymentPeriod.Monthly;
    public string PaymentMethod { get; init; } = "Card";
    public string TransactionId { get; init; } = string.Empty;
    public string CurrencyCode { get; init; } = "USD";
}
