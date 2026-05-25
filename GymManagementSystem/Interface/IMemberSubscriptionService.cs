using GymManagementSystem.Entities;

namespace GymManagementSystem.Interface
{
    public interface IMemberSubscriptionService
    {
        Task<IEnumerable<MemberSubscription>> GetAllAsync(int gymTenantId);
        Task<MemberSubscription?> GetByIdAsync(int id);
        Task<MemberSubscription?> GetActiveSubscriptionAsync(int memberId);
        Task<MemberSubscription> AddAsync(MemberSubscription subscription);
        Task<MemberSubscription?> UpdateAsync(int id, MemberSubscription subscription);
        Task<bool> DeleteAsync(int id);
    }
}
