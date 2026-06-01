using Microsoft.EntityFrameworkCore;
using subscription_manager.api;
using subscription_manager.database;
using subscription_manager.dto;
using subscription_manager.interfaces;
using subscription_manager.services;

/*
 * =============================================================================
 * SUBSCRIPTION MANAGER — МЕНЕДЖЕР ПОДПИСОК
 * =============================================================================
 *
 * Архитектура проекта:
 * - model      : сущности домена (User, Subscription, Payment).
 * - database   : EF Core DbContext + PostgreSQL.
 * - dto        : DTO запросов и ответов + маппер.
 * - interfaces : интерфейсы сервисов.
 * - services   : бизнес-логика.
 * - api        : endpoint-модули (тонкий HTTP-слой).
 *
 * Реализованные сценарии:
 * - управление пользователями и их настройками;
 * - добавление и управление подписками (Netflix, Spotify, Xbox и т.д.);
 * - регистрация платежей со сдвигом даты следующего списания;
 * - сводный расчёт месячных/годовых расходов и сравнение с бюджетом.
 */

var builder = WebApplication.CreateBuilder(args);

// -----------------------------------------------------------------------------
// SWAGGER / OPENAPI
// -----------------------------------------------------------------------------
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new()
    {
        Title = "Subscription Manager API",
        Version = "v1",
        Description = "API менеджера подписок: пользователи, подписки на сервисы, платежи, расчёт расходов."
    });
});

// -----------------------------------------------------------------------------
// DATABASE (EF Core + PostgreSQL)
// -----------------------------------------------------------------------------
var connectionString = builder.Configuration.GetConnectionString("Postgres")
    ?? throw new InvalidOperationException("Не найдена строка подключения ConnectionStrings:Postgres.");

builder.Services.AddDbContext<SubscriptionDbContext>(options =>
{
    options.UseNpgsql(connectionString);
});

// Сервисы с бизнес-логикой.
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ISubscriptionService, SubscriptionService>();
builder.Services.AddScoped<IPaymentService, PaymentService>();
builder.Services.AddScoped<IMapper, Mapper>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    using (var scope = app.Services.CreateScope())
    {
        var db = scope.ServiceProvider.GetRequiredService<SubscriptionDbContext>();
        await db.Database.EnsureCreatedAsync();
    }

    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Subscription Manager API v1");
        options.RoutePrefix = "swagger";
    });
}

var api = app.MapGroup("/api");
api.MapUsersEndpoints();
api.MapSubscriptionsEndpoints();
api.MapPaymentsEndpoints();

app.MapGet("/", () => Results.Ok(new
{
    message = "Subscription Manager API работает. Откройте /api/users, /api/subscriptions, /api/payments.",
    swagger = "/swagger"
}));

await app.RunAsync();
