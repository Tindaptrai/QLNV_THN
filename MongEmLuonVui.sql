USE MongEmLuonVui;
GO

SET NOCOUNT ON;

IF OBJECT_ID('dbo.NhatKyKiemTras', 'U') IS NOT NULL
    DELETE FROM NhatKyKiemTras;

IF OBJECT_ID('dbo.Emails', 'U') IS NOT NULL
    DELETE FROM Emails;

IF OBJECT_ID('dbo.BangLuongs', 'U') IS NOT NULL
    DELETE FROM BangLuongs;

IF OBJECT_ID('dbo.LichLamViecs', 'U') IS NOT NULL
    DELETE FROM LichLamViecs;

IF OBJECT_ID('dbo.NhanViens', 'U') IS NOT NULL
    DELETE FROM NhanViens;

IF OBJECT_ID('dbo.Admins', 'U') IS NOT NULL
    DELETE FROM Admins;

IF OBJECT_ID('dbo.CaLamViecs', 'U') IS NOT NULL
    DELETE FROM CaLamViecs;

IF OBJECT_ID('dbo.PhongBans', 'U') IS NOT NULL
    DELETE FROM PhongBans;

IF OBJECT_ID('dbo.TrangThaiLamViecs', 'U') IS NOT NULL
    DELETE FROM TrangThaiLamViecs;

IF OBJECT_ID('dbo.VaiTros', 'U') IS NOT NULL
    DELETE FROM VaiTros;

------------------------------------------------------------
--  RESET IDENTITY VỀ 0 ĐỂ INSERT LẠI TỪ 1
------------------------------------------------------------
-- Nếu bảng nào KHÔNG có IDENTITY thì lệnh này sẽ báo lỗi,
-- nhưng với mô hình EF hiện tại thì mấy bảng này đều có IDENTITY.
BEGIN TRY
    DBCC CHECKIDENT ('VaiTros', RESEED, 0);
END TRY BEGIN CATCH END CATCH;

BEGIN TRY
    DBCC CHECKIDENT ('TrangThaiLamViecs', RESEED, 0);
END TRY BEGIN CATCH END CATCH;

BEGIN TRY
    DBCC CHECKIDENT ('PhongBans', RESEED, 0);
END TRY BEGIN CATCH END CATCH;

BEGIN TRY
    DBCC CHECKIDENT ('Admins', RESEED, 0);
END TRY BEGIN CATCH END CATCH;

BEGIN TRY
    DBCC CHECKIDENT ('NhanViens', RESEED, 0);
END TRY BEGIN CATCH END CATCH;

BEGIN TRY
    DBCC CHECKIDENT ('CaLamViecs', RESEED, 0);
END TRY BEGIN CATCH END CATCH;

------------------------------------------------------------
--  1. VAI TRÒ (VaiTros)
--     Kết quả mong muốn:
--       1 = Admin, 2 = HrManager, 3 = Manager, 4 = Employee
------------------------------------------------------------
INSERT INTO VaiTros (TenVaiTro)
VALUES
    (N'Admin'),        -- MaVaiTro = 1
    (N'HrManager'),    -- MaVaiTro = 2
    (N'Manager'),      -- MaVaiTro = 3
    (N'Employee');     -- MaVaiTro = 4

------------------------------------------------------------
--  2. TRẠNG THÁI LÀM VIỆC (TrangThaiLamViecs)
------------------------------------------------------------
INSERT INTO TrangThaiLamViecs (TenTrangThai)
VALUES
    (N'Đang làm việc'),      -- 1
    (N'Nghỉ thử việc'),      -- 2
    (N'Nghỉ chính thức'),    -- 3
    (N'Nghỉ thai sản');      -- 4

------------------------------------------------------------
--  3. PHÒNG BAN (PhongBans)
--     Kết quả mong muốn:
--       1..4 ứng với các phòng bên dưới
------------------------------------------------------------
INSERT INTO PhongBans (TenPhongBan)
VALUES
    (N'Ban Giám đốc'),    -- 1
    (N'Phòng Nhân sự'),   -- 2
    (N'Phòng Kế toán'),   -- 3
    (N'Phòng Kinh doanh');-- 4

------------------------------------------------------------
--  4. ADMIN (Admins)
--     Mật khẩu cho tất cả: admin@123
--     PasswordHash là BCrypt hash sẵn cho "admin@123"
------------------------------------------------------------
INSERT INTO Admins 
    (TenDangNhap, Email, PasswordHash, IsActive, MaVaiTro, FailedLoginCount, LockoutEnd)
VALUES
    (N'admin',      N'admin@example.com',
     N'$2a$10$hbxecwitQQ.dDT4JOFzQAulNySFwEpaFLw38jda6Td.Y/cOiRzDFu',
     1, 1, 0, NULL),

    (N'hr01',       N'hr01@example.com',
     N'$2a$10$hbxecwitQQ.dDT4JOFzQAulNySFwEpaFLw38jda6Td.Y/cOiRzDFu',
     1, 2, 0, NULL),

    (N'manager01',  N'manager01@example.com',
     N'$2a$10$hbxecwitQQ.dDT4JOFzQAulNySFw38jda6Td.Y/cOiRzDFu',
     1, 3, 0, NULL);

------------------------------------------------------------
--  5. NHÂN VIÊN (NhanViens)
--     Dùng MaPhongBan = 1..4, MaVaiTro = 2,3,4 như đã seed ở trên
------------------------------------------------------------
INSERT INTO NhanViens
    (HoTen,           Email,                    SoDienThoai,
     MaPhongBan, MaVaiTro,
     NgayTuyenDung,   NgayNghiViec,             LuongCoBan,    IsActive)
VALUES
    (N'Nguyễn Văn A', 'a.nv@example.com',       '0900000001',
     2,          2,
     '2023-01-15',    NULL,                     12000000,      1),

    (N'Trần Thị B',   'b.tt@example.com',       '0900000002',
     3,          4,
     '2023-03-01',    NULL,                     10000000,      1),

    (N'Lê Văn C',     'c.lv@example.com',       '0900000003',
     4,          3,
     '2022-10-20',    NULL,                     15000000,      1),

    (N'Phạm Thị D',   'd.pt@example.com',       '0900000004',
     4,          4,
     '2024-02-01',    NULL,                     9000000,       1),

    (N'Đỗ Văn E',     'e.dv@example.com',       '0900000005',
     3,          4,
     '2021-05-10',    '2024-01-31',             8000000,       0);

------------------------------------------------------------
--  6. CA LÀM VIỆC (CaLamViecs)
--     Muốn MaCa = 1,2,3 tương ứng 3 ca
------------------------------------------------------------
INSERT INTO CaLamViecs (TenCa, GioBatDau, GioKetThuc)
VALUES
    (N'Ca sáng',  '08:00:00', '12:00:00'),  -- 1
    (N'Ca chiều', '13:00:00', '17:00:00'),  -- 2
    (N'Ca tối',   '17:00:00', '21:00:00');  -- 3

------------------------------------------------------------
--  7. LỊCH LÀM VIỆC (LichLamViecs)
--     Dùng MaNhanVien = 1..3, MaCa = 1..3
------------------------------------------------------------
INSERT INTO LichLamViecs (MaNhanVien, NgayLamViec, MaCa, GhiChu)
VALUES
    (1, '2025-12-01', 1, N'Đi làm đúng giờ'),
    (1, '2025-12-01', 2, N'Tăng ca chiều'),
    (2, '2025-12-01', 1, N'Đi trễ 10 phút'),
    (3, '2025-12-01', 2, N'Ca chiều chuẩn'),

    (1, '2025-12-02', 1, N'Đi làm đúng giờ'),
    (2, '2025-12-02', 1, N'Nghỉ phép có lý do'),
    (3, '2025-12-02', 2, N'Ca chiều'),

    (1, '2025-12-03', 2, N'Ca chiều'),
    (2, '2025-12-03', 1, N'Đi làm đúng giờ'),
    (3, '2025-12-03', 3, N'Làm thêm ca tối');

------------------------------------------------------------
--  8. BẢNG LƯƠNG (BangLuongs)
------------------------------------------------------------
INSERT INTO BangLuongs
    (MaNhanVien, Nam, Thang, SoNgayLamViec, MucLuongTheoNgay, TongLuong)
VALUES
    (1, 2025, 11, 22, 550000, 22 * 550000),
    (2, 2025, 11, 20, 500000, 20 * 500000),
    (3, 2025, 11, 24, 700000, 24 * 700000),
    (4, 2025, 11, 18, 450000, 18 * 450000);

------------------------------------------------------------
--  9. EMAIL (Emails)
------------------------------------------------------------
INSERT INTO Emails 
    (MaNhanVien, EmailNhan, TieuDe, NoiDung, ThoiDiemGui)
VALUES
    (1, 'a.nv@example.com', N'Thông báo lịch làm việc',
     N'Lịch làm việc tuần này đã được cập nhật, vui lòng kiểm tra trên ứng dụng.',
     GETDATE()),

    (2, 'b.tt@example.com', N'Cảnh báo đi trễ',
     N'Bạn đã đi trễ 3 lần trong tháng, vui lòng chú ý giờ giấc làm việc.',
     DATEADD(MINUTE, -30, GETDATE())),

    (3, 'c.lv@example.com', N'Thông báo lương tháng 11',
     N'Lương tháng 11 đã được duyệt, vui lòng xem chi tiết trong mục Bảng lương.',
     DATEADD(HOUR, -5, GETDATE()));

------------------------------------------------------------
-- 10. NHẬT KÝ KIỂM TRA (NhatKyKiemTras)
--     Dùng AdminID = 1..3
------------------------------------------------------------
INSERT INTO NhatKyKiemTras (AdminID, HanhDong, ThoiDiemTao)
VALUES
    (1, N'Tạo dữ liệu mẫu: VaiTros & Admins',       GETDATE()),
    (1, N'Tạo dữ liệu mẫu: PhongBans & NhanViens',  GETDATE()),
    (2, N'Cập nhật lịch làm việc cho nhân viên',    GETDATE()),
    (3, N'Duyệt bảng lương tháng 11/2025',          GETDATE());

------------------------------------------------------------
--  DONE - ACCOUNT TEST API
--  username: admin      | password: admin@123
--  username: hr01       | password: admin@123
--  username: manager01  | password: admin@123
------------------------------------------------------------

---------------------------------------------------
-- 2. TẠO BẢNG ĐƠN XIN NGHỈ PHÉP
---------------------------------------------------
IF OBJECT_ID('dbo.DonXinNghiPheps', 'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[DonXinNghiPheps]
    (
        [MaDon]        INT IDENTITY(1,1) NOT NULL,   -- Khóa chính tự tăng
        [MaNhanVien]   INT NOT NULL,                 -- FK tới NhanViens.MaNhanVien
        [NgayBatDau]   DATE NOT NULL,
        [NgayKetThuc]  DATE NOT NULL,
        [LyDo]         NVARCHAR(500) NOT NULL,
        [TrangThai]    NVARCHAR(20) NOT NULL 
            CONSTRAINT [DF_DonXinNghiPheps_TrangThai] DEFAULT (N'ChoDuyet'),
        [NgayTao]      DATETIME2 NOT NULL 
            CONSTRAINT [DF_DonXinNghiPheps_NgayTao] DEFAULT (SYSUTCDATETIME()),
        [AdminDuyetId] INT NULL,                     -- FK tới Admins.AdminID (có thể null)

        CONSTRAINT [PK_DonXinNghiPheps] PRIMARY KEY CLUSTERED ([MaDon] ASC)
    );
END
GO

---------------------------------------------------
-- 3. KHÓA NGOẠI: ĐƠN NGHỈ PHÉP – NHÂN VIÊN
--    ON DELETE CASCADE: xóa nhân viên sẽ xóa các đơn
---------------------------------------------------
IF NOT EXISTS (
    SELECT 1 FROM sys.foreign_keys 
    WHERE name = 'FK_DonXinNghiPheps_NhanViens'
)
BEGIN
    ALTER TABLE [dbo].[DonXinNghiPheps]  WITH CHECK 
    ADD CONSTRAINT [FK_DonXinNghiPheps_NhanViens]
        FOREIGN KEY([MaNhanVien])
        REFERENCES [dbo].[NhanViens] ([MaNhanVien])
        ON DELETE CASCADE;

    ALTER TABLE [dbo].[DonXinNghiPheps] CHECK CONSTRAINT [FK_DonXinNghiPheps_NhanViens];
END
GO

---------------------------------------------------
-- 4. KHÓA NGOẠI: ĐƠN NGHỈ PHÉP – ADMIN DUYỆT
--    ON DELETE SET NULL: xóa admin thì AdminDuyetId = NULL
---------------------------------------------------
IF NOT EXISTS (
    SELECT 1 FROM sys.foreign_keys 
    WHERE name = 'FK_DonXinNghiPheps_Admins'
)
BEGIN
    ALTER TABLE [dbo].[DonXinNghiPheps]  WITH CHECK 
    ADD CONSTRAINT [FK_DonXinNghiPheps_Admins]
        FOREIGN KEY([AdminDuyetId])
        REFERENCES [dbo].[Admins] ([AdminID])
        ON DELETE SET NULL;

    ALTER TABLE [dbo].[DonXinNghiPheps] CHECK CONSTRAINT [FK_DonXinNghiPheps_Admins];
END
GO

---------------------------------------------------
-- 5. THÊM DỮ LIỆU MẪU ĐỂ TEST
-- Giả sử trong bảng NhanViens đã có nhân viên:
--  MaNhanVien = 1, 2
-- Và AdminID = 1 tồn tại trong bảng Admins
---------------------------------------------------

-- Xóa dữ liệu cũ (nếu muốn reset)
-- DELETE FROM [dbo].[DonXinNghiPheps];
-- DBCC CHECKIDENT ('dbo.DonXinNghiPheps', RESEED, 0);

-- 3 đơn đã được duyệt trong cùng 1 tháng cho nhân viên 1 (tháng 12/2025)
INSERT INTO [dbo].[DonXinNghiPheps]
    ([MaNhanVien], [NgayBatDau], [NgayKetThuc], [LyDo], [TrangThai], [NgayTao], [AdminDuyetId])
VALUES
    (1, '2025-12-01', '2025-12-01', N'Nghỉ ốm',           N'DaDuyet', SYSUTCDATETIME(), 1),
    (1, '2025-12-10', '2025-12-11', N'Nghỉ phép năm',     N'DaDuyet', SYSUTCDATETIME(), 1),
    (1, '2025-12-20', '2025-12-20', N'Việc gia đình gấp', N'DaDuyet', SYSUTCDATETIME(), 1);

-- 1 đơn đang chờ duyệt cho nhân viên 1 (tháng 12/2025)
INSERT INTO [dbo].[DonXinNghiPheps]
    ([MaNhanVien], [NgayBatDau], [NgayKetThuc], [LyDo], [TrangThai])
VALUES
    (1, '2025-12-25', '2025-12-25', N'Xin nghỉ đi khám bệnh', N'ChoDuyet');

-- 1 đơn của nhân viên 2 để test bình thường
INSERT INTO [dbo].[DonXinNghiPheps]
    ([MaNhanVien], [NgayBatDau], [NgayKetThuc], [LyDo], [TrangThai])
VALUES
    (2, '2025-12-05', '2025-12-05', N'Nghỉ phép việc cá nhân', N'ChoDuyet');
GO