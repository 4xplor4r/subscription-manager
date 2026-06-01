using Microsoft.EntityFrameworkCore;
using subscription_manager.database;
using subscription_manager.dto.request;
using subscription_manager.dto.response;
using subscription_manager.interfaces;
using subscription_manager.model;

namespace subscription_manager.services;

/// <summary>
/// Сервис управления пользователями и их сводной статистикой расходов.
/// </summary>
public class UserService(SubscriptionDbContext db) : IUserService
{
    public async Task<IReadOnlyList<User>> GetAllAsync()
        => await db.Users
            .AsNoTracking()
            .OrderBy(x => x.Name)
            .ToListAsync();

    public async Task<User?> GetByIdAsync(Guid id)
        => await db.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);

    public async Task<User> CreateAsync(CreateUserRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            throw new ArgumentException("Имя пользователя не может быть пустым.");

        var user = new User
        {
            Id = request.Id ?? Guid.NewGuid(),
            Name = request.Name.Trim(),
            PreferredCurrencyCode = request.PreferredCurrencyCode.ToUpper(),
            MonthlyBudgetLimit = request.MonthlyBudgetLimit,
            EnablePaymentReminders = request.EnablePaymentReminders,
            CreatedAt = DateTime.UtcNow
        };

        db.Users.Add(user);
        await db.SaveChangesAsync();
        return user;
    }

    public async Task<User?> UpdateAsync(Guid id, UpdateUserRequest request)
    {
        var user = await db.Users.FirstOrDefaultAsync(x => x.Id == id);
        if (user is null) return null;

        if (string.IsNullOrWhiteSpace(request.Name))
            throw new ArgumentException("Имя пользователя не может быть пустым.");

        user.Name = request.Name.Trim();
        user.PreferredCurrencyCode = request.PreferredCurrencyCode.ToUpper();
        user.MonthlyBudgetLimit = request.MonthlyBudgetLimit;
        user.EnablePaymentReminders = request.EnablePaymentReminders;

        await db.SaveChangesAsync();
        return user;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var user = await db.Users.FirstOrDefaultAsync(x => x.Id == id);
        if (user is null) return false;

        db.Users.Remove(user);
        await db.SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// Считает суммарные расходы пользователя по всем активным подпискам
    /// и сравнивает с бюджетным лимитом.
    /// </summary>
    public async Task<UserExpenseSummaryResponse> GetExpenseSummaryAsync(Guid userId)
    {
        var user = await db.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == userId)
            ?? throw new InvalidOperationException("Пользователь не найден.");

        var activeSubscriptions = await db.Subscriptions
            .AsNoTracking()
            .Where(x => x.UserId == userId && x.Status == SubscriptionStatus.Active)
            .ToListAsync();

        var totalMonthly = activeSubscriptions.Sum(x => x.EffectiveMonthlyCost);
        var totalYearly = totalMonthly * 12;
        var isOverBudget = user.MonthlyBudgetLimit.HasValue &&
                           totalMonthly > user.MonthlyBudgetLimit.Value;

        return new UserExpenseSummaryResponse
        {
            UserId = user.Id,
            UserName = user.Name,
            CurrencyCode = user.PreferredCurrencyCode,
            TotalMonthlyExpenses = totalMonthly,
            TotalYearlyExpenses = totalYearly,
            MonthlyBudgetLimit = user.MonthlyBudgetLimit,
            IsOverBudget = isOverBudget,
            ActiveSubscriptionsCount = activeSubscriptions.Count
        };
    }
}
