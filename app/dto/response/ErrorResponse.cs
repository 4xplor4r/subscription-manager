namespace subscription_manager.dto.response;

/// <summary>
/// Единая модель ошибки для всех 400/404 ответов.
/// </summary>
public record ErrorResponse
{
    public string Message { get; init; } = string.Empty;
}
