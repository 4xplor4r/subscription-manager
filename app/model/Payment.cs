namespace subscription_manager.model;

/// <summary>
/// Период оплаты.
/// </summary>
public enum PaymentPeriod
{
    Monthly,
    Yearly,
    OneTime
}

/// <summary>
/// Платёж — фиксирует фактическое списание средств по подписке.
/// </summary>
public class Payment
{
    public Guid Id { get; set; }

    /// <summary>Идентификатор подписки, по которой совершён платёж.</summary>
    public Guid SubscriptionId { get; set; }

    /// <summary>Фактически списанная сумма.</summary>
    public decimal Amount { get; set; }

    public DateTime PaymentDate { get; set; }

    public PaymentPeriod Period { get; set; } = PaymentPeriod.Monthly;

    /// <summary>Способ оплаты: Card, PayPal, ApplePay и т.д.</summary>
    public string PaymentMethod { get; set; } = "Card";

    /// <summary>Внешний идентификатор транзакции от платёжной системы.</summary>
    public string TransactionId { get; set; } = null!;

    /// <summary>Валюта фактического платежа (ISO 4217).</summary>
    public string CurrencyCode { get; set; } = null!;

    // -----------------------------------------------------------------------
    // Вычисляемые поля
    // -----------------------------------------------------------------------

    /// <summary>Является ли платёж регулярным.</summary>
    public bool IsRecurring => Period == PaymentPeriod.Monthly || Period == PaymentPeriod.Yearly;

    /// <summary>Краткое описание платежа.</summary>
    public string ShortDescription => $"{Amount} {CurrencyCode} — {PaymentDate:yyyy-MM-dd}";
}
