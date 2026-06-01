using subscription_manager.dto.request;
using subscription_manager.model;

namespace subscription_manager.interfaces;

public interface IPaymentService
{
    Task<IReadOnlyList<Payment>> GetAllAsync();
    Task<IReadOnlyList<Payment>> GetBySubscriptionIdAsync(Guid subscriptionId);
    Task<Payment?> GetByIdAsync(Guid id);

    /// <summary>
    /// Ключевой бизнес-сценарий: зарегистрировать платёж по подписке.
    /// Проверяет существование подписки, её статус,
    /// создаёт запись платежа и сдвигает NextBillingDate.
    /// </summary>
    Task<Payment> RegisterPaymentAsync(CreatePaymentRequest request);

    Task<bool> DeleteAsync(Guid id);
}
