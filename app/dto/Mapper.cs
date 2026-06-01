using subscription_manager.dto.response;
using subscription_manager.model;

namespace subscription_manager.dto;

public interface IMapper
{
    UserResponse Map(User user);
    SubscriptionResponse Map(Subscription subscription);
    PaymentResponse Map(Payment payment, string subscriptionName);
}

/// <summary>
/// Маппер: доменные модели → DTO ответов.
/// </summary>
public class Mapper : IMapper
{
    public UserResponse Map(User user) => new()
    {
        Id = user.Id,
        Name = user.Name,
        PreferredCurrencyCode = user.PreferredCurrencyCode,
        MonthlyBudgetLimit = user.MonthlyBudgetLimit,
        EnablePaymentReminders = user.EnablePaymentReminders,
        CreatedAt = user.CreatedAt
    };

    public SubscriptionResponse Map(Subscription subscription) => new()
    {
        Id = subscription.Id,
        UserId = subscription.UserId,
        Name = subscription.Name,
        MonthlyPrice = subscription.MonthlyPrice,
        YearlyPrice = subscription.YearlyPrice,
        EffectiveMonthlyCost = subscription.EffectiveMonthlyCost,
        Type = subscription.Type.ToString(),
        Status = subscription.Status.ToString(),
        CurrencyCode = subscription.CurrencyCode,
        StartDate = subscription.StartDate,
        NextBillingDate = subscription.NextBillingDate,
        TrialPeriodDays = subscription.TrialPeriodDays,
        IsTrialActive = subscription.IsTrialActive,
        IsOverdue = subscription.IsOverdue
    };

    public PaymentResponse Map(Payment payment, string subscriptionName) => new()
    {
        Id = payment.Id,
        SubscriptionId = payment.SubscriptionId,
        SubscriptionName = subscriptionName,
        Amount = payment.Amount,
        PaymentDate = payment.PaymentDate,
        Period = payment.Period.ToString(),
        PaymentMethod = payment.PaymentMethod,
        TransactionId = payment.TransactionId,
        CurrencyCode = payment.CurrencyCode,
        IsRecurring = payment.IsRecurring,
        ShortDescription = payment.ShortDescription
    };
}
