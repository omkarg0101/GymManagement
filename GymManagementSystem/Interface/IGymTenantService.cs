using GymManagementSystem.Entities;

namespace GymManagementSystem.Interface
{
    public interface IGymTenantService
    {
        Task<IEnumerable<GymTenant>> GetAllAsync();
        Task<GymTenant?> GetByIdAsync(int id);
        Task<GymTenant> CreateAsync(GymTenant entity);
        Task<GymTenant?> UpdateAsync(int id, GymTenant entity);
        Task<bool> DeleteAsync(int id);
        Task<IEnumerable<GymTenant>> GetActiveTenantsAsync();
    }
}
