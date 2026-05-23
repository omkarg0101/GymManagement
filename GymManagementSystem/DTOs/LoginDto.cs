namespace GymManagementSystem.DTOs
{
    public class LoginDto
    {
        public string GymShortName { get; set; } = null!;
        public string Username { get; set; } = null!;
        public string Password { get; set; } = null!;
    }
}
