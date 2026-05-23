using GymManagementSystem.Entities;

namespace GymManagementSystem.Interface
{
    public interface IGymSubscriptionService
    {
        Task<IEnumerable<GymSubscription>> GetAllAsync();
        Task<GymSubscription?> GetByIdAsync(int id);
        Task<GymSubscription?> GetActiveSubscriptionAsync(int gymTenantId);
        Task<GymSubscription> AddAsync(GymSubscription subscription);
        Task<GymSubscription?> UpdateAsync(int id, GymSubscription subscription);
        Task<bool> DeleteAsync(int id);
    }
}
