using GymManagementSystem.DTOs;

namespace GymManagementSystem.Interface
{
    public interface IAuthService
    {
        Task<LoginResultDto?> LoginAsync(LoginDto dto);
    }
}
