using subscription_manager.dto;
using subscription_manager.dto.request;
using subscription_manager.dto.response;
using subscription_manager.interfaces;

namespace subscription_manager.api;

public static class SubscriptionsEndpoints
{
    /// <summary>
    /// Endpoint'ы для управления подписками.
    /// </summary>
    public static RouteGroupBuilder MapSubscriptionsEndpoints(this RouteGroupBuilder api)
    {
        var group = api.MapGroup("/subscriptions").WithTags("Subscriptions");

        group.MapGet("/", async (ISubscriptionService subscriptions, IMapper mapper) =>
            {
                var result = await subscriptions.GetAllAsync();
                return Results.Ok(result.Select(mapper.Map));
            })
            .WithSummary("Получить все подписки")
            .Produces<IEnumerable<SubscriptionResponse>>(StatusCodes.Status200OK);

        group.MapGet("/user/{userId:guid}", async (Guid userId, ISubscriptionService subscriptions, IMapper mapper) =>
            {
                var result = await subscriptions.GetByUserIdAsync(userId);
                return Results.Ok(result.Select(mapper.Map));
            })
            .WithSummary("Получить подписки пользователя")
            .WithDescription("Возвращает все подписки указанного пользователя.")
            .Produces<IEnumerable<SubscriptionResponse>>(StatusCodes.Status200OK);

        group.MapGet("/{subscriptionId:guid}",
                async (Guid subscriptionId, ISubscriptionService subscriptions, IMapper mapper) =>
            {
                var subscription = await subscriptions.GetByIdAsync(subscriptionId);
                return subscription is null
                    ? Results.NotFound(new ErrorResponse { Message = "Подписка не найдена." })
                    : Results.Ok(mapper.Map(subscription));
            })
            .WithSummary("Получить подписку по идентификатору")
            .Produces<SubscriptionResponse>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapPost("/", async (CreateSubscriptionRequest request,
                ISubscriptionService subscriptions, IMapper mapper) =>
            {
                try
                {
                    var subscription = await subscriptions.CreateAsync(request);
                    return Results.Created($"/api/subscriptions/{subscription.Id}", mapper.Map(subscription));
                }
                catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Добавить подписку")
            .WithDescription("Создаёт новую подписку для пользователя. Проверяет существование пользователя.")
            .Produces<SubscriptionResponse>(StatusCodes.Status201Created)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest);

        group.MapPut("/{subscriptionId:guid}", async (Guid subscriptionId, UpdateSubscriptionRequest request,
                ISubscriptionService subscriptions, IMapper mapper) =>
            {
                try
                {
                    var subscription = await subscriptions.UpdateAsync(subscriptionId, request);
                    return subscription is null
                        ? Results.NotFound(new ErrorResponse { Message = "Подписка не найдена." })
                        : Results.Ok(mapper.Map(subscription));
                }
                catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Обновить подписку")
            .Produces<SubscriptionResponse>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapPatch("/{subscriptionId:guid}/status", async (Guid subscriptionId,
                UpdateSubscriptionStatusRequest request,
                ISubscriptionService subscriptions, IMapper mapper) =>
            {
                var subscription = await subscriptions.UpdateStatusAsync(subscriptionId, request);
                return subscription is null
                    ? Results.NotFound(new ErrorResponse { Message = "Подписка не найдена." })
                    : Results.Ok(mapper.Map(subscription));
            })
            .WithSummary("Изменить статус подписки")
            .WithDescription("Позволяет активировать, приостановить или отменить подписку.")
            .Produces<SubscriptionResponse>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapDelete("/{subscriptionId:guid}",
                async (Guid subscriptionId, ISubscriptionService subscriptions) =>
            {
                var deleted = await subscriptions.DeleteAsync(subscriptionId);
                return deleted
                    ? Results.NoContent()
                    : Results.NotFound(new ErrorResponse { Message = "Подписка не найдена." });
            })
            .WithSummary("Удалить подписку")
            .Produces(StatusCodes.Status204NoContent)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        return api;
    }
}
