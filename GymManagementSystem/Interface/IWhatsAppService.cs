namespace GymManagementSystem.Interface
{
    public interface IWhatsAppService
    {
        Task<bool> SendAsync(string mobileNumber,string message);
    }
}
