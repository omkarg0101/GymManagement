namespace GymManagementSystem.Helpers
{
    public static class Passwords
    {
        public static string Hash(string password) => BCrypt.Net.BCrypt.HashPassword(password);

        // Rows copied from the old plain-text column are not BCrypt; they never match until reset.
        public static bool Verify(string password, string hash)
            => hash.StartsWith("$2") && BCrypt.Net.BCrypt.Verify(password, hash);
    }
}
