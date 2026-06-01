namespace subscription_manager.model;

/// <summary>
/// Пользователь — владелец подписок.
/// </summary>
public class User
{
    public Guid Id { get; set; }

    /// <summary>Имя пользователя.</summary>
    public string Name { get; set; } = null!;

    /// <summary>Предпочитаемая валюта для сводных расчётов.</summary>
    public string PreferredCurrencyCode { get; set; } = "USD";

    /// <summary>Необязательный месячный бюджетный лимит.</summary>
    public decimal? MonthlyBudgetLimit { get; set; }

    /// <summary>Включены ли напоминания о предстоящих списаниях.</summary>
    public bool EnablePaymentReminders { get; set; } = true;

    public DateTime CreatedAt { get; set; }
}
