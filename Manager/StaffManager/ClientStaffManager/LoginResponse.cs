using System;

namespace ClientStaffManager
{
    public class LoginResponseDto
    {
        public string Token { get; set; }
        public string Username { get; set; }
        public DateTime ExpiresAt { get; set; }
    }
}
