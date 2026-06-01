using Microsoft.EntityFrameworkCore;
using subscription_manager.database;
using subscription_manager.dto.request;
using subscription_manager.interfaces;
using subscription_manager.model;

namespace subscription_manager.services;

/// <summary>
/// Сервис управления подписками пользователя.
/// </summary>
public class SubscriptionService(SubscriptionDbContext db) : ISubscriptionService
{
    public async Task<IReadOnlyList<Subscription>> GetAllAsync()
        => await db.Subscriptions
            .AsNoTracking()
            .OrderBy(x => x.Name)
            .ToListAsync();

    public async Task<IReadOnlyList<Subscription>> GetByUserIdAsync(Guid userId)
        => await db.Subscriptions
            .AsNoTracking()
            .Where(x => x.UserId == userId)
            .OrderBy(x => x.Name)
            .ToListAsync();

    public async Task<Subscription?> GetByIdAsync(Guid id)
        => await db.Subscriptions
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);

    public async Task<Subscription> CreateAsync(CreateSubscriptionRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            throw new ArgumentException("Название подписки не может быть пустым.");

        if (request.MonthlyPrice < 0)
            throw new ArgumentException("Месячная стоимость не может быть отрицательной.");

        var userExists = await db.Users.AnyAsync(x => x.Id == request.UserId);
        if (!userExists)
            throw new InvalidOperationException("Пользователь не найден.");

        var subscription = new Subscription
        {
            Id = request.Id ?? Guid.NewGuid(),
            UserId = request.UserId,
            Name = request.Name.Trim(),
            MonthlyPrice = request.MonthlyPrice,
            YearlyPrice = request.YearlyPrice,
            Type = request.Type,
            Status = SubscriptionStatus.Active,
            CurrencyCode = request.CurrencyCode.ToUpper(),
            StartDate = request.StartDate,
            NextBillingDate = request.NextBillingDate,
            TrialPeriodDays = request.TrialPeriodDays
        };

        db.Subscriptions.Add(subscription);
        await db.SaveChangesAsync();
        return subscription;
    }

    public async Task<Subscription?> UpdateAsync(Guid id, UpdateSubscriptionRequest request)
    {
        var subscription = await db.Subscriptions.FirstOrDefaultAsync(x => x.Id == id);
        if (subscription is null) return null;

        if (string.IsNullOrWhiteSpace(request.Name))
            throw new ArgumentException("Название подписки не может быть пустым.");

        if (request.MonthlyPrice < 0)
            throw new ArgumentException("Месячная стоимость не может быть отрицательной.");

        subscription.Name = request.Name.Trim();
        subscription.MonthlyPrice = request.MonthlyPrice;
        subscription.YearlyPrice = request.YearlyPrice;
        subscription.Type = request.Type;
        subscription.CurrencyCode = request.CurrencyCode.ToUpper();
        subscription.NextBillingDate = request.NextBillingDate;
        subscription.TrialPeriodDays = request.TrialPeriodDays;

        await db.SaveChangesAsync();
        return subscription;
    }

    public async Task<Subscription?> UpdateStatusAsync(Guid id, UpdateSubscriptionStatusRequest request)
    {
        var subscription = await db.Subscriptions.FirstOrDefaultAsync(x => x.Id == id);
        if (subscription is null) return null;

        subscription.Status = request.Status;
        await db.SaveChangesAsync();
        return subscription;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var subscription = await db.Subscriptions.FirstOrDefaultAsync(x => x.Id == id);
        if (subscription is null) return false;

        db.Subscriptions.Remove(subscription);
        await db.SaveChangesAsync();
        return true;
    }
}
