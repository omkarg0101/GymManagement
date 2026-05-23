using GymManagementSystem.DTOs;

namespace GymManagementSystem.Interface
{
    public interface IAuthService
    {
        Task<string?> LoginAsync(LoginDto dto);
    }
}
