-- Chỉ chạy trên CSDL demo cục bộ sau khi chạy QuanLyMuaHangHollyWood.sql.
-- Tạo một lần. Không mở quyền truy cập CSDL demo ra Internet.
-- Không chụp hoặc đăng kết quả chứa mật khẩu lên GitHub.
USE QuanLyMuaHangHollyWood;
GO
SET NOCOUNT ON;
SET XACT_ABORT ON;

DECLARE @Map TABLE (MaNV CHAR(10) PRIMARY KEY, MaVaiTro CHAR(5) NOT NULL);
INSERT INTO @Map (MaNV, MaVaiTro) VALUES
    ('NV001', 'VT001'),
    ('NV002', 'VT001'),
    ('NV003', 'VT001'),
    ('NV004', 'VT001'),
    ('NV005', 'VT001'),
    ('NV006', 'VT001'),
    ('NV007', 'VT001'),
    ('NV008', 'VT001'),
    ('NV009', 'VT004'),
    ('NV010', 'VT004'),
    ('NV011', 'VT004'),
    ('NV012', 'VT004'),
    ('NV013', 'VT004'),
    ('NV014', 'VT005'),
    ('NV015', 'VT005'),
    ('NV016', 'VT005'),
    ('NV017', 'VT005'),
    ('NV018', 'VT005'),
    ('NV019', 'VT006'),
    ('NV020', 'VT006'),
    ('NV021', 'VT006'),
    ('NV022', 'VT006'),
    ('NV023', 'VT002'),
    ('NV024', 'VT003'),
    ('NV025', 'VT007'),
    ('NV026', 'VT007'),
    ('NV027', 'VT007'),
    ('NV029', 'VT008'),
    ('NV030', 'VT008');

DECLARE @Credentials TABLE (
    MaNV CHAR(10) PRIMARY KEY,
    MaVaiTro CHAR(5) NOT NULL,
    TenDangNhap VARCHAR(50) NOT NULL,
    MatKhauTam VARCHAR(64) NOT NULL
);

BEGIN TRY
    BEGIN TRANSACTION;

    IF DB_NAME() <> N'QuanLyMuaHangHollyWood'
        THROW 51004, N'Không đúng cơ sở dữ liệu demo.', 1;

    IF OBJECT_ID(N'dbo.TAIKHOAN', N'U') IS NULL
        THROW 51000, N'Chưa cài cấu trúc cơ sở dữ liệu demo.', 1;

    IF EXISTS (SELECT 1 FROM dbo.TAIKHOAN)
        THROW 51001, N'Đã có tài khoản. Script chỉ dành cho CSDL demo chưa có tài khoản.', 1;

    IF (SELECT COUNT(*) FROM @Map m
        JOIN dbo.NHANVIEN n ON n.MaNV=m.MaNV
        JOIN dbo.VAITRO v ON v.MaVaiTro=m.MaVaiTro
        WHERE n.TrangThai=N'Đang làm việc') <> 29
        THROW 51002, N'Danh mục nhân viên/vai trò chưa khớp dữ liệu demo gốc.', 1;

    DECLARE @Employee CHAR(10), @Role CHAR(5), @Password VARCHAR(64);
    DECLARE DemoAccountCursor CURSOR LOCAL FAST_FORWARD FOR
        SELECT MaNV, MaVaiTro FROM @Map ORDER BY MaNV;
    OPEN DemoAccountCursor;
    FETCH NEXT FROM DemoAccountCursor INTO @Employee, @Role;
    WHILE @@FETCH_STATUS=0
    BEGIN
        SET @Password = 'Aa7!' + CONVERT(VARCHAR(32), CRYPT_GEN_RANDOM(16), 2);
        INSERT INTO @Credentials(MaNV, MaVaiTro, TenDangNhap, MatKhauTam)
        VALUES(@Employee, @Role, 'demo_' + LOWER(RTRIM(@Employee)), @Password);
        FETCH NEXT FROM DemoAccountCursor INTO @Employee, @Role;
    END
    CLOSE DemoAccountCursor;
    DEALLOCATE DemoAccountCursor;

    -- Giữ tương thích định dạng hash tạm của bản gốc.
    -- Ứng dụng yêu cầu đổi mật khẩu và lưu hash PBKDF2 khi đăng nhập lần đầu.
    INSERT INTO dbo.TAIKHOAN
        (TenDangNhap, MatKhau, BatBuocDoiMatKhau, TrangThai, MaNV, MaVaiTro)
    SELECT TenDangNhap, CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', MatKhauTam), 2),
           1, N'Hoạt động', MaNV, MaVaiTro
    FROM @Credentials;

    IF (SELECT COUNT(*) FROM dbo.TAIKHOAN) <> 29
        THROW 51003, N'Tạo tài khoản demo chưa hoàn tất.', 1;

    COMMIT TRANSACTION;

    -- Chỉ dùng kết quả này trên máy cá nhân. Sau khi đăng nhập, đổi mật khẩu.
    SELECT c.TenDangNhap, v.TenVaiTro, c.MatKhauTam
    FROM @Credentials c
    JOIN dbo.VAITRO v ON c.MaVaiTro=v.MaVaiTro
    ORDER BY c.MaVaiTro, c.TenDangNhap;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO
