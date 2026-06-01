using subscription_manager.dto;
using subscription_manager.dto.request;
using subscription_manager.dto.response;
using subscription_manager.interfaces;

namespace subscription_manager.api;

public static class UsersEndpoints
{
    /// <summary>
    /// Endpoint'ы для управления пользователями и просмотра сводки расходов.
    /// </summary>
    public static RouteGroupBuilder MapUsersEndpoints(this RouteGroupBuilder api)
    {
        var group = api.MapGroup("/users").WithTags("Users");

        group.MapGet("/", async (IUserService users, IMapper mapper) =>
            {
                var result = await users.GetAllAsync();
                return Results.Ok(result.Select(mapper.Map));
            })
            .WithSummary("Получить список пользователей")
            .WithDescription("Возвращает всех зарегистрированных пользователей.")
            .Produces<IEnumerable<UserResponse>>(StatusCodes.Status200OK);

        group.MapGet("/{userId:guid}", async (Guid userId, IUserService users, IMapper mapper) =>
            {
                var user = await users.GetByIdAsync(userId);
                return user is null
                    ? Results.NotFound(new ErrorResponse { Message = "Пользователь не найден." })
                    : Results.Ok(mapper.Map(user));
            })
            .WithSummary("Получить пользователя по идентификатору")
            .Produces<UserResponse>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapGet("/{userId:guid}/summary", async (Guid userId, IUserService users) =>
            {
                try
                {
                    var summary = await users.GetExpenseSummaryAsync(userId);
                    return Results.Ok(summary);
                }
                catch (InvalidOperationException ex)
                {
                    return Results.NotFound(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Сводка расходов пользователя")
            .WithDescription("Считает суммарные месячные и годовые расходы по активным подпискам, " +
                             "сравнивает с бюджетным лимитом.")
            .Produces<UserExpenseSummaryResponse>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapPost("/", async (CreateUserRequest request, IUserService users, IMapper mapper) =>
            {
                try
                {
                    var user = await users.CreateAsync(request);
                    return Results.Created($"/api/users/{user.Id}", mapper.Map(user));
                }
                catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Создать пользователя")
            .Produces<UserResponse>(StatusCodes.Status201Created)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest);

        group.MapPut("/{userId:guid}", async (Guid userId, UpdateUserRequest request,
                IUserService users, IMapper mapper) =>
            {
                try
                {
                    var user = await users.UpdateAsync(userId, request);
                    return user is null
                        ? Results.NotFound(new ErrorResponse { Message = "Пользователь не найден." })
                        : Results.Ok(mapper.Map(user));
                }
                catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Обновить данные пользователя")
            .Produces<UserResponse>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapDelete("/{userId:guid}", async (Guid userId, IUserService users) =>
            {
                var deleted = await users.DeleteAsync(userId);
                return deleted
                    ? Results.NoContent()
                    : Results.NotFound(new ErrorResponse { Message = "Пользователь не найден." });
            })
            .WithSummary("Удалить пользователя")
            .Produces(StatusCodes.Status204NoContent)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        return api;
    }
}
