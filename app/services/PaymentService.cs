using Microsoft.EntityFrameworkCore;
using subscription_manager.database;
using subscription_manager.dto.request;
using subscription_manager.interfaces;
using subscription_manager.model;

namespace subscription_manager.services;

/// <summary>
/// Сервис регистрации платежей по подпискам.
/// Ключевой бизнес-сценарий: RegisterPaymentAsync — фиксирует платёж
/// и сдвигает NextBillingDate на следующий период.
/// </summary>
public class PaymentService(SubscriptionDbContext db) : IPaymentService
{
    public async Task<IReadOnlyList<Payment>> GetAllAsync()
        => await db.Payments
            .AsNoTracking()
            .OrderByDescending(x => x.PaymentDate)
            .ToListAsync();

    public async Task<IReadOnlyList<Payment>> GetBySubscriptionIdAsync(Guid subscriptionId)
        => await db.Payments
            .AsNoTracking()
            .Where(x => x.SubscriptionId == subscriptionId)
            .OrderByDescending(x => x.PaymentDate)
            .ToListAsync();

    public async Task<Payment?> GetByIdAsync(Guid id)
        => await db.Payments
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);

    /// <summary>
    /// Зарегистрировать платёж по подписке.
    ///
    /// Бизнес-правила:
    /// 1. Подписка должна существовать.
    /// 2. Подписка должна быть активна (не отменена и не приостановлена).
    /// 3. Сумма платежа должна быть положительной.
    /// 4. После записи платежа NextBillingDate сдвигается:
    ///    - Monthly → +1 месяц;
    ///    - Yearly  → +1 год;
    ///    - OneTime → не изменяется.
    /// </summary>
    public async Task<Payment> RegisterPaymentAsync(CreatePaymentRequest request)
    {
        if (request.Amount <= 0)
            throw new ArgumentException("Сумма платежа должна быть больше нуля.");

        var subscription = await db.Subscriptions
            .FirstOrDefaultAsync(x => x.Id == request.SubscriptionId);

        if (subscription is null)
            throw new InvalidOperationException("Подписка не найдена.");

        if (subscription.Status == SubscriptionStatus.Cancelled)
            throw new InvalidOperationException(
                $"Нельзя зарегистрировать платёж по отменённой подписке \"{subscription.Name}\".");

        if (subscription.Status == SubscriptionStatus.Suspended)
            throw new InvalidOperationException(
                $"Нельзя зарегистрировать платёж по приостановленной подписке \"{subscription.Name}\". " +
                "Сначала возобновите подписку.");

        var payment = new Payment
        {
            Id = request.Id ?? Guid.NewGuid(),
            SubscriptionId = subscription.Id,
            Amount = request.Amount,
            PaymentDate = request.PaymentDate,
            Period = request.Period,
            PaymentMethod = request.PaymentMethod,
            TransactionId = string.IsNullOrWhiteSpace(request.TransactionId)
                ? Guid.NewGuid().ToString("N")
                : request.TransactionId,
            CurrencyCode = request.CurrencyCode.ToUpper()
        };

        // Сдвигаем дату следующего списания.
        subscription.NextBillingDate = request.Period switch
        {
            PaymentPeriod.Monthly => subscription.NextBillingDate.AddMonths(1),
            PaymentPeriod.Yearly  => subscription.NextBillingDate.AddYears(1),
            _                     => subscription.NextBillingDate
        };

        db.Payments.Add(payment);
        await db.SaveChangesAsync();
        return payment;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var payment = await db.Payments.FirstOrDefaultAsync(x => x.Id == id);
        if (payment is null) return false;

        db.Payments.Remove(payment);
        await db.SaveChangesAsync();
        return true;
    }
}
