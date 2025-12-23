namespace API_QUANLYNHANVIEN.Models.Entities
{
    /// <summary>
    /// Tên role chuẩn dùng trong hệ thống & trong JWT.
    /// </summary>
    public static class RoleNames
    {
        // Quản trị hệ thống
        public const string Admin = "Admin";

        // Nhóm HR + Manager (dùng chung 1 quyền trong API)
        public const string HrManager = "HR/Manager";

        // Nhân viên thường
        public const string NhanVien = "Nhân viên";
    }
}
