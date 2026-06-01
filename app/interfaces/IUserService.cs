using subscription_manager.dto.request;
using subscription_manager.dto.response;
using subscription_manager.model;

namespace subscription_manager.interfaces;

public interface IUserService
{
    Task<IReadOnlyList<User>> GetAllAsync();
    Task<User?> GetByIdAsync(Guid id);
    Task<User> CreateAsync(CreateUserRequest request);
    Task<User?> UpdateAsync(Guid id, UpdateUserRequest request);
    Task<bool> DeleteAsync(Guid id);
    Task<UserExpenseSummaryResponse> GetExpenseSummaryAsync(Guid userId);
}
