using subscription_manager.dto;
using subscription_manager.dto.request;
using subscription_manager.dto.response;
using subscription_manager.interfaces;

namespace subscription_manager.api;

public static class PaymentsEndpoints
{
    /// <summary>
    /// Endpoint'ы для регистрации и просмотра платежей.
    /// </summary>
    public static RouteGroupBuilder MapPaymentsEndpoints(this RouteGroupBuilder api)
    {
        var group = api.MapGroup("/payments").WithTags("Payments");

        group.MapGet("/", async (IPaymentService payments, ISubscriptionService subscriptions, IMapper mapper) =>
            {
                var result = await payments.GetAllAsync();
                var allSubs = await subscriptions.GetAllAsync();
                var subNames = allSubs.ToDictionary(x => x.Id, x => x.Name);

                return Results.Ok(result.Select(p =>
                    mapper.Map(p, subNames.GetValueOrDefault(p.SubscriptionId, "Неизвестная подписка"))));
            })
            .WithSummary("Получить все платежи")
            .WithDescription("История всех зарегистрированных платежей по всем подпискам.")
            .Produces<IEnumerable<PaymentResponse>>(StatusCodes.Status200OK);

        group.MapGet("/subscription/{subscriptionId:guid}",
                async (Guid subscriptionId, IPaymentService payments,
                    ISubscriptionService subscriptions, IMapper mapper) =>
            {
                var subscription = await subscriptions.GetByIdAsync(subscriptionId);
                if (subscription is null)
                    return Results.NotFound(new ErrorResponse { Message = "Подписка не найдена." });

                var result = await payments.GetBySubscriptionIdAsync(subscriptionId);
                return Results.Ok(result.Select(p => mapper.Map(p, subscription.Name)));
            })
            .WithSummary("Получить платежи по подписке")
            .Produces<IEnumerable<PaymentResponse>>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapGet("/{paymentId:guid}",
                async (Guid paymentId, IPaymentService payments,
                    ISubscriptionService subscriptions, IMapper mapper) =>
            {
                var payment = await payments.GetByIdAsync(paymentId);
                if (payment is null)
                    return Results.NotFound(new ErrorResponse { Message = "Платёж не найден." });

                var subscription = await subscriptions.GetByIdAsync(payment.SubscriptionId);
                var subName = subscription?.Name ?? "Неизвестная подписка";
                return Results.Ok(mapper.Map(payment, subName));
            })
            .WithSummary("Получить платёж по идентификатору")
            .Produces<PaymentResponse>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapPost("/", async (CreatePaymentRequest request,
                IPaymentService payments, ISubscriptionService subscriptions, IMapper mapper) =>
            {
                try
                {
                    var payment = await payments.RegisterPaymentAsync(request);

                    // Загружаем подписку для имени в ответе.
                    var subscription = await subscriptions.GetByIdAsync(payment.SubscriptionId);
                    var subName = subscription?.Name ?? "Подписка";

                    return Results.Created($"/api/payments/{payment.Id}", mapper.Map(payment, subName));
                }
                catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Зарегистрировать платёж")
            .WithDescription(
                "Ключевой бизнес-сценарий: фиксирует списание по подписке. " +
                "Проверяет существование подписки и её статус (нельзя платить по отменённой/приостановленной). " +
                "После регистрации платежа сдвигает NextBillingDate на следующий период.")
            .Produces<PaymentResponse>(StatusCodes.Status201Created)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest);

        group.MapDelete("/{paymentId:guid}", async (Guid paymentId, IPaymentService payments) =>
            {
                var deleted = await payments.DeleteAsync(paymentId);
                return deleted
                    ? Results.NoContent()
                    : Results.NotFound(new ErrorResponse { Message = "Платёж не найден." });
            })
            .WithSummary("Удалить платёж")
            .Produces(StatusCodes.Status204NoContent)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        return api;
    }
}
