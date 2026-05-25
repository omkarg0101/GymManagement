namespace GymManagementSystem.DTOs
{
    public class LoginResultDto
    {
        public bool Success { get; set; }
        public string Message { get; set; } = null!;
        public string? Token { get; set; }
    }
}
