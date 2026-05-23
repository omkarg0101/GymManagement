using GymManagementSystem.Entities;

namespace GymManagementSystem.Interface
{
    public interface IMemberService
    {
        Task<IEnumerable<Member>> GetAllAsync(int gymTenantId);
        Task<IEnumerable<Member>> GetActiveAsync(int gymTenantId);
        Task<Member?> GetByIdAsync(int id);
        Task<Member> AddAsync(Member member);
        Task<Member?> UpdateAsync(int id,Member member);
        Task<bool> DeleteAsync(int id);
        //Task<IEnumerable<Member>> ExpiringMembersAsync(int gymTenantId);
    }
}
