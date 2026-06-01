using subscription_manager.model;

namespace subscription_manager.dto.response;

/// <summary>
/// Ответ с данными пользователя.
/// </summary>
public record UserResponse
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string PreferredCurrencyCode { get; init; } = string.Empty;
    public decimal? MonthlyBudgetLimit { get; init; }
    public bool EnablePaymentReminders { get; init; }
    public DateTime CreatedAt { get; init; }
}

/// <summary>
/// Сводка расходов пользователя по подпискам.
/// </summary>
public record UserExpenseSummaryResponse
{
    public Guid UserId { get; init; }
    public string UserName { get; init; } = string.Empty;
    public string CurrencyCode { get; init; } = string.Empty;
    public decimal TotalMonthlyExpenses { get; init; }
    public decimal TotalYearlyExpenses { get; init; }
    public decimal? MonthlyBudgetLimit { get; init; }
    public bool IsOverBudget { get; init; }
    public int ActiveSubscriptionsCount { get; init; }
}

/// <summary>
/// Ответ с данными подписки.
/// </summary>
public record SubscriptionResponse
{
    public Guid Id { get; init; }
    public Guid UserId { get; init; }
    public string Name { get; init; } = string.Empty;
    public decimal MonthlyPrice { get; init; }
    public decimal YearlyPrice { get; init; }
    public decimal EffectiveMonthlyCost { get; init; }
    public string Type { get; init; } = string.Empty;
    public string Status { get; init; } = string.Empty;
    public string CurrencyCode { get; init; } = string.Empty;
    public DateTime StartDate { get; init; }
    public DateTime NextBillingDate { get; init; }
    public int? TrialPeriodDays { get; init; }
    public bool IsTrialActive { get; init; }
    public bool IsOverdue { get; init; }
}

/// <summary>
/// Ответ с данными платежа.
/// </summary>
public record PaymentResponse
{
    public Guid Id { get; init; }
    public Guid SubscriptionId { get; init; }
    public string SubscriptionName { get; init; } = string.Empty;
    public decimal Amount { get; init; }
    public DateTime PaymentDate { get; init; }
    public string Period { get; init; } = string.Empty;
    public string PaymentMethod { get; init; } = string.Empty;
    public string TransactionId { get; init; } = string.Empty;
    public string CurrencyCode { get; init; } = string.Empty;
    public bool IsRecurring { get; init; }
    public string ShortDescription { get; init; } = string.Empty;
}
