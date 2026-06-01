using Microsoft.EntityFrameworkCore;
using subscription_manager.model;

namespace subscription_manager.database;

/// <summary>
/// Контекст базы данных менеджера подписок.
/// DbSet-поля соответствуют таблицам PostgreSQL.
/// </summary>
public class SubscriptionDbContext(DbContextOptions<SubscriptionDbContext> options) : DbContext(options)
{
    public DbSet<User> Users { get; set; }
    public DbSet<Subscription> Subscriptions { get; set; }
    public DbSet<Payment> Payments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Таблица пользователей.
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Name).HasMaxLength(200).IsRequired();
            entity.Property(x => x.PreferredCurrencyCode).HasMaxLength(3).IsRequired();
            entity.Property(x => x.MonthlyBudgetLimit).HasPrecision(18, 2);
        });

        // Таблица подписок.
        modelBuilder.Entity<Subscription>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Name).HasMaxLength(200).IsRequired();
            entity.Property(x => x.MonthlyPrice).HasPrecision(18, 2);
            entity.Property(x => x.YearlyPrice).HasPrecision(18, 2);
            entity.Property(x => x.CurrencyCode).HasMaxLength(3).IsRequired();
            entity.Property(x => x.Type).HasConversion<string>();
            entity.Property(x => x.Status).HasConversion<string>();

            // Вычисляемые поля не хранятся в БД.
            entity.Ignore(x => x.IsTrialActive);
            entity.Ignore(x => x.EffectiveMonthlyCost);
            entity.Ignore(x => x.IsOverdue);
        });

        // Таблица платежей.
        modelBuilder.Entity<Payment>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Amount).HasPrecision(18, 2);
            entity.Property(x => x.PaymentMethod).HasMaxLength(50).IsRequired();
            entity.Property(x => x.TransactionId).HasMaxLength(200).IsRequired();
            entity.Property(x => x.CurrencyCode).HasMaxLength(3).IsRequired();
            entity.Property(x => x.Period).HasConversion<string>();

            // Вычисляемые поля не хранятся в БД.
            entity.Ignore(x => x.IsRecurring);
            entity.Ignore(x => x.ShortDescription);
        });
    }
}
