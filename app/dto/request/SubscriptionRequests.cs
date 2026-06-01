using subscription_manager.model;

namespace subscription_manager.dto.request;

/// <summary>
/// Запрос на создание подписки.
/// </summary>
public record CreateSubscriptionRequest
{
    public Guid? Id { get; init; }
    public Guid UserId { get; init; }
    public string Name { get; init; } = string.Empty;
    public decimal MonthlyPrice { get; init; }
    public decimal YearlyPrice { get; init; }
    public SubscriptionType Type { get; init; } = SubscriptionType.Individual;
    public string CurrencyCode { get; init; } = "USD";
    public DateTime StartDate { get; init; }
    public DateTime NextBillingDate { get; init; }
    public int? TrialPeriodDays { get; init; }
}

/// <summary>
/// Запрос на изменение статуса подписки.
/// </summary>
public record UpdateSubscriptionStatusRequest
{
    public SubscriptionStatus Status { get; init; }
}

/// <summary>
/// Запрос на обновление подписки.
/// </summary>
public record UpdateSubscriptionRequest
{
    public string Name { get; init; } = string.Empty;
    public decimal MonthlyPrice { get; init; }
    public decimal YearlyPrice { get; init; }
    public SubscriptionType Type { get; init; } = SubscriptionType.Individual;
    public string CurrencyCode { get; init; } = "USD";
    public DateTime NextBillingDate { get; init; }
    public int? TrialPeriodDays { get; init; }
}
