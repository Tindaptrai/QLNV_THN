using System;

namespace ClientStaffManager
{
    public static class AuthSession
    {
        // Luu token phien dang nhap
        public static string Token { get; set; }
        public static string Username { get; set; }
        public static DateTime ExpiresAt { get; set; }

        public static bool IsLoggedIn =>
            !string.IsNullOrEmpty(Token) && ExpiresAt > DateTime.UtcNow;

        public static void Clear()
        {
            Token = null;
            Username = null;
            ExpiresAt = DateTime.MinValue;
        }
    }
}
