namespace ClientStaffManager
{
    public static class GlobalState
    {
        // Lay token dang nhap hien tai cap quyen cho cac chuc nang con
        public static string AccessToken { get; set; }

        public static string BaseApiUrl { get; set; } = "http://localhost:5095/";
    }
}
