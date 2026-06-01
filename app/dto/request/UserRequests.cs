namespace subscription_manager.dto.request;

/// <summary>
/// Запрос на создание пользователя.
/// </summary>
public record CreateUserRequest
{
    public Guid? Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string PreferredCurrencyCode { get; init; } = "USD";
    public decimal? MonthlyBudgetLimit { get; init; }
    public bool EnablePaymentReminders { get; init; } = true;
}

/// <summary>
/// Запрос на обновление пользователя.
/// </summary>
public record UpdateUserRequest
{
    public string Name { get; init; } = string.Empty;
    public string PreferredCurrencyCode { get; init; } = "USD";
    public decimal? MonthlyBudgetLimit { get; init; }
    public bool EnablePaymentReminders { get; init; } = true;
}
