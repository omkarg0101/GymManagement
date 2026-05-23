using GymManagementSystem.Entities;

namespace GymManagementSystem.Interface
{
    public interface IMemberService
    {
        Task<IEnumerable<Member>> GetAllAsync();
        Task<Member?> GetByIdAsync(int id);
        Task<Member> AddAsync(Member member);
        Task<Member?> UpdateAsync(Member member);
        Task<bool> DeleteAsync(int id);
        //Task<IEnumerable<Member>> ExpiringMembersAsync(int gymTenantId);
    }
}
