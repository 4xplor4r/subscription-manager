using subscription_manager.dto.request;
using subscription_manager.model;

namespace subscription_manager.interfaces;

public interface ISubscriptionService
{
    Task<IReadOnlyList<Subscription>> GetAllAsync();
    Task<IReadOnlyList<Subscription>> GetByUserIdAsync(Guid userId);
    Task<Subscription?> GetByIdAsync(Guid id);
    Task<Subscription> CreateAsync(CreateSubscriptionRequest request);
    Task<Subscription?> UpdateAsync(Guid id, UpdateSubscriptionRequest request);
    Task<Subscription?> UpdateStatusAsync(Guid id, UpdateSubscriptionStatusRequest request);
    Task<bool> DeleteAsync(Guid id);
}
