namespace GymManagementSystem.Helpers
{
    public static class Roles
    {
        public const string Admin = "Admin"; // platform owner
        public const string Gym = "Gym";     // any logged-in gym user
        public const string Owner = "Owner"; // gym owner
        public const string Staff = "Staff";
        public const string Subscribed = "Subscribed"; // gym user whose gym has a running subscription
    }
}
