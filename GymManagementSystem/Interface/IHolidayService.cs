using GymManagementSystem.Entities;

namespace GymManagementSystem.Interface
{
    public interface IHolidayService
    {
        Task<IEnumerable<Holiday>> GetAllAsync();
        Task<Holiday?> GetByIdAsync(int id);
        Task<Holiday> AddAsync(Holiday holiday);
        Task<Holiday?> UpdateAsync(int id, Holiday holiday);
        Task<bool> DeleteAsync(int id);
    }
}
