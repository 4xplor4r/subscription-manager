namespace subscription_manager.model;

/// <summary>
/// Тип подписки.
/// </summary>
public enum SubscriptionType
{
    Individual,
    Family,
    Trial
}

/// <summary>
/// Статус подписки.
/// </summary>
public enum SubscriptionStatus
{
    Active,
    Suspended,
    Cancelled
}

/// <summary>
/// Подписка пользователя на сервис (Netflix, Spotify, Xbox и т.д.).
/// </summary>
public class Subscription
{
    public Guid Id { get; set; }

    /// <summary>Идентификатор владельца подписки.</summary>
    public Guid UserId { get; set; }

    /// <summary>Название сервиса.</summary>
    public string Name { get; set; } = null!;

    /// <summary>Месячная стоимость в валюте подписки.</summary>
    public decimal MonthlyPrice { get; set; }

    /// <summary>Годовая стоимость (если есть тарифный план на год).</summary>
    public decimal YearlyPrice { get; set; }

    public SubscriptionType Type { get; set; } = SubscriptionType.Individual;

    public SubscriptionStatus Status { get; set; } = SubscriptionStatus.Active;

    /// <summary>Валюта подписки (ISO 4217).</summary>
    public string CurrencyCode { get; set; } = "USD";

    public DateTime StartDate { get; set; }

    /// <summary>Дата следующего планового списания.</summary>
    public DateTime NextBillingDate { get; set; }

    /// <summary>Длительность пробного периода в днях (null — без пробного периода).</summary>
    public int? TrialPeriodDays { get; set; }

    // -----------------------------------------------------------------------
    // Вычисляемые поля (не хранятся в БД)
    // -----------------------------------------------------------------------

    /// <summary>Активен ли пробный период прямо сейчас.</summary>
    public bool IsTrialActive => TrialPeriodDays.HasValue &&
                                  StartDate.AddDays(TrialPeriodDays.Value) > DateTime.UtcNow;

    /// <summary>
    /// Эффективная месячная стоимость с учётом годовой скидки.
    /// Если годовой тариф выгоднее — делится на 12.
    /// </summary>
    public decimal EffectiveMonthlyCost =>
        YearlyPrice > 0 && YearlyPrice < MonthlyPrice * 12
            ? YearlyPrice / 12m
            : MonthlyPrice;

    /// <summary>Просрочено ли очередное списание.</summary>
    public bool IsOverdue => Status == SubscriptionStatus.Active &&
                             NextBillingDate.Date < DateTime.UtcNow.Date;
}
