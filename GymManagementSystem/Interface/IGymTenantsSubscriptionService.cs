using GymManagementSystem.Entities;

namespace GymManagementSystem.Interface
{
    public interface IGymTenantsSubscriptionService
    {
        Task<IEnumerable<GymTenantsSubscription>> GetAllAsync(int gymTenantId);
        Task<GymTenantsSubscription?> GetByIdAsync(int id);
        Task<GymTenantsSubscription?> GetActiveSubscriptionAsync(int gymTenantId);
        Task<GymTenantsSubscription> AddAsync(GymTenantsSubscription subscription);
        Task<GymTenantsSubscription?> UpdateAsync(int id, GymTenantsSubscription subscription);
        Task<bool> DeleteAsync(int id);
    }
}
