namespace FormApplication
{
    public static class Session
    {
        public static int UserID { get; set; }
        public static string Username { get; set; }
        public static string FullName { get; set; }
        public static string Role { get; set; }

        public static bool IsAdmin()
        {
            return Role == "Admin";
        }

        public static void Clear()
        {
            UserID = 0;
            Username = string.Empty;
            FullName = string.Empty;
            Role = string.Empty;
        }
    }
}