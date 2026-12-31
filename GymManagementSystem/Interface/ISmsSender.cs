namespace GymManagementSystem.Interface
{
    // One implementation per provider: moving to a DLT provider is a new class and one line in Program.cs.
    public interface ISmsSender
    {
        // Null when the provider accepted the SMS, otherwise the reason, worded for the front desk.
        Task<string?> SendAsync(string mobileNumber, string message);
    }
}
