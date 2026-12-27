-- PORTFOLIO: dữ liệu nghiệp vụ do sinh viên tự tạo để minh họa.
-- Cài trên SQL Server LOCAL/TEST với cơ sở dữ liệu mới, trống.
-- Không chứa tài khoản hoặc mật khẩu cố định. Chạy 02_CreateDemoAccounts.sql sau khi cài đặt.

-- I. TẠO DATABASE
SET NOEXEC OFF;
GO
USE master;
GO
IF DB_ID(N'QuanLyMuaHangHollyWood') IS NULL
    CREATE DATABASE QuanLyMuaHangHollyWood;
GO

USE QuanLyMuaHangHollyWood;
GO

SET NOCOUNT ON;
SET DATEFORMAT ymd;
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET ARITHABORT ON;
SET NUMERIC_ROUNDABORT OFF;

-- Chỉ cài vào cơ sở dữ liệu trống, không xóa dữ liệu cũ.
IF DB_NAME() <> N'QuanLyMuaHangHollyWood'
   OR SCHEMA_NAME() <> N'dbo'
   OR @@TRANCOUNT <> 0
   OR EXISTS (SELECT 1 FROM sys.tables WHERE is_ms_shipped = 0)
BEGIN
    RAISERROR(N'Không thể cài mới: kiểm tra tên database, schema dbo, transaction và database phải trống.', 16, 1);
    SET NOEXEC ON;
END;
GO

BEGIN TRY
    BEGIN TRANSACTION;

-- ============================================================
-- II. TẠO BẢNG 
-- ============================================================

-- 01. NHÀ CUNG CẤP
CREATE TABLE dbo.NHACUNGCAP (
    MaNCC CHAR(10) NOT NULL,
    TenNCC NVARCHAR(100) NOT NULL,
    MaSoThue VARCHAR(20) NOT NULL,
    DiaChi NVARCHAR(255) NOT NULL,
    DienThoai VARCHAR(15) NOT NULL,
    Email VARCHAR(254) NULL,
    SoNgayThanhToanMacDinh INT NOT NULL CONSTRAINT DF_NHACUNGCAP_SoNgayThanhToan DEFAULT(30),
    TrangThai NVARCHAR(30) NOT NULL CONSTRAINT DF_NHACUNGCAP_TrangThai DEFAULT(N'Đang hợp tác'),

    CONSTRAINT PK_NHACUNGCAP PRIMARY KEY (MaNCC),
    CONSTRAINT UQ_NHACUNGCAP_MaSoThue UNIQUE (MaSoThue)
);

-- 02. NGUYÊN VẬT LIỆU
CREATE TABLE dbo.NGUYENVATLIEU (
    MaNVL CHAR(10) NOT NULL,
    TenNVL NVARCHAR(100) NOT NULL,
    QuyCach NVARCHAR(200) NOT NULL,
    DonViTinh NVARCHAR(20) NOT NULL,
    NhomVatTu NVARCHAR(50) NULL,
    YeuCauXacNhanMau BIT NOT NULL CONSTRAINT DF_NGUYENVATLIEU_YeuCauXacNhanMau DEFAULT(0),
    TrangThai NVARCHAR(30) NOT NULL CONSTRAINT DF_NGUYENVATLIEU_TrangThai DEFAULT(N'Đang sử dụng'),
    GhiChu NVARCHAR(200) NULL,

    CONSTRAINT PK_NGUYENVATLIEU PRIMARY KEY (MaNVL)
);

-- 03. SẢN PHẨM
CREATE TABLE dbo.SANPHAM (
    MaSP CHAR(10) NOT NULL,
    TenSP NVARCHAR(100) NOT NULL,
    QuyCach NVARCHAR(200) NOT NULL,
    DonViTinh NVARCHAR(20) NOT NULL,

    CONSTRAINT PK_SANPHAM PRIMARY KEY (MaSP)
);

-- 04. NHÂN VIÊN
CREATE TABLE dbo.NHANVIEN (
    MaNV CHAR(10) NOT NULL,
    HoTen NVARCHAR(100) NOT NULL,
    BoPhan NVARCHAR(60) NOT NULL,
    ChucVu NVARCHAR(60) NOT NULL,
    Email VARCHAR(254) NULL,
    TrangThai NVARCHAR(30) NOT NULL CONSTRAINT DF_NHANVIEN_TrangThai DEFAULT(N'Đang làm việc'),

    CONSTRAINT PK_NHANVIEN PRIMARY KEY (MaNV)
);

-- 05. KHÁCH HÀNG
CREATE TABLE dbo.KHACHHANG (
    MaKH CHAR(10) NOT NULL,
    TenKH NVARCHAR(150) NOT NULL,
    NguoiLienHe NVARCHAR(100) NULL,
    DienThoai VARCHAR(15) NULL,
    Email VARCHAR(254) NULL,
    DiaChi NVARCHAR(255) NULL,
    TrangThai NVARCHAR(30) NOT NULL CONSTRAINT DF_KHACHHANG_TrangThai DEFAULT(N'Đang hoạt động'),

    CONSTRAINT PK_KHACHHANG PRIMARY KEY (MaKH)
);

-- 06. ĐƠN HÀNG KHÁCH
CREATE TABLE dbo.DONHANGKHACH (
    MaDHK CHAR(10) NOT NULL,
    NgayTiepNhan DATE NOT NULL,
    NgayGiaoYeuCau DATE NOT NULL,
    GhiChu NVARCHAR(200) NULL,
    MaKH CHAR(10) NOT NULL,

    CONSTRAINT PK_DONHANGKHACH PRIMARY KEY (MaDHK),
    CONSTRAINT FK_DONHANGKHACH_KHACHHANG FOREIGN KEY (MaKH) REFERENCES dbo.KHACHHANG(MaKH)
);

-- 07. BIỂU CHI TIẾT NGUYÊN VẬT LIỆU (BOM)
CREATE TABLE dbo.DINHMUCNGUYENVATLIEU (
    MaDinhMuc CHAR(10) NOT NULL,
    PhienBan INT NOT NULL,
    NgayLap DATE NOT NULL,
    TrangThai NVARCHAR(30) NOT NULL,
    GhiChu NVARCHAR(200) NULL,
    MaSP CHAR(10) NOT NULL,

    CONSTRAINT PK_DINHMUCNGUYENVATLIEU PRIMARY KEY (MaDinhMuc),
    CONSTRAINT UQ_DINHMUCNGUYENVATLIEU UNIQUE (MaSP, PhienBan),
    CONSTRAINT FK_DINHMUCNGUYENVATLIEU_SANPHAM FOREIGN KEY (MaSP) REFERENCES dbo.SANPHAM(MaSP)
);

-- 08. NHU CẦU MUA
CREATE TABLE dbo.NHUCAUMUA (
    MaNhuCau CHAR(10) NOT NULL,
    NgayLap DATE NOT NULL,
    TrangThai NVARCHAR(30) NOT NULL,
    GhiChu NVARCHAR(200) NULL,
    MaDHK CHAR(10) NOT NULL,
    MaNV CHAR(10) NOT NULL,

    CONSTRAINT PK_NHUCAUMUA PRIMARY KEY (MaNhuCau),
    CONSTRAINT FK_NHUCAUMUA_DONHANGKHACH FOREIGN KEY (MaDHK) REFERENCES dbo.DONHANGKHACH(MaDHK),
    CONSTRAINT FK_NHUCAUMUA_NHANVIEN FOREIGN KEY (MaNV) REFERENCES dbo.NHANVIEN(MaNV)
);

-- 09. CHI TIẾT ĐƠN HÀNG KHÁCH
CREATE TABLE dbo.CHITIETDONHANGKHACH (
    MaDHK CHAR(10) NOT NULL,
    MaSP CHAR(10) NOT NULL,
    SoLuongDat DECIMAL(18,2) NOT NULL,

    CONSTRAINT PK_CHITIETDONHANGKHACH PRIMARY KEY (MaDHK, MaSP),
    CONSTRAINT FK_CTDHK_DONHANGKHACH FOREIGN KEY (MaDHK) REFERENCES dbo.DONHANGKHACH(MaDHK),
    CONSTRAINT FK_CTDHK_SANPHAM FOREIGN KEY (MaSP) REFERENCES dbo.SANPHAM(MaSP)
);

-- 10. CHI TIẾT BOM
CREATE TABLE dbo.CHITIETDINHMUC (
    MaDinhMuc CHAR(10) NOT NULL,
    MaNVL CHAR(10) NOT NULL,
    SoLuongSuDung DECIMAL(18,2) NOT NULL,

    CONSTRAINT PK_CHITIETDINHMUC PRIMARY KEY (MaDinhMuc, MaNVL),
    CONSTRAINT FK_CTBIEUNVL_BIEU FOREIGN KEY (MaDinhMuc) REFERENCES dbo.DINHMUCNGUYENVATLIEU(MaDinhMuc),
    CONSTRAINT FK_CTBIEUNVL_NVL FOREIGN KEY (MaNVL) REFERENCES dbo.NGUYENVATLIEU(MaNVL)
);

-- 11. BIỂU DÙNG ĐỂ LẬP NHU CẦU
CREATE TABLE dbo.NHUCAUDINHMUC (
    MaNhuCau CHAR(10) NOT NULL,
    MaDinhMuc CHAR(10) NOT NULL,

    CONSTRAINT PK_NHUCAUDINHMUC PRIMARY KEY (MaNhuCau, MaDinhMuc),
    CONSTRAINT FK_NHUCAUDINHMUC_NHUCAUMUA FOREIGN KEY (MaNhuCau) REFERENCES dbo.NHUCAUMUA(MaNhuCau),
    CONSTRAINT FK_NHUCAUDINHMUC_BIEU FOREIGN KEY (MaDinhMuc) REFERENCES dbo.DINHMUCNGUYENVATLIEU(MaDinhMuc)
);

-- 12. CHI TIẾT NHU CẦU MUA
CREATE TABLE dbo.CHITIETNHUCAUMUA (
    MaNhuCau CHAR(10) NOT NULL,
    MaNVL CHAR(10) NOT NULL,
    SoLuongTheoNhuCau DECIMAL(18,2) NOT NULL,
    SoLuongDuSuDung DECIMAL(18,2) NOT NULL CONSTRAINT DF_CTNC_SoLuongDu DEFAULT (0),
    SoLuongCanMua DECIMAL(18,2) NOT NULL,

    CONSTRAINT PK_CHITIETNHUCAUMUA PRIMARY KEY (MaNhuCau, MaNVL),
    CONSTRAINT FK_CTNC_NHUCAUMUA FOREIGN KEY (MaNhuCau) REFERENCES dbo.NHUCAUMUA(MaNhuCau),
    CONSTRAINT FK_CTNC_NVL FOREIGN KEY (MaNVL) REFERENCES dbo.NGUYENVATLIEU(MaNVL)
);

-- 13. YÊU CẦU MẪU
CREATE TABLE dbo.YEUCAUMAU (
    MaYeuCauMau CHAR(10) NOT NULL,
    NgayYeuCau DATE NOT NULL,
    YeuCauMau NVARCHAR(250) NOT NULL,
    TrangThai NVARCHAR(30) NOT NULL,
    MaNCC CHAR(10) NOT NULL,
    MaNVL CHAR(10) NOT NULL,
    MaNV CHAR(10) NOT NULL,

    CONSTRAINT PK_YEUCAUMAU PRIMARY KEY (MaYeuCauMau),
    CONSTRAINT FK_YEUCAUMAU_NCC FOREIGN KEY (MaNCC) REFERENCES dbo.NHACUNGCAP(MaNCC),
    CONSTRAINT FK_YEUCAUMAU_NVL FOREIGN KEY (MaNVL) REFERENCES dbo.NGUYENVATLIEU(MaNVL),
    CONSTRAINT FK_YEUCAUMAU_NHANVIEN FOREIGN KEY (MaNV) REFERENCES dbo.NHANVIEN(MaNV)
);

-- 14. MẪU NGUYÊN VẬT LIỆU
CREATE TABLE dbo.MAUNGUYENVATLIEU (
    MaMau CHAR(10) NOT NULL,
    LanGuiMau INT NOT NULL,
    NgayNhanMau DATE NOT NULL,
    NgayXacNhan DATE NULL,
    KetQuaXacNhan NVARCHAR(30) NULL,
    NoiDungPhanHoi NVARCHAR(250) NULL,
    MaYeuCauMau CHAR(10) NOT NULL,
    MaNV CHAR(10) NULL,

    CONSTRAINT PK_MAUNGUYENVATLIEU PRIMARY KEY (MaMau),
    CONSTRAINT UQ_MAUNGUYENVATLIEU UNIQUE (MaYeuCauMau, LanGuiMau),
    CONSTRAINT FK_MAUNGUYENVATLIEU_YEUCAUMAU FOREIGN KEY (MaYeuCauMau) REFERENCES dbo.YEUCAUMAU(MaYeuCauMau),
    CONSTRAINT FK_MAUNGUYENVATLIEU_NHANVIEN FOREIGN KEY (MaNV) REFERENCES dbo.NHANVIEN(MaNV)
);

-- 15. BÁO GIÁ NHÀ CUNG CẤP
CREATE TABLE dbo.BAOGIANHACUNGCAP (
    MaGiaMua CHAR(10) NOT NULL,
    DonGia DECIMAL(18,0) NOT NULL,
    NgayApDung DATE NOT NULL,
    NgayKetThuc DATE NULL,
    GhiChu NVARCHAR(200) NULL,
    MaNCC CHAR(10) NOT NULL,
    MaNVL CHAR(10) NOT NULL,

    CONSTRAINT PK_BAOGIANHACUNGCAP PRIMARY KEY (MaGiaMua),
    CONSTRAINT UQ_BAOGIANHACUNGCAP UNIQUE (MaNCC, MaNVL, NgayApDung),
    CONSTRAINT FK_BAOGIANHACUNGCAP_NCC FOREIGN KEY (MaNCC) REFERENCES dbo.NHACUNGCAP(MaNCC),
    CONSTRAINT FK_BAOGIANHACUNGCAP_NVL FOREIGN KEY (MaNVL) REFERENCES dbo.NGUYENVATLIEU(MaNVL)
);

-- 16. HỢP ĐỒNG MUA
CREATE TABLE dbo.HOPDONGMUA (
    MaHopDong CHAR(10) NOT NULL,
    SoHopDong NVARCHAR(50) NOT NULL,
    LoaiHopDong NVARCHAR(50) NOT NULL,
    NgayKy DATE NOT NULL,
    NgayHieuLuc DATE NOT NULL,
    NgayHetHan DATE NULL,
    DieuKhoanGiaoHang NVARCHAR(250) NULL,
    SoNgayThanhToan INT NOT NULL,
    MaNCC CHAR(10) NOT NULL,

    CONSTRAINT PK_HOPDONGMUA PRIMARY KEY (MaHopDong),
    CONSTRAINT UQ_HOPDONGMUA_SoHopDong UNIQUE (SoHopDong),
    CONSTRAINT FK_HOPDONGMUA_NCC FOREIGN KEY (MaNCC) REFERENCES dbo.NHACUNGCAP(MaNCC)
);

-- 17. ĐƠN ĐẶT MUA
CREATE TABLE dbo.DONDATMUA (
    MaDonDatMua CHAR(10) NOT NULL,
    NgayLap DATE NOT NULL,
    NgayGiaoYeuCau DATE NOT NULL,
    LanTrinh INT NOT NULL CONSTRAINT DF_DONDATMUA_LanTrinh DEFAULT (0),
    NgayGuiNCC DATE NULL,
    TrangThai NVARCHAR(30) NOT NULL,
    GhiChu NVARCHAR(200) NULL,
    MaHopDong CHAR(10) NOT NULL,
    MaNV CHAR(10) NOT NULL,

    CONSTRAINT PK_DONDATMUA PRIMARY KEY (MaDonDatMua),
    CONSTRAINT FK_DONDATMUA_HOPDONG FOREIGN KEY (MaHopDong) REFERENCES dbo.HOPDONGMUA(MaHopDong),
    CONSTRAINT FK_DONDATMUA_NHANVIEN FOREIGN KEY (MaNV) REFERENCES dbo.NHANVIEN(MaNV)
);

-- 18. CHI TIẾT ĐƠN ĐẶT MUA
CREATE TABLE dbo.CHITIETDONDATMUA (
    MaDonDatMua CHAR(10) NOT NULL,
    MaNVL CHAR(10) NOT NULL,
    SoLuongDatMua DECIMAL(18,2) NOT NULL,
    DonGiaDatMua DECIMAL(18,0) NOT NULL,
    MaNhuCau CHAR(10) NOT NULL,

    CONSTRAINT FK_CTDONDATMUA_CTNC FOREIGN KEY (MaNhuCau, MaNVL) REFERENCES dbo.CHITIETNHUCAUMUA(MaNhuCau, MaNVL),
    CONSTRAINT PK_CHITIETDONDATMUA PRIMARY KEY (MaDonDatMua, MaNVL),
    CONSTRAINT FK_CTDONDATMUA_DON FOREIGN KEY (MaDonDatMua) REFERENCES dbo.DONDATMUA(MaDonDatMua),
    CONSTRAINT FK_CTDONDATMUA_NVL FOREIGN KEY (MaNVL) REFERENCES dbo.NGUYENVATLIEU(MaNVL)
);

-- 19. PHÊ DUYỆT ĐƠN MUA
CREATE TABLE dbo.LICHSUPHEDUYETDONMUA (
    MaLanDuyet CHAR(10) NOT NULL,
    LanTrinh INT NOT NULL,
    CapDuyet TINYINT NOT NULL,
    ThoiDiemXuLy DATETIME2(0) NOT NULL,
    KetQua NVARCHAR(30) NOT NULL,
    LyDo NVARCHAR(200) NULL,
    MaDonDatMua CHAR(10) NOT NULL,
    MaNV CHAR(10) NOT NULL,

    CONSTRAINT PK_LICHSUPHEDUYETDONMUA PRIMARY KEY (MaLanDuyet),
    CONSTRAINT UQ_LICHSUPHEDUYETDONMUA UNIQUE (MaDonDatMua, LanTrinh, CapDuyet),
    CONSTRAINT FK_LICHSUPHEDUYETDONMUA_DON FOREIGN KEY (MaDonDatMua) REFERENCES dbo.DONDATMUA(MaDonDatMua),
    CONSTRAINT FK_LICHSUPHEDUYETDONMUA_NHANVIEN FOREIGN KEY (MaNV) REFERENCES dbo.NHANVIEN(MaNV)
);

-- 20. ĐỢT GIAO HÀNG
CREATE TABLE dbo.DOTGIAOHANG (
    MaDotGiao CHAR(10) NOT NULL,
    NgayGiao DATE NOT NULL,
    SoPhieuGiaoHang NVARCHAR(50) NOT NULL,
    GhiChu NVARCHAR(200) NULL,
    MaDonDatMua CHAR(10) NOT NULL,

    CONSTRAINT PK_DOTGIAOHANG PRIMARY KEY (MaDotGiao),
    CONSTRAINT FK_DOTGIAOHANG_DON FOREIGN KEY (MaDonDatMua) REFERENCES dbo.DONDATMUA(MaDonDatMua)
);

-- 21. CHI TIẾT GIAO HÀNG
CREATE TABLE dbo.CHITIETGIAOHANG (
    MaDotGiao CHAR(10) NOT NULL,
    MaNVL CHAR(10) NOT NULL,
    SoLuongGiao DECIMAL(18,2) NOT NULL,
    SoLuongBu DECIMAL(18,2) NULL,
    MaPhieuTra CHAR(10) NULL,
    MaKiemTra CHAR(10) NULL,
    CONSTRAINT PK_CHITIETGIAOHANG PRIMARY KEY (MaDotGiao, MaNVL),
    CONSTRAINT FK_CTGIAOHANG_DOTGIAO FOREIGN KEY (MaDotGiao) REFERENCES dbo.DOTGIAOHANG(MaDotGiao),
    CONSTRAINT FK_CTGIAOHANG_NVL FOREIGN KEY (MaNVL) REFERENCES dbo.NGUYENVATLIEU(MaNVL)
);

-- 22. KIỂM TRA CHẤT LƯỢNG
CREATE TABLE dbo.KIEMTRACHATLUONG (
    MaKiemTra CHAR(10) NOT NULL,
    NgayKiemTra DATE NOT NULL,
    SoPhieuKhongDat NVARCHAR(50) NULL,
    GhiChu NVARCHAR(200) NULL,
    MaDotGiao CHAR(10) NOT NULL,
    MaNV CHAR(10) NOT NULL,

    CONSTRAINT PK_KIEMTRACHATLUONG PRIMARY KEY (MaKiemTra),
    CONSTRAINT FK_KIEMTRACHATLUONG_DOTGIAO FOREIGN KEY (MaDotGiao) REFERENCES dbo.DOTGIAOHANG(MaDotGiao),
    CONSTRAINT FK_KIEMTRACHATLUONG_NHANVIEN FOREIGN KEY (MaNV) REFERENCES dbo.NHANVIEN(MaNV)
);

-- 23. CHI TIẾT KIỂM TRA
CREATE TABLE dbo.CHITIETKIEMTRACHATLUONG (
    MaKiemTra CHAR(10) NOT NULL,
    MaNVL CHAR(10) NOT NULL,
    SoLuongDat DECIMAL(18,2) NOT NULL,
    SoLuongKhongDat DECIMAL(18,2) NOT NULL,
    LyDoKhongDat NVARCHAR(200) NULL,

    CONSTRAINT PK_CHITIETKIEMTRACHATLUONG PRIMARY KEY (MaKiemTra, MaNVL),
    CONSTRAINT FK_CTKIEMTRA_KIEMTRA FOREIGN KEY (MaKiemTra) REFERENCES dbo.KIEMTRACHATLUONG(MaKiemTra),
    CONSTRAINT FK_CTKIEMTRA_NVL FOREIGN KEY (MaNVL) REFERENCES dbo.NGUYENVATLIEU(MaNVL)
);

-- 24. PHIẾU NHẬP KHO
CREATE TABLE dbo.PHIEUNHAPKHO (
    MaPhieuNhap CHAR(10) NOT NULL,
    NgayNhap DATE NOT NULL,
    GhiChu NVARCHAR(200) NULL,
    MaNV CHAR(10) NOT NULL,

    CONSTRAINT PK_PHIEUNHAPKHO PRIMARY KEY (MaPhieuNhap),
    CONSTRAINT FK_PHIEUNHAPKHO_NHANVIEN FOREIGN KEY (MaNV) REFERENCES dbo.NHANVIEN(MaNV)
);

-- 25. CHI TIẾT PHIẾU NHẬP
CREATE TABLE dbo.CHITIETPHIEUNHAPKHO (
    MaPhieuNhap CHAR(10) NOT NULL,
    MaKiemTra CHAR(10) NOT NULL,
    MaNVL CHAR(10) NOT NULL,
    SoLuongNhap DECIMAL(18,2) NOT NULL,
    MaDongDoiChieu CHAR(10) NULL,

    CONSTRAINT PK_CHITIETPHIEUNHAPKHO PRIMARY KEY (MaPhieuNhap, MaKiemTra, MaNVL),
    CONSTRAINT FK_CTPHIEUNHAP_PHIEUNHAP FOREIGN KEY (MaPhieuNhap) REFERENCES dbo.PHIEUNHAPKHO(MaPhieuNhap),
    CONSTRAINT FK_CTPHIEUNHAP_CTKIEMTRA FOREIGN KEY (MaKiemTra, MaNVL)
        REFERENCES dbo.CHITIETKIEMTRACHATLUONG(MaKiemTra, MaNVL)
);

-- 26. PHIẾU TRẢ HÀNG
CREATE TABLE dbo.PHIEUTRAHANG (
    MaPhieuTra CHAR(10) NOT NULL,
    NgayTra DATE NOT NULL,
    LyDoTra NVARCHAR(200) NOT NULL,
    GhiChu NVARCHAR(200) NULL,
    MaNV CHAR(10) NOT NULL,

    CONSTRAINT PK_PHIEUTRAHANG PRIMARY KEY (MaPhieuTra),
    CONSTRAINT FK_PHIEUTRAHANG_NHANVIEN FOREIGN KEY (MaNV) REFERENCES dbo.NHANVIEN(MaNV)
);

-- 27. CHI TIẾT PHIẾU TRẢ
CREATE TABLE dbo.CHITIETPHIEUTRAHANG (
    MaPhieuTra CHAR(10) NOT NULL,
    MaKiemTra CHAR(10) NOT NULL,
    MaNVL CHAR(10) NOT NULL,
    SoLuongTra DECIMAL(18,2) NOT NULL,
    PhuongAnKhacPhuc NVARCHAR(100) NULL,

    CONSTRAINT PK_CHITIETPHIEUTRAHANG PRIMARY KEY (MaPhieuTra, MaKiemTra, MaNVL),
    CONSTRAINT FK_CTPHIEUTRA_PHIEUTRA FOREIGN KEY (MaPhieuTra) REFERENCES dbo.PHIEUTRAHANG(MaPhieuTra),
    CONSTRAINT FK_CTPHIEUTRA_CTKIEMTRA FOREIGN KEY (MaKiemTra, MaNVL)
        REFERENCES dbo.CHITIETKIEMTRACHATLUONG(MaKiemTra, MaNVL)
);

-- 28. ĐỐI CHIẾU CÔNG NỢ
CREATE TABLE dbo.DOICHIEUCONGNO (
    MaDoiChieu CHAR(10) NOT NULL,
    TuNgay DATE NOT NULL,
    DenNgay DATE NOT NULL,
    NgayThuMuaXacNhan DATE NULL,
    NgayHoanTatChot DATE NULL,
    TrangThai NVARCHAR(30) NOT NULL,
    GhiChu NVARCHAR(200) NULL,
    MaNCC CHAR(10) NOT NULL,
    MaNVLap CHAR(10) NOT NULL,
    MaNVRaSoat CHAR(10) NULL,

    CONSTRAINT PK_DOICHIEUCONGNO PRIMARY KEY (MaDoiChieu),
    CONSTRAINT UQ_DOICHIEUCONGNO_Ky UNIQUE (MaNCC, TuNgay, DenNgay),
    CONSTRAINT FK_DOICHIEUCONGNO_NCC FOREIGN KEY (MaNCC) REFERENCES dbo.NHACUNGCAP(MaNCC),
    CONSTRAINT FK_DOICHIEUCONGNO_NVLAP FOREIGN KEY (MaNVLap) REFERENCES dbo.NHANVIEN(MaNV),
    CONSTRAINT FK_DOICHIEUCONGNO_NVRASOAT FOREIGN KEY (MaNVRaSoat) REFERENCES dbo.NHANVIEN(MaNV)
);

-- 29. CHI TIẾT ĐỐI CHIẾU
CREATE TABLE dbo.CHITIETDOICHIEUCONGNO (
    MaDongDoiChieu CHAR(10) NOT NULL,
    SoDonDatMuaNCC NVARCHAR(50) NULL,
    MaHangNCC NVARCHAR(50) NULL,
    DienGiaiNCC NVARCHAR(200) NULL,
    SoLuongNCC DECIMAL(18,2) NOT NULL,
    DonGiaNCC DECIMAL(18,0) NOT NULL,
    ThanhTienNCC DECIMAL(18,0) NOT NULL,
    KetQuaDoiChieu NVARCHAR(50) NOT NULL,
    NoiDungXuLy NVARCHAR(250) NULL,
    MaDoiChieu CHAR(10) NOT NULL,

    CONSTRAINT PK_CHITIETDOICHIEUCONGNO PRIMARY KEY (MaDongDoiChieu),
    CONSTRAINT FK_CHITIETDOICHIEUCONGNO_DOICHIEU FOREIGN KEY (MaDoiChieu) REFERENCES dbo.DOICHIEUCONGNO(MaDoiChieu)
);

-- 30. HÓA ĐƠN NHÀ CUNG CẤP
CREATE TABLE dbo.HOADONNHACUNGCAP (
    MaHoaDon CHAR(10) NOT NULL,
    SoHoaDon VARCHAR(50) NOT NULL,
    KyHieu VARCHAR(50) NOT NULL,
    NgayHoaDon DATE NOT NULL,
    TienTruocThue DECIMAL(18,0) NOT NULL,
    TienThue DECIMAL(18,0) NOT NULL,
    TongThanhToan DECIMAL(18,0) NOT NULL,
    SoNgayThanhToan INT NOT NULL,
    HanThanhToan DATE NOT NULL,
    MaDoiChieu CHAR(10) NOT NULL,

    CONSTRAINT PK_HOADONNHACUNGCAP PRIMARY KEY (MaHoaDon),
    CONSTRAINT UQ_HOADONNHACUNGCAP UNIQUE (SoHoaDon, KyHieu),
    CONSTRAINT FK_HOADONNHACUNGCAP_DOICHIEU FOREIGN KEY (MaDoiChieu) REFERENCES dbo.DOICHIEUCONGNO(MaDoiChieu)
);

-- 31. THANH TOÁN HÓA ĐƠN
CREATE TABLE dbo.THANHTOANHOADON (
    MaThanhToan CHAR(10) NOT NULL,
    NgayThanhToan DATE NOT NULL,
    SoTien DECIMAL(18,0) NOT NULL,
    HinhThuc NVARCHAR(50) NOT NULL,
    SoChungTu NVARCHAR(100) NULL,
    GhiChu NVARCHAR(200) NULL,
    MaHoaDon CHAR(10) NOT NULL,
    MaNV CHAR(10) NOT NULL,

    CONSTRAINT PK_THANHTOANHOADON PRIMARY KEY (MaThanhToan),
    CONSTRAINT FK_THANHTOANHOADON_HOADON FOREIGN KEY (MaHoaDon) REFERENCES dbo.HOADONNHACUNGCAP(MaHoaDon),
    CONSTRAINT FK_THANHTOANHOADON_NHANVIEN FOREIGN KEY (MaNV) REFERENCES dbo.NHANVIEN(MaNV)
);

-- 32. VAI TRÒ
CREATE TABLE dbo.VAITRO (
    MaVaiTro CHAR(5) NOT NULL,
    TenVaiTro NVARCHAR(100) NOT NULL,
    MoTa NVARCHAR(200) NULL,

    CONSTRAINT PK_VAITRO PRIMARY KEY (MaVaiTro)
);

-- 33. TÀI KHOẢN
CREATE TABLE dbo.TAIKHOAN (
    TenDangNhap VARCHAR(50) NOT NULL,
    MatKhau VARCHAR(255) NOT NULL,
    BatBuocDoiMatKhau BIT NOT NULL CONSTRAINT DF_TAIKHOAN_DoiMatKhau DEFAULT(1),
    TrangThai NVARCHAR(30) NOT NULL,
    MaNV CHAR(10) NOT NULL,
    MaVaiTro CHAR(5) NOT NULL,

    CONSTRAINT PK_TAIKHOAN PRIMARY KEY (TenDangNhap),
    CONSTRAINT UQ_TAIKHOAN_MaNV UNIQUE (MaNV),
    CONSTRAINT FK_TAIKHOAN_NHANVIEN FOREIGN KEY (MaNV) REFERENCES dbo.NHANVIEN(MaNV),
    CONSTRAINT FK_TAIKHOAN_VAITRO FOREIGN KEY (MaVaiTro) REFERENCES dbo.VAITRO(MaVaiTro)
);

-- 34. NHẬT KÝ HỆ THỐNG
CREATE TABLE dbo.NHATKYHETHONG (
    MaNhatKy BIGINT IDENTITY(1,1) NOT NULL,
    ThoiGian DATETIME2(0) NOT NULL CONSTRAINT DF_NHATKYHETHONG_ThoiGian DEFAULT(SYSDATETIME()),
    NguoiDung NVARCHAR(50) NOT NULL,
    ThaoTac NVARCHAR(100) NOT NULL,
    DoiTuong NVARCHAR(100) NULL,
    ChiTiet NVARCHAR(1000) NULL,

    CONSTRAINT PK_NHATKYHETHONG PRIMARY KEY (MaNhatKy)
);

-- Quan hệ sau khi gộp: một dòng giao có tối đa một dòng trả gốc;
-- một dòng nhập thuộc tối đa một dòng đối chiếu, đối chiếu toàn bộ lượng nhập.
ALTER TABLE dbo.CHITIETGIAOHANG ADD CONSTRAINT FK_CTGIAOHANG_CTPHIEUTRA
    FOREIGN KEY (MaPhieuTra, MaKiemTra, MaNVL)
    REFERENCES dbo.CHITIETPHIEUTRAHANG(MaPhieuTra, MaKiemTra, MaNVL);
ALTER TABLE dbo.CHITIETPHIEUNHAPKHO ADD CONSTRAINT FK_CTPHIEUNHAP_DONGDOICHIEU
    FOREIGN KEY (MaDongDoiChieu) REFERENCES dbo.CHITIETDOICHIEUCONGNO(MaDongDoiChieu);


-- ============================================================
-- III. RÀNG BUỘC KIỂM TRA DỮ LIỆU (CHECK)
-- ============================================================
-- Khai báo riêng để dễ tra cứu; tất cả được kiểm tra trước khi nạp dữ liệu mẫu.

-- NHACUNGCAP
ALTER TABLE dbo.NHACUNGCAP WITH CHECK ADD
    CONSTRAINT CK_NHACUNGCAP_ThanhToan CHECK (SoNgayThanhToanMacDinh BETWEEN 0 AND 180);

ALTER TABLE dbo.NHACUNGCAP WITH CHECK ADD
    CONSTRAINT CK_NHACUNGCAP_MaSoThue_DinhDang CHECK (
        (LEN(MaSoThue + '#') - 1 = 10 AND MaSoThue COLLATE Latin1_General_100_BIN2 NOT LIKE '%[^0-9]%')
        OR (LEN(MaSoThue + '#') - 1 = 14 AND SUBSTRING(MaSoThue,11,1) = '-'
            AND LEFT(MaSoThue,10) COLLATE Latin1_General_100_BIN2 NOT LIKE '%[^0-9]%'
            AND RIGHT(MaSoThue,3) COLLATE Latin1_General_100_BIN2 NOT LIKE '%[^0-9]%')
    );

ALTER TABLE dbo.NHACUNGCAP WITH CHECK ADD
    CONSTRAINT CK_NHACUNGCAP_DienThoai CHECK (
            (LEN(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(DienThoai, ' ', ''), '.', ''), '(', ''), ')', ''), '-', '')) IN (10,11)
             AND LEFT(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(DienThoai, ' ', ''), '.', ''), '(', ''), ')', ''), '-', ''),1) = '0'
             AND REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(DienThoai, ' ', ''), '.', ''), '(', ''), ')', ''), '-', '') COLLATE Latin1_General_100_BIN2 NOT LIKE '%[^0-9]%')
            OR
            (LEN(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(DienThoai, ' ', ''), '.', ''), '(', ''), ')', ''), '-', '')) IN (12,13)
             AND LEFT(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(DienThoai, ' ', ''), '.', ''), '(', ''), ')', ''), '-', ''),3) = '+84'
             AND SUBSTRING(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(DienThoai, ' ', ''), '.', ''), '(', ''), ')', ''), '-', ''),4,20) COLLATE Latin1_General_100_BIN2 NOT LIKE '%[^0-9]%')
        );

ALTER TABLE dbo.NHACUNGCAP WITH CHECK ADD
    CONSTRAINT CK_NHACUNGCAP_Email CHECK (Email IS NULL OR (
        Email LIKE '%_@_%._%'
        AND LEN(Email) - LEN(REPLACE(Email, '@', '')) = 1
        AND Email NOT LIKE '% %'
        AND Email NOT LIKE '%' + CHAR(9) + '%'
        AND Email NOT LIKE '%' + CHAR(10) + '%'
        AND Email NOT LIKE '%' + CHAR(13) + '%'
        AND Email NOT LIKE '%..%'
        AND RIGHT(Email,1) <> '.'
    ));

ALTER TABLE dbo.NHACUNGCAP WITH CHECK ADD
    CONSTRAINT CK_NHACUNGCAP_TrangThai CHECK (TrangThai COLLATE Latin1_General_100_BIN2 IN (N'Đang hợp tác',N'Ngừng hợp tác'));

ALTER TABLE dbo.NHACUNGCAP WITH CHECK ADD
    CONSTRAINT CK_NHACUNGCAP_TenDiaChi CHECK (LEN(LTRIM(RTRIM(TenNCC))) > 0 AND LEN(LTRIM(RTRIM(DiaChi))) > 0);

-- NGUYENVATLIEU
ALTER TABLE dbo.NGUYENVATLIEU WITH CHECK ADD
    CONSTRAINT CK_NGUYENVATLIEU_TrangThai CHECK (TrangThai COLLATE Latin1_General_100_BIN2 IN (N'Đang sử dụng',N'Ngừng sử dụng'));

-- NHANVIEN
ALTER TABLE dbo.NHANVIEN WITH CHECK ADD
    CONSTRAINT CK_NHANVIEN_TrangThai CHECK (TrangThai COLLATE Latin1_General_100_BIN2 IN (N'Đang làm việc',N'Nghỉ việc'));

ALTER TABLE dbo.NHANVIEN WITH CHECK ADD
    CONSTRAINT CK_NHANVIEN_Email CHECK (Email IS NULL OR (
        Email LIKE '%_@_%._%'
        AND LEN(Email) - LEN(REPLACE(Email, '@', '')) = 1
        AND Email NOT LIKE '% %'
        AND Email NOT LIKE '%' + CHAR(9) + '%'
        AND Email NOT LIKE '%' + CHAR(10) + '%'
        AND Email NOT LIKE '%' + CHAR(13) + '%'
        AND Email NOT LIKE '%..%'
        AND RIGHT(Email,1) <> '.'
    ));

-- KHACHHANG
ALTER TABLE dbo.KHACHHANG WITH CHECK ADD
    CONSTRAINT CK_KHACHHANG_DienThoai CHECK (DienThoai IS NULL OR (
            (LEN(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(DienThoai, ' ', ''), '.', ''), '(', ''), ')', ''), '-', '')) IN (10,11)
             AND LEFT(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(DienThoai, ' ', ''), '.', ''), '(', ''), ')', ''), '-', ''),1) = '0'
             AND REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(DienThoai, ' ', ''), '.', ''), '(', ''), ')', ''), '-', '') COLLATE Latin1_General_100_BIN2 NOT LIKE '%[^0-9]%')
            OR
            (LEN(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(DienThoai, ' ', ''), '.', ''), '(', ''), ')', ''), '-', '')) IN (12,13)
             AND LEFT(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(DienThoai, ' ', ''), '.', ''), '(', ''), ')', ''), '-', ''),3) = '+84'
             AND SUBSTRING(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(DienThoai, ' ', ''), '.', ''), '(', ''), ')', ''), '-', ''),4,20) COLLATE Latin1_General_100_BIN2 NOT LIKE '%[^0-9]%')
        ));

ALTER TABLE dbo.KHACHHANG WITH CHECK ADD
    CONSTRAINT CK_KHACHHANG_Email CHECK (Email IS NULL OR (
        Email LIKE '%_@_%._%'
        AND LEN(Email) - LEN(REPLACE(Email, '@', '')) = 1
        AND Email NOT LIKE '% %'
        AND Email NOT LIKE '%' + CHAR(9) + '%'
        AND Email NOT LIKE '%' + CHAR(10) + '%'
        AND Email NOT LIKE '%' + CHAR(13) + '%'
        AND Email NOT LIKE '%..%'
        AND RIGHT(Email,1) <> '.'
    ));

ALTER TABLE dbo.KHACHHANG WITH CHECK ADD
    CONSTRAINT CK_KHACHHANG_TrangThai CHECK (TrangThai COLLATE Latin1_General_100_BIN2 IN (N'Đang hoạt động',N'Ngừng hoạt động'));

ALTER TABLE dbo.KHACHHANG WITH CHECK ADD
    CONSTRAINT CK_KHACHHANG_Ten CHECK (LEN(LTRIM(RTRIM(TenKH))) > 0);

-- DONHANGKHACH
ALTER TABLE dbo.DONHANGKHACH WITH CHECK ADD
    CONSTRAINT CK_DONHANGKHACH_Ngay CHECK (NgayGiaoYeuCau >= NgayTiepNhan);

-- DINHMUCNGUYENVATLIEU
ALTER TABLE dbo.DINHMUCNGUYENVATLIEU WITH CHECK ADD
    CONSTRAINT CK_DINHMUCNGUYENVATLIEU_PhienBan CHECK (PhienBan >= 1);

-- CHITIETDONHANGKHACH
ALTER TABLE dbo.CHITIETDONHANGKHACH WITH CHECK ADD
    CONSTRAINT CK_CTDHK_SoLuongDat CHECK (SoLuongDat > 0);

-- CHITIETDINHMUC
ALTER TABLE dbo.CHITIETDINHMUC WITH CHECK ADD
    CONSTRAINT CK_CTBIEUNVL_SoLuongSuDung CHECK (SoLuongSuDung > 0);

-- CHITIETNHUCAUMUA
ALTER TABLE dbo.CHITIETNHUCAUMUA WITH CHECK ADD
    CONSTRAINT CK_CTNC_SoLuong CHECK (
        SoLuongTheoNhuCau >= 0
        AND SoLuongDuSuDung >= 0
        AND SoLuongDuSuDung <= SoLuongTheoNhuCau
        AND SoLuongCanMua = CEILING(SoLuongTheoNhuCau - SoLuongDuSuDung)
    );

-- MAUNGUYENVATLIEU
ALTER TABLE dbo.MAUNGUYENVATLIEU WITH CHECK ADD
    CONSTRAINT CK_MAUNGUYENVATLIEU_LanGui CHECK (LanGuiMau >= 1);

ALTER TABLE dbo.MAUNGUYENVATLIEU WITH CHECK ADD
    CONSTRAINT CK_MAUNGUYENVATLIEU_Ngay CHECK (NgayXacNhan IS NULL OR NgayXacNhan >= NgayNhanMau);

ALTER TABLE dbo.MAUNGUYENVATLIEU WITH CHECK ADD
    CONSTRAINT CK_MAUNGUYENVATLIEU_XacNhan CHECK (
        (NgayXacNhan IS NULL AND KetQuaXacNhan IS NULL AND MaNV IS NULL)
        OR (NgayXacNhan IS NOT NULL AND KetQuaXacNhan IS NOT NULL AND MaNV IS NOT NULL));

ALTER TABLE dbo.MAUNGUYENVATLIEU WITH CHECK ADD
    CONSTRAINT CK_MAUNGUYENVATLIEU_KetQua CHECK (KetQuaXacNhan IS NULL OR KetQuaXacNhan IN (N'Đạt', N'Không đạt'));

-- BAOGIANHACUNGCAP
ALTER TABLE dbo.BAOGIANHACUNGCAP WITH CHECK ADD
    CONSTRAINT CK_BAOGIANHACUNGCAP_DonGia CHECK (DonGia > 0);

ALTER TABLE dbo.BAOGIANHACUNGCAP WITH CHECK ADD
    CONSTRAINT CK_BAOGIANHACUNGCAP_Ngay CHECK (NgayKetThuc IS NULL OR NgayKetThuc >= NgayApDung);

-- HOPDONGMUA
ALTER TABLE dbo.HOPDONGMUA WITH CHECK ADD
    CONSTRAINT CK_HOPDONGMUA_Ngay CHECK (
        NgayHieuLuc >= NgayKy
        AND (NgayHetHan IS NULL OR NgayHetHan >= NgayHieuLuc)
    );

ALTER TABLE dbo.HOPDONGMUA WITH CHECK ADD
    CONSTRAINT CK_HOPDONGMUA_ThanhToan CHECK (SoNgayThanhToan >= 0);

-- DONDATMUA
ALTER TABLE dbo.DONDATMUA WITH CHECK ADD
    CONSTRAINT CK_DONDATMUA_LanTrinh CHECK (LanTrinh >= 0);

ALTER TABLE dbo.DONDATMUA WITH CHECK ADD
    CONSTRAINT CK_DONDATMUA_Ngay CHECK (
        NgayGiaoYeuCau >= NgayLap
        AND (NgayGuiNCC IS NULL OR NgayGuiNCC >= NgayLap)
    );

-- CHITIETDONDATMUA
ALTER TABLE dbo.CHITIETDONDATMUA WITH CHECK ADD
    CONSTRAINT CK_CTDONDATMUA_SoLuong CHECK (SoLuongDatMua > 0);

ALTER TABLE dbo.CHITIETDONDATMUA WITH CHECK ADD
    CONSTRAINT CK_CTDONDATMUA_DonGia CHECK (DonGiaDatMua > 0);

-- LICHSUPHEDUYETDONMUA
ALTER TABLE dbo.LICHSUPHEDUYETDONMUA WITH CHECK ADD
    CONSTRAINT CK_LICHSUPHEDUYETDONMUA_LanTrinh CHECK (LanTrinh >= 1);

ALTER TABLE dbo.LICHSUPHEDUYETDONMUA WITH CHECK ADD
    CONSTRAINT CK_LICHSUPHEDUYETDONMUA_Cap CHECK (CapDuyet IN (1,2));

ALTER TABLE dbo.LICHSUPHEDUYETDONMUA WITH CHECK ADD
    CONSTRAINT CK_LICHSUPHEDUYETDONMUA_KetQua CHECK (KetQua IN (N'Phê duyệt', N'Từ chối'));

ALTER TABLE dbo.LICHSUPHEDUYETDONMUA WITH CHECK ADD
    CONSTRAINT CK_LICHSUPHEDUYETDONMUA_LyDo CHECK (KetQua <> N'Từ chối' OR LyDo IS NOT NULL);

-- CHITIETGIAOHANG
ALTER TABLE dbo.CHITIETGIAOHANG WITH CHECK ADD
    CONSTRAINT CK_CTGIAOHANG_GiaoBu CHECK (
       (MaPhieuTra IS NULL AND MaKiemTra IS NULL AND SoLuongBu IS NULL)
       OR (MaPhieuTra IS NOT NULL AND MaKiemTra IS NOT NULL AND SoLuongBu IS NOT NULL AND SoLuongBu > 0 AND SoLuongBu <= SoLuongGiao));

ALTER TABLE dbo.CHITIETGIAOHANG WITH CHECK ADD
    CONSTRAINT CK_CTGIAOHANG_SoLuong CHECK (SoLuongGiao > 0);

-- CHITIETKIEMTRACHATLUONG
ALTER TABLE dbo.CHITIETKIEMTRACHATLUONG WITH CHECK ADD
    CONSTRAINT CK_CTKIEMTRA_SoLuong CHECK (SoLuongDat >= 0 AND SoLuongKhongDat >= 0 AND (SoLuongDat + SoLuongKhongDat) > 0);

ALTER TABLE dbo.CHITIETKIEMTRACHATLUONG WITH CHECK ADD
    CONSTRAINT CK_CTKIEMTRA_LyDo CHECK (SoLuongKhongDat = 0 OR LyDoKhongDat IS NOT NULL);

-- CHITIETPHIEUNHAPKHO
ALTER TABLE dbo.CHITIETPHIEUNHAPKHO WITH CHECK ADD
    CONSTRAINT CK_CTPHIEUNHAP_SoLuong CHECK (SoLuongNhap > 0);

-- CHITIETPHIEUTRAHANG
ALTER TABLE dbo.CHITIETPHIEUTRAHANG WITH CHECK ADD
    CONSTRAINT CK_CTPHIEUTRA_SoLuong CHECK (SoLuongTra > 0);

-- DOICHIEUCONGNO
ALTER TABLE dbo.DOICHIEUCONGNO WITH CHECK ADD
    CONSTRAINT CK_DOICHIEUCONGNO_Ngay CHECK (
        DenNgay >= TuNgay
        AND (NgayThuMuaXacNhan IS NULL OR NgayThuMuaXacNhan >= TuNgay)
        AND (NgayHoanTatChot IS NULL OR (NgayThuMuaXacNhan IS NOT NULL AND NgayHoanTatChot >= NgayThuMuaXacNhan))
    );

-- CHITIETDOICHIEUCONGNO
ALTER TABLE dbo.CHITIETDOICHIEUCONGNO WITH CHECK ADD
    CONSTRAINT CK_CHITIETDOICHIEUCONGNO_SoLuong CHECK (SoLuongNCC > 0);

ALTER TABLE dbo.CHITIETDOICHIEUCONGNO WITH CHECK ADD
    CONSTRAINT CK_CHITIETDOICHIEUCONGNO_DonGia CHECK (DonGiaNCC > 0);

ALTER TABLE dbo.CHITIETDOICHIEUCONGNO WITH CHECK ADD
    CONSTRAINT CK_CHITIETDOICHIEUCONGNO_ThanhTien CHECK (ThanhTienNCC = ROUND(SoLuongNCC * DonGiaNCC, 0));

-- HOADONNHACUNGCAP
ALTER TABLE dbo.HOADONNHACUNGCAP WITH CHECK ADD
    CONSTRAINT CK_HOADONNHACUNGCAP_Tien CHECK (
        TienTruocThue >= 0 AND TienThue >= 0
        AND TongThanhToan = TienTruocThue + TienThue
    );

ALTER TABLE dbo.HOADONNHACUNGCAP WITH CHECK ADD
    CONSTRAINT CK_HOADONNHACUNGCAP_HanThanhToan CHECK (SoNgayThanhToan BETWEEN 0 AND 180);

-- THANHTOANHOADON
ALTER TABLE dbo.THANHTOANHOADON WITH CHECK ADD
    CONSTRAINT CK_THANHTOANHOADON_SoTien CHECK (SoTien > 0);


END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO
IF XACT_STATE() <> 1 OR (SELECT COUNT(*) FROM sys.tables WHERE is_ms_shipped = 0) <> 34
BEGIN
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    RAISERROR(N'Tạo bảng chưa hoàn tất. Đã dừng cài đặt.', 16, 1);
    SET NOEXEC ON;
END;
GO

BEGIN TRY
-- ============================================================
-- IV. DỮ LIỆU MẪU
-- ============================================================

-- NHÀ CUNG CẤP
INSERT INTO dbo.NHACUNGCAP (MaNCC, TenNCC, MaSoThue, DiaChi, DienThoai, Email, SoNgayThanhToanMacDinh, TrangThai) VALUES
    ('NCC001', N'Công ty TNHH Vật liệu Nội thất An Phát', '3730000001', N'13 Đường Số 2, Bình Dương', '0927000001', 'kinhdoanh01@noithatviet.vn', 30, N'Đang hợp tác'),
    ('NCC002', N'Công ty TNHH Gỗ Minh Long', '3730000002', N'16 Đường Số 3, Đồng Nai', '0937000002', 'kinhdoanh02@noithatviet.vn', 45, N'Đang hợp tác'),
    ('NCC003', N'Công ty TNHH Nội thất Đại Thành', '3730000003', N'19 Đường Số 4, TP. Hồ Chí Minh', '0947000003', 'kinhdoanh03@noithatviet.vn', 60, N'Đang hợp tác'),
    ('NCC004', N'Công ty TNHH Vật tư Hưng Thịnh', '3730000004', N'22 Đường Số 5, Bình Phước', '0957000004', 'kinhdoanh04@noithatviet.vn', 30, N'Đang hợp tác'),
    ('NCC005', N'Công ty TNHH Gỗ Việt Phúc', '3730000005', N'25 Đường Số 6, Long An', '0967000005', 'kinhdoanh05@noithatviet.vn', 45, N'Đang hợp tác'),
    ('NCC006', N'Công ty TNHH Phụ kiện Gia Hưng', '3730000006', N'28 Đường Số 7, Tây Ninh', '0977000006', 'kinhdoanh06@noithatviet.vn', 60, N'Đang hợp tác'),
    ('NCC007', N'Công ty TNHH Vật liệu Nam Phương', '3730000007', N'31 Đường Số 8, Bình Dương', '0987000007', 'kinhdoanh07@noithatviet.vn', 30, N'Đang hợp tác'),
    ('NCC008', N'Công ty TNHH Nội thất Tân Tiến', '3730000008', N'34 Đường Số 9, Đồng Nai', '0917000008', 'kinhdoanh08@noithatviet.vn', 45, N'Đang hợp tác'),
    ('NCC009', N'Công ty TNHH Gỗ Thành Công', '3730000009', N'37 Đường Số 10, TP. Hồ Chí Minh', '0927000009', 'kinhdoanh09@noithatviet.vn', 60, N'Đang hợp tác'),
    ('NCC010', N'Công ty TNHH Vật tư Hoàng Gia', '3730000010', N'40 Đường Số 11, Bình Phước', '0937000010', 'kinhdoanh10@noithatviet.vn', 30, N'Đang hợp tác'),
    ('NCC011', N'Công ty TNHH Gỗ An Khang', '3730000011', N'43 Đường Số 12, Long An', '0947000011', 'kinhdoanh11@noithatviet.vn', 45, N'Đang hợp tác'),
    ('NCC012', N'Công ty TNHH Phụ liệu Đông Á', '3730000012', N'46 Đường Số 1, Tây Ninh', '0957000012', 'kinhdoanh12@noithatviet.vn', 60, N'Đang hợp tác'),
    ('NCC013', N'Công ty TNHH Nội thất Phúc Lâm', '3730000013', N'49 Đường Số 2, Bình Dương', '0967000013', 'kinhdoanh13@noithatviet.vn', 30, N'Đang hợp tác'),
    ('NCC014', N'Công ty TNHH Vật liệu Mộc Việt', '3730000014', N'52 Đường Số 3, Đồng Nai', '0977000014', 'kinhdoanh14@noithatviet.vn', 45, N'Đang hợp tác'),
    ('NCC015', N'Công ty TNHH Gỗ Phú Quý', '3730000015', N'55 Đường Số 4, TP. Hồ Chí Minh', '0987000015', 'kinhdoanh15@noithatviet.vn', 60, N'Đang hợp tác'),
    ('NCC016', N'Công ty TNHH Phụ kiện An Gia', '3730000016', N'58 Đường Số 5, Bình Phước', '0917000016', 'kinhdoanh16@noithatviet.vn', 30, N'Đang hợp tác'),
    ('NCC017', N'Công ty TNHH Vật tư Thiên Phú', '3730000017', N'61 Đường Số 6, Long An', '0927000017', 'kinhdoanh17@noithatviet.vn', 45, N'Đang hợp tác'),
    ('NCC018', N'Công ty TNHH Gỗ Bình Minh', '3730000018', N'64 Đường Số 7, Tây Ninh', '0937000018', 'kinhdoanh18@noithatviet.vn', 60, N'Đang hợp tác'),
    ('NCC019', N'Công ty TNHH Nội thất Minh Hưng', '3730000019', N'67 Đường Số 8, Bình Dương', '0947000019', 'kinhdoanh19@noithatviet.vn', 30, N'Đang hợp tác'),
    ('NCC020', N'Công ty TNHH Vật liệu Đại Phát', '3730000020', N'70 Đường Số 9, Đồng Nai', '0957000020', 'kinhdoanh20@noithatviet.vn', 45, N'Đang hợp tác'),
    ('NCC021', N'Công ty TNHH Gỗ Hòa Bình', '3730000021', N'73 Đường Số 10, TP. Hồ Chí Minh', '0967000021', 'kinhdoanh21@noithatviet.vn', 60, N'Đang hợp tác'),
    ('NCC022', N'Công ty TNHH Phụ kiện Mộc An', '3730000022', N'76 Đường Số 11, Bình Phước', '0977000022', 'kinhdoanh22@noithatviet.vn', 30, N'Đang hợp tác'),
    ('NCC023', N'Công ty TNHH Vật tư Thành Đạt', '3730000023', N'79 Đường Số 12, Long An', '0987000023', 'kinhdoanh23@noithatviet.vn', 45, N'Đang hợp tác'),
    ('NCC024', N'Công ty TNHH Gỗ Nam Việt', '3730000024', N'82 Đường Số 1, Tây Ninh', '0917000024', 'kinhdoanh24@noithatviet.vn', 60, N'Đang hợp tác'),
    ('NCC025', N'Công ty TNHH Nội thất Hưng Phát', '3730000025', N'85 Đường Số 2, Bình Dương', '0927000025', 'kinhdoanh25@noithatviet.vn', 30, N'Đang hợp tác'),
    ('NCC026', N'Công ty TNHH Vật liệu Gia Bảo', '3730000026', N'88 Đường Số 3, Đồng Nai', '0937000026', 'kinhdoanh26@noithatviet.vn', 45, N'Đang hợp tác'),
    ('NCC027', N'Công ty TNHH Gỗ Tân Lộc', '3730000027', N'91 Đường Số 4, TP. Hồ Chí Minh', '0947000027', 'kinhdoanh27@noithatviet.vn', 60, N'Đang hợp tác'),
    ('NCC028', N'Công ty TNHH Phụ kiện Minh Phát', '3730000028', N'94 Đường Số 5, Bình Phước', '0957000028', 'kinhdoanh28@noithatviet.vn', 30, N'Đang hợp tác'),
    ('NCC029', N'Công ty TNHH Vật tư Phương Nam', '3730000029', N'97 Đường Số 6, Long An', '0967000029', 'kinhdoanh29@noithatviet.vn', 45, N'Đang hợp tác'),
    ('NCC030', N'Công ty TNHH Gỗ Việt Thành', '3730000030', N'100 Đường Số 7, Tây Ninh', '0977000030', 'kinhdoanh30@noithatviet.vn', 60, N'Đang hợp tác');

-- NGUYÊN VẬT LIỆU
INSERT INTO dbo.NGUYENVATLIEU (MaNVL, TenNVL, QuyCach, DonViTinh, NhomVatTu, YeuCauXacNhanMau, TrangThai, GhiChu) VALUES
    ('NVL001', N'Ván MDF chống ẩm', N'1220x2440x18 mm', N'Tấm', N'Gỗ và ván', 1, N'Đang sử dụng', N'Kiểm tra mép ván sau vận chuyển.'),
    ('NVL002', N'Ván MDF thường', N'1220x2440x18 mm', N'Tấm', N'Gỗ và ván', 1, N'Đang sử dụng', N'Bảo quản nơi khô ráo.'),
    ('NVL003', N'Ván plywood', N'1220x2440x18 mm', N'Tấm', N'Gỗ và ván', 1, N'Đang sử dụng', N'Kiểm tra tình trạng tách lớp ở mép ván.'),
    ('NVL004', N'Ván PB phủ melamine', N'1220x2440x18 mm', N'Tấm', N'Gỗ và ván', 1, N'Đang sử dụng', N'Đối chiếu màu lớp phủ với mẫu đã duyệt.'),
    ('NVL005', N'Gỗ cao su ghép', N'1220x2440x18 mm', N'Tấm', N'Gỗ và ván', 1, N'Đang sử dụng', N'Kiểm tra khe hở tại đường ghép.'),
    ('NVL006', N'Gỗ thông ghép', N'1220x2440x18 mm', N'Tấm', N'Gỗ và ván', 0, N'Đang sử dụng', NULL),
    ('NVL007', N'Gỗ keo ghép', N'1220x2440x18 mm', N'Tấm', N'Gỗ và ván', 0, N'Đang sử dụng', NULL),
    ('NVL008', N'Ván veneer sồi', N'1220x2440x18 mm', N'Tấm', N'Gỗ và ván', 1, N'Đang sử dụng', N'Đối chiếu màu và vân gỗ trước khi sử dụng.'),
    ('NVL009', N'Ván veneer óc chó', N'1220x2440x18 mm', N'Tấm', N'Gỗ và ván', 1, N'Đang sử dụng', N'Đối chiếu màu và vân gỗ trước khi sử dụng.'),
    ('NVL010', N'Ván HDF', N'1220x2440x12 mm', N'Tấm', N'Gỗ và ván', 0, N'Đang sử dụng', NULL),
    ('NVL011', N'Mút D25', N'Khổ 1.6x2.0 m, dày 10 cm', N'Tấm', N'Bọc nệm', 0, N'Đang sử dụng', N'Vật liệu đệm mềm; tránh làm biến dạng khi lưu kho.'),
    ('NVL012', N'Mút D30', N'Khổ 1.6x2.0 m, dày 10 cm', N'Tấm', N'Bọc nệm', 0, N'Đang sử dụng', N'Dùng cho chi tiết đệm ngồi.'),
    ('NVL013', N'Mút D40', N'Khổ 1.6x2.0 m, dày 10 cm', N'Tấm', N'Bọc nệm', 0, N'Đang sử dụng', N'Dùng cho chi tiết đệm cần độ cứng cao hơn.'),
    ('NVL014', N'Bông gòn polyester', N'Khổ 1.5 m', N'Kg', N'Bọc nệm', 0, N'Đang sử dụng', N'Bảo quản trong bao kín, tránh ẩm.'),
    ('NVL015', N'Vải polyester', N'Khổ 1.5 m', N'Mét', N'Bọc nệm', 1, N'Đang sử dụng', N'Đối chiếu màu giữa các cuộn cùng lô.'),
    ('NVL016', N'Vải nỉ', N'Khổ 1.5 m', N'Mét', N'Bọc nệm', 1, N'Đang sử dụng', N'Kiểm tra lỗi bề mặt trước khi cắt.'),
    ('NVL017', N'Vải bố', N'Khổ 1.5 m', N'Mét', N'Bọc nệm', 1, N'Đang sử dụng', N'Kiểm tra lỗi dệt trước khi cắt.'),
    ('NVL018', N'Da PU', N'Khổ 1.4 m', N'Mét', N'Bọc nệm', 1, N'Đang sử dụng', N'Tránh gập làm hằn bề mặt.'),
    ('NVL019', N'Da microfiber', N'Khổ 1.4 m', N'Mét', N'Bọc nệm', 1, N'Đang sử dụng', N'Tránh trầy xước khi vận chuyển.'),
    ('NVL020', N'Vải nhung', N'Khổ 1.5 m', N'Mét', N'Bọc nệm', 1, N'Đang sử dụng', N'Lưu ý chiều tuyết khi cắt may.'),
    ('NVL021', N'Lò xo ziczac', N'3.8 mm', N'Mét', N'Bọc nệm', 0, N'Đang sử dụng', N'Kiểm tra biến dạng trước khi lắp.'),
    ('NVL022', N'Dây đai thun sofa', N'70 mm', N'Mét', N'Bọc nệm', 0, N'Đang sử dụng', N'Kiểm tra khả năng đàn hồi.'),
    ('NVL023', N'Chân sofa sắt sơn tĩnh điện', N'Cao 120 mm', N'Cái', N'Phụ kiện', 0, N'Đang sử dụng', NULL),
    ('NVL024', N'Chân sofa gỗ cao su', N'Cao 120 mm', N'Cái', N'Gỗ và ván', 0, N'Đang sử dụng', N'Kiểm tra vết nứt tại vị trí lắp.'),
    ('NVL025', N'Ray trượt ngăn kéo', N'350 mm', N'Bộ', N'Phụ kiện', 0, N'Đang sử dụng', N'Một bộ gồm ray trái và ray phải.'),
    ('NVL026', N'Bản lề lá', N'75 mm', N'Cái', N'Phụ kiện', 0, N'Đang sử dụng', NULL),
    ('NVL027', N'Tay nắm tủ hợp kim', N'128 mm', N'Cái', N'Phụ kiện', 0, N'Đang sử dụng', N'Đối chiếu khoảng cách lỗ bắt vít.'),
    ('NVL028', N'Vít tự khoan', N'4x25 mm', N'Hộp', N'Phụ kiện', 0, N'Đang sử dụng', NULL),
    ('NVL029', N'Đinh U bọc nệm', N'10 mm', N'Hộp', N'Phụ kiện', 0, N'Đang sử dụng', NULL),
    ('NVL030', N'Ke góc thép', N'40x40 mm', N'Cái', N'Phụ kiện', 0, N'Đang sử dụng', NULL),
    ('NVL031', N'Keo sữa', N'Can 20 kg', N'Kg', N'Vật tư phụ', 0, N'Đang sử dụng', N'Đơn vị tính theo kg; quy cách đóng can.'),
    ('NVL032', N'Keo phun', N'Can 18 kg', N'Kg', N'Vật tư phụ', 0, N'Đang sử dụng', N'Đơn vị tính theo kg; quy cách đóng can.'),
    ('NVL033', N'Keo hotmelt', N'Dạng hạt', N'Kg', N'Vật tư phụ', 0, N'Đang sử dụng', N'Bảo quản khô, tránh làm vón hạt.'),
    ('NVL034', N'Chỉ may polyester', N'Cuộn 5000 m', N'Cuộn', N'Bọc nệm', 0, N'Đang sử dụng', NULL),
    ('NVL035', N'Khóa kéo', N'Số 5', N'Mét', N'Bọc nệm', 0, N'Đang sử dụng', N'Kiểm tra khả năng đóng mở trước khi may.'),
    ('NVL036', N'Dây viền sofa', N'8 mm', N'Mét', N'Bọc nệm', 0, N'Đang sử dụng', NULL),
    ('NVL037', N'Giấy nhám', N'P240', N'Tờ', N'Phụ kiện', 0, N'Đang sử dụng', NULL),
    ('NVL038', N'Sơn PU', N'Bộ 18 kg', N'Kg', N'Phụ kiện', 0, N'Đang sử dụng', N'Đơn vị tính theo kg; quy cách đóng bộ.'),
    ('NVL039', N'Dung môi pha sơn', N'Can 18 lít', N'Lít', N'Phụ kiện', 0, N'Đang sử dụng', N'Đơn vị tính theo lít; quy cách đóng can.'),
    ('NVL040', N'Màu stain', N'Can 5 lít', N'Lít', N'Phụ kiện', 0, N'Đang sử dụng', N'Thử màu trên mẫu gỗ trước khi sử dụng.'),
    ('NVL041', N'Thùng carton 5 lớp', N'1200x800x600 mm', N'Cái', N'Vật tư phụ', 0, N'Đang sử dụng', N'Kiểm tra thùng không móp, rách.'),
    ('NVL042', N'Màng PE quấn hàng', N'Khổ 50 cm', N'Cuộn', N'Vật tư phụ', 0, N'Đang sử dụng', NULL),
    ('NVL043', N'Xốp EPE', N'Dày 2 mm', N'Mét', N'Phụ kiện', 0, N'Đang sử dụng', N'Dùng bảo vệ bề mặt khi đóng gói.'),
    ('NVL044', N'Túi PE', N'1200x800 mm', N'Cái', N'Phụ kiện', 0, N'Đang sử dụng', NULL),
    ('NVL045', N'Dây đai PP', N'12 mm', N'Cuộn', N'Bọc nệm', 0, N'Đang sử dụng', NULL),
    ('NVL046', N'Tem nhãn sản phẩm', N'100x70 mm', N'Cái', N'Phụ kiện', 0, N'Đang sử dụng', N'Kiểm tra nội dung in trước khi đóng gói.'),
    ('NVL047', N'Pallet gỗ', N'1000x1200 mm', N'Cái', N'Gỗ và ván', 0, N'Đang sử dụng', N'Kiểm tra độ chắc của pallet.'),
    ('NVL048', N'Nẹp góc carton', N'50x50x1000 mm', N'Cái', N'Phụ kiện', 0, N'Đang sử dụng', N'Dùng bảo vệ góc sản phẩm.'),
    ('NVL049', N'Băng keo đóng gói', N'48 mm x 100 yd', N'Cuộn', N'Vật tư phụ', 0, N'Đang sử dụng', NULL),
    ('NVL050', N'Túi hút ẩm', N'50 g', N'Gói', N'Phụ kiện', 0, N'Đang sử dụng', N'Không sử dụng gói bị rách.'),
    ('NVL051', N'Bulong M6', N'M6x40 mm', N'Cái', N'Phụ kiện', 0, N'Đang sử dụng', N'Lắp cùng ecu và long đền M6.'),
    ('NVL052', N'Ecu M6', N'M6', N'Cái', N'Phụ kiện', 0, N'Đang sử dụng', N'Dùng cùng bulong M6.'),
    ('NVL053', N'Long đền M6', N'M6', N'Cái', N'Phụ kiện', 0, N'Đang sử dụng', N'Dùng cùng bulong M6.'),
    ('NVL054', N'Vít gỗ 4x40', N'4x40 mm', N'Cái', N'Gỗ và ván', 0, N'Đang sử dụng', NULL),
    ('NVL055', N'Vít gỗ 4x60', N'4x60 mm', N'Cái', N'Gỗ và ván', 0, N'Đang sử dụng', NULL),
    ('NVL056', N'Bản lề giảm chấn', N'35 mm', N'Cái', N'Phụ kiện', 0, N'Đang sử dụng', NULL),
    ('NVL057', N'Ray bi 3 tầng', N'400 mm', N'Bộ', N'Phụ kiện', 0, N'Đang sử dụng', N'Một bộ gồm ray trái và ray phải.'),
    ('NVL058', N'Chân tăng chỉnh', N'M8x50 mm', N'Cái', N'Phụ kiện', 0, N'Đang sử dụng', NULL),
    ('NVL059', N'Nút nhựa bịt chân', N'Phi 25 mm', N'Cái', N'Phụ kiện', 0, N'Đang sử dụng', NULL),
    ('NVL060', N'Đệm cao su chống trượt', N'30x30x3 mm', N'Cái', N'Phụ kiện', 0, N'Đang sử dụng', NULL);

-- SẢN PHẨM
INSERT INTO dbo.SANPHAM (MaSP, TenSP, QuyCach, DonViTinh) VALUES
    ('SP001', N'Sofa 3 chỗ Milano', N'2200 x 850 x 850 mm; sofa thẳng 3 chỗ', N'Cái'),
    ('SP002', N'Sofa góc chữ L Verona', N'2800 x 1800 x 850 mm; sofa góc chữ L', N'Cái'),
    ('SP003', N'Ghế armchair Luna', N'800 x 850 x 900 mm; ghế đơn có tay vịn', N'Cái'),
    ('SP004', N'Ghế thư giãn Oslo', N'750 x 900 x 950 mm; tựa lưng cao', N'Cái'),
    ('SP005', N'Sofa bed Roma', N'2000 x 900 x 850 mm khi gấp; mở thành giường', N'Cái'),
    ('SP006', N'Bàn trà Nordic', N'1200 x 600 x 450 mm; mặt bàn chữ nhật', N'Cái'),
    ('SP007', N'Bàn ăn 4 ghế Sora', N'Bàn 1200 x 800 x 750 mm; kèm 4 ghế', N'Cái'),
    ('SP008', N'Bàn ăn 6 ghế Kyoto', N'Bàn 1800 x 900 x 750 mm; kèm 6 ghế', N'Cái'),
    ('SP009', N'Ghế ăn Hana', N'450 x 500 x 850 mm; ghế ăn tựa lưng', N'Cái'),
    ('SP010', N'Ghế bar Miso', N'450 x 450 x 1050 mm; có gác chân', N'Cái'),
    ('SP011', N'Giường 1m6 Aurora', N'Khổ nệm 1600 x 2000 mm; giường có đầu giường', N'Cái'),
    ('SP012', N'Giường 1m8 Vienna', N'Khổ nệm 1800 x 2000 mm; giường có đầu giường', N'Cái'),
    ('SP013', N'Tủ đầu giường Nara', N'450 x 400 x 500 mm; tủ đặt cạnh giường', N'Cái'),
    ('SP014', N'Tủ áo 2 cánh Mia', N'1000 x 550 x 2000 mm; 2 cánh mở', N'Cái'),
    ('SP015', N'Tủ áo 3 cánh Noah', N'1500 x 550 x 2000 mm; 3 cánh mở', N'Cái'),
    ('SP016', N'Kệ tivi Lumo', N'1600 x 400 x 500 mm; kệ tivi thấp', N'Cái'),
    ('SP017', N'Kệ sách 5 tầng Aki', N'800 x 300 x 1800 mm; 5 tầng', N'Cái'),
    ('SP018', N'Bàn làm việc Eira', N'1200 x 600 x 750 mm; bàn làm việc', N'Cái'),
    ('SP019', N'Bàn trang điểm Livia', N'1000 x 450 x 750 mm; bàn trang điểm', N'Cái'),
    ('SP020', N'Tủ giày 3 tầng Rina', N'800 x 350 x 1000 mm; 3 tầng để giày', N'Cái'),
    ('SP021', N'Tủ bếp dưới Module A', N'1200 x 600 x 850 mm; tủ bếp đặt dưới', N'Bộ'),
    ('SP022', N'Tủ bếp treo Module B', N'1200 x 350 x 700 mm; tủ bếp treo tường', N'Bộ'),
    ('SP023', N'Tủ hồ sơ 2 cánh', N'800 x 400 x 1800 mm; 2 cánh mở', N'Cái'),
    ('SP024', N'Hộc tủ di động 3 ngăn', N'400 x 500 x 600 mm; 3 ngăn kéo, có bánh xe', N'Cái'),
    ('SP025', N'Bàn console Elio', N'1000 x 350 x 800 mm; bàn đặt sát tường', N'Cái'),
    ('SP026', N'Đôn sofa Pino', N'500 x 500 x 450 mm; đôn rời', N'Cái'),
    ('SP027', N'Ghế băng cuối giường Mela', N'1200 x 450 x 450 mm; ghế băng dài', N'Cái'),
    ('SP028', N'Bàn cạnh sofa Taro', N'500 x 500 x 500 mm; bàn cạnh sofa', N'Cái'),
    ('SP029', N'Tủ trang trí Kira', N'900 x 400 x 1600 mm; tủ trang trí', N'Cái'),
    ('SP030', N'Kệ đa năng Sumi', N'800 x 350 x 1200 mm; kệ đa năng', N'Cái');

-- NHÂN VIÊN
INSERT INTO dbo.NHANVIEN (MaNV, HoTen, BoPhan, ChucVu, Email, TrangThai) VALUES
    ('NV001', N'Nguyễn Minh Anh', N'Thu mua', N'Nhân viên thu mua', 'minhanh@hollywoodfurniture.vn', N'Đang làm việc'),
    ('NV002', N'Trần Quốc Bảo', N'Thu mua', N'Nhân viên thu mua', 'quocbao@hollywoodfurniture.vn', N'Đang làm việc'),
    ('NV003', N'Lê Thị Thu Hà', N'Thu mua', N'Nhân viên thu mua', 'thuha@hollywoodfurniture.vn', N'Đang làm việc'),
    ('NV004', N'Phạm Gia Huy', N'Thu mua', N'Nhân viên thu mua', 'giahuy@hollywoodfurniture.vn', N'Đang làm việc'),
    ('NV005', N'Võ Hoàng Long', N'Thu mua', N'Nhân viên thu mua', 'hoanglong@hollywoodfurniture.vn', N'Đang làm việc'),
    ('NV006', N'Đặng Ngọc Mai', N'Thu mua', N'Nhân viên thu mua', 'ngocmai@hollywoodfurniture.vn', N'Đang làm việc'),
    ('NV007', N'Bùi Thanh Nam', N'Thu mua', N'Nhân viên thu mua', 'thanhnam@hollywoodfurniture.vn', N'Đang làm việc'),
    ('NV008', N'Hoàng Khánh Linh', N'Thu mua', N'Nhân viên thu mua', 'khanhlinh@hollywoodfurniture.vn', N'Đang làm việc'),
    ('NV009', N'Nguyễn Thị Kim Oanh', N'QC', N'Nhân viên QC', 'kimoanh@hollywoodfurniture.vn', N'Đang làm việc'),
    ('NV010', N'Trần Minh Khoa', N'QC', N'Nhân viên QC', 'minhkhoa@hollywoodfurniture.vn', N'Đang làm việc'),
    ('NV011', N'Lê Quang Huy', N'QC', N'Nhân viên QC', 'quanghuy@hollywoodfurniture.vn', N'Đang làm việc'),
    ('NV012', N'Phạm Ngọc Trâm', N'QC', N'Nhân viên QC', 'ngoctram@hollywoodfurniture.vn', N'Đang làm việc'),
    ('NV013', N'Võ Thanh Tùng', N'QC', N'Nhân viên QC', 'thanhtung@hollywoodfurniture.vn', N'Đang làm việc'),
    ('NV014', N'Đinh Thị Lan', N'Kho', N'Nhân viên kho', 'thilan@hollywoodfurniture.vn', N'Đang làm việc'),
    ('NV015', N'Nguyễn Đức Thắng', N'Kho', N'Nhân viên kho', 'ducthang@hollywoodfurniture.vn', N'Đang làm việc'),
    ('NV016', N'Trương Mỹ Linh', N'Kho', N'Nhân viên kho', 'mylinh@hollywoodfurniture.vn', N'Đang làm việc'),
    ('NV017', N'Huỳnh Quốc Việt', N'Kho', N'Nhân viên kho', 'quocviet@hollywoodfurniture.vn', N'Đang làm việc'),
    ('NV018', N'Lâm Anh Tú', N'Kho', N'Nhân viên kho', 'anhtu@hollywoodfurniture.vn', N'Đang làm việc'),
    ('NV019', N'Phan Thị Hồng', N'Kế toán', N'Kế toán công nợ', 'thihong@hollywoodfurniture.vn', N'Đang làm việc'),
    ('NV020', N'Ngô Minh Đức', N'Kế toán', N'Kế toán công nợ', 'minhduc@hollywoodfurniture.vn', N'Đang làm việc'),
    ('NV021', N'Đỗ Thu Trang', N'Kế toán', N'Kế toán công nợ', 'thutrang@hollywoodfurniture.vn', N'Đang làm việc'),
    ('NV022', N'Vũ Hoàng Phúc', N'Kế toán', N'Kế toán công nợ', 'hoangphuc@hollywoodfurniture.vn', N'Đang làm việc'),
    ('NV023', N'Nguyễn Văn Hùng', N'Thu mua', N'Trưởng phòng thu mua', 'vanhung@hollywoodfurniture.vn', N'Đang làm việc'),
    ('NV024', N'Trần Thị Ngọc Dung', N'Ban Giám đốc', N'Giám đốc', 'ngocdung@hollywoodfurniture.vn', N'Đang làm việc'),
    ('NV025', N'Phạm Quốc Khánh', N'Kế hoạch', N'Nhân viên kế hoạch', 'quockhanh@hollywoodfurniture.vn', N'Đang làm việc'),
    ('NV026', N'Lê Thị Hạnh', N'Kế hoạch', N'Nhân viên kế hoạch', 'thihanh@hollywoodfurniture.vn', N'Đang làm việc'),
    ('NV027', N'Bùi Minh Tuấn', N'Kế hoạch', N'Nhân viên kế hoạch', 'minhtuan@hollywoodfurniture.vn', N'Đang làm việc'),

    ('NV029', N'Trần Thị Minh Thi', N'CNTT', N'Quản trị hệ thống', 'minhthi@hollywoodfurniture.vn', N'Đang làm việc'),
    ('NV030', N'Trần Nhật Minh', N'CNTT', N'Nhân viên CNTT', 'nhatminh@hollywoodfurniture.vn', N'Đang làm việc');

-- KHÁCH HÀNG
INSERT INTO dbo.KHACHHANG (MaKH, TenKH, NguoiLienHe, DienThoai, Email, DiaChi, TrangThai) VALUES
    ('KH001', N'North Home', N'Phòng đơn hàng', '0900000051', 'orders@northhome.vn', N'TP. Hồ Chí Minh', N'Đang hoạt động'),
    ('KH002', N'Living Space', N'Điều phối mua hàng', '0900000052', 'purchasing@livingspace.vn', N'Bình Dương', N'Đang hoạt động'),
    ('KH003', N'Mộc Việt Living', N'Phòng dự án', '0900000053', 'duan@mocvietliving.vn', N'Đồng Nai', N'Đang hoạt động'),
    ('KH004', N'An Gia Interior', N'Bộ phận đặt hàng', '0900000054', 'order@angiainterior.vn', N'TP. Hồ Chí Minh', N'Đang hoạt động'),
    ('KH005', N'Harmony Home', N'Điều phối đơn hàng', '0900000055', 'orders@harmonyhome.vn', N'Long An', N'Đang hoạt động'),
    ('KH006', N'Urban Nest', N'Phòng mua hàng', '0900000056', 'buying@urbannest.vn', N'TP. Hồ Chí Minh', N'Đang hoạt động'),
    ('KH007', N'Casa Việt', N'Phòng đơn hàng', '0900000057', 'orders@casaviet.vn', N'Bình Dương', N'Đang hoạt động'),
    ('KH008', N'Nordic House', N'Điều phối', '0900000058', 'coord@nordichouse.vn', N'Đồng Nai', N'Đang hoạt động'),
    ('KH009', N'Green Living', N'Phòng dự án', '0900000059', 'project@greenliving.vn', N'TP. Hồ Chí Minh', N'Đang hoạt động'),
    ('KH010', N'Home Concept', N'Bộ phận đặt hàng', '0900000060', 'orders@homeconcept.vn', N'Tây Ninh', N'Đang hoạt động'),
    ('KH011', N'An Phúc Furniture', N'Nguyễn Hoàng Anh', '0900000061', 'anphuc.furniture@gmail.com', N'Đồng Nai', N'Đang hoạt động'),
    ('KH012', N'Minh Gia Interior', N'Trần Minh Khang', '0900000062', 'minhgia.interior@gmail.com', N'TP. Hồ Chí Minh', N'Đang hoạt động'),
    ('KH013', N'Oakwood Living', N'Lê Thanh Phong', '0900000063', 'oakwood.living@gmail.com', N'Bình Dương', N'Đang hoạt động'),
    ('KH014', N'Lotus Home', N'Phạm Ngọc Linh', '0900000064', 'lotushome.vn@gmail.com', N'Long An', N'Đang hoạt động'),
    ('KH015', N'Elegant Furniture', N'Võ Hoàng Nam', '0900000065', 'elegant.furniture@gmail.com', N'TP. Hồ Chí Minh', N'Đang hoạt động'),
    ('KH016', N'Modern Living', N'Đặng Thùy Trang', '0900000066', 'modernliving.vn@gmail.com', N'Đồng Nai', N'Đang hoạt động'),
    ('KH017', N'Royal Interior', N'Bùi Quốc Huy', '0900000067', 'royal.interior@gmail.com', N'TP. Hồ Chí Minh', N'Đang hoạt động'),
    ('KH018', N'Pacific Home', N'Hoàng Minh Tuấn', '0900000068', 'pacifichome.vn@gmail.com', N'Bình Dương', N'Đang hoạt động'),
    ('KH019', N'Eco Living Furniture', N'Ngô Thanh Hà', '0900000069', 'ecoliving.furniture@gmail.com', N'Tây Ninh', N'Đang hoạt động'),
    ('KH020', N'Sunrise Interior', N'Phan Đức Anh', '0900000070', 'sunrise.interior@gmail.com', N'Đồng Nai', N'Đang hoạt động');

-- ĐƠN HÀNG KHÁCH
INSERT INTO dbo.DONHANGKHACH (MaDHK, NgayTiepNhan, NgayGiaoYeuCau, GhiChu, MaKH) VALUES
    ('DHK001', '2026-09-28', '2026-10-21', N'Sản xuất theo đơn: 500 cái Sofa 3 chỗ Milano.', 'KH001'),
    ('DHK002', '2026-09-29', '2026-10-23', N'Sản xuất theo đơn: 800 cái Sofa góc chữ L Verona.', 'KH002'),
    ('DHK003', '2026-09-30', '2026-10-24', N'Sản xuất theo đơn: 300 cái Ghế armchair Luna.', 'KH003'),
    ('DHK004', '2026-10-01', '2026-10-26', N'Sản xuất theo đơn: 250 cái Ghế thư giãn Oslo.', 'KH004'),
    ('DHK005', '2026-10-02', '2026-10-25', N'Sản xuất theo đơn: 1200 cái Sofa bed Roma.', 'KH005'),
    ('DHK006', '2026-10-03', '2026-10-26', N'Sản xuất theo đơn: 450 cái Bàn trà Nordic.', 'KH006'),
    ('DHK007', '2026-10-04', '2026-10-28', N'Sản xuất theo đơn: 600 cái Bàn ăn 4 ghế Sora.', 'KH007'),
    ('DHK008', '2026-10-05', '2026-10-29', N'Sản xuất theo đơn: 350 cái Bàn ăn 6 ghế Kyoto.', 'KH008'),
    ('DHK009', '2026-10-06', '2026-10-31', N'Sản xuất theo đơn: 240 cái Ghế ăn Hana.', 'KH009'),
    ('DHK010', '2026-10-07', '2026-10-30', N'Sản xuất theo đơn: 480 cái Ghế bar Miso.', 'KH010'),
    ('DHK011', '2026-10-08', '2026-10-31', N'Sản xuất theo đơn: 150 cái Giường 1m6 Aurora.', 'KH001'),
    ('DHK012', '2026-10-09', '2026-11-02', N'Sản xuất theo đơn: 280 cái Giường 1m8 Vienna.', 'KH002'),
    ('DHK013', '2026-10-10', '2026-11-03', N'Sản xuất theo đơn: 720 cái Tủ đầu giường Nara.', 'KH003'),
    ('DHK014', '2026-10-11', '2026-11-05', N'Sản xuất theo đơn: 160 cái Tủ áo 2 cánh Mia.', 'KH004'),
    ('DHK015', '2026-10-12', '2026-11-04', N'Sản xuất theo đơn: 400 cái Tủ áo 3 cánh Noah.', 'KH005'),
    ('DHK016', '2026-10-13', '2026-11-05', N'Sản xuất theo đơn: 260 cái Kệ tivi Lumo.', 'KH006'),
    ('DHK017', '2026-10-14', '2026-11-07', N'Sản xuất theo đơn: 550 cái Kệ sách 5 tầng Aki.', 'KH007'),
    ('DHK018', '2026-10-15', '2026-11-08', N'Sản xuất theo đơn: 180 cái Bàn làm việc Eira.', 'KH008'),
    ('DHK019', '2026-10-16', '2026-11-10', N'Sản xuất theo đơn: 320 cái Bàn trang điểm Livia.', 'KH009'),
    ('DHK020', '2026-10-17', '2026-11-09', N'Sản xuất theo đơn: 640 cái Tủ giày 3 tầng Rina.', 'KH010'),
    ('DHK021', '2026-10-18', '2026-11-10', N'Sản xuất theo đơn: 200 bộ Tủ bếp dưới Module A.', 'KH001'),
    ('DHK022', '2026-10-19', '2026-11-12', N'Sản xuất theo đơn: 360 bộ Tủ bếp treo Module B.', 'KH002'),
    ('DHK023', '2026-10-20', '2026-11-13', N'Sản xuất theo đơn: 450 cái Tủ hồ sơ 2 cánh.', 'KH003'),
    ('DHK024', '2026-10-21', '2026-11-15', N'Sản xuất theo đơn: 500 cái Hộc tủ di động 3 ngăn.', 'KH004'),
    ('DHK025', '2026-10-22', '2026-11-14', N'Sản xuất theo đơn: 300 cái Bàn console Elio.', 'KH005'),
    ('DHK026', '2026-10-23', '2026-11-15', N'Sản xuất theo đơn: 280 cái Đôn sofa Pino.', 'KH006'),
    ('DHK027', '2026-10-24', '2026-11-17', N'Sản xuất theo đơn: 600 cái Ghế băng cuối giường Mela.', 'KH007'),
    ('DHK028', '2026-10-25', '2026-11-18', N'Sản xuất theo đơn: 240 cái Bàn cạnh sofa Taro.', 'KH008'),
    ('DHK029', '2026-10-26', '2026-11-20', N'Sản xuất theo đơn: 180 cái Tủ trang trí Kira.', 'KH009'),
    ('DHK030', '2026-10-27', '2026-11-19', N'Sản xuất theo đơn: 320 cái Kệ đa năng Sumi.', 'KH010'),
    ('DHK031', '2026-11-09', '2026-12-04', N'Sản xuất theo đơn: 240 cái Sofa 3 chỗ Milano; 600 cái Ghế ăn Hana.', 'KH001'),
    ('DHK032', '2026-11-10', '2026-12-07', N'Sản xuất theo đơn: 320 cái Ghế armchair Luna; 200 cái Bàn trà Nordic.', 'KH002'),
    ('DHK033', '2026-11-12', '2026-12-12', N'Sản xuất theo đơn: 480 cái Tủ đầu giường Nara; 160 cái Tủ áo 2 cánh Mia.', 'KH003'),
    ('DHK034', '2026-11-13', '2026-12-15', N'Sản xuất theo đơn: 250 cái Bàn ăn 4 ghế Sora; 300 cái Bàn ăn 6 ghế Kyoto.', 'KH004');

-- BIỂU CHI TIẾT NGUYÊN VẬT LIỆU (BOM)
INSERT INTO dbo.DINHMUCNGUYENVATLIEU (MaDinhMuc, PhienBan, NgayLap, TrangThai, GhiChu, MaSP) VALUES
    ('BIEU001', 1, '2026-09-04', N'Ngừng áp dụng', N'Định mức ban đầu cho Sofa 3 chỗ Milano.', 'SP001'),
    ('BIEU031', 2, '2026-09-26', N'Đang áp dụng', N'Điều chỉnh lượng dùng: Ván MDF chống ẩm: 1.35 lên 1.39 tấm; Keo sữa: 0.43 lên 0.44 kg.', 'SP001'),
    ('BIEU002', 1, '2026-09-04', N'Ngừng áp dụng', N'Định mức ban đầu cho Sofa góc chữ L Verona.', 'SP002'),
    ('BIEU032', 2, '2026-09-26', N'Đang áp dụng', N'Điều chỉnh lượng dùng: Ván MDF thường: 1.5 lên 1.55 tấm; Keo phun: 0.51 lên 0.53 kg.', 'SP002'),
    ('BIEU003', 1, '2026-09-05', N'Ngừng áp dụng', N'Định mức ban đầu cho Ghế armchair Luna.', 'SP003'),
    ('BIEU033', 2, '2026-09-27', N'Đang áp dụng', N'Điều chỉnh lượng dùng: Ván plywood: 1.65 lên 1.7 tấm; Keo hotmelt: 0.35 lên 0.36 kg.', 'SP003'),
    ('BIEU004', 1, '2026-09-05', N'Ngừng áp dụng', N'Định mức ban đầu cho Ghế thư giãn Oslo.', 'SP004'),
    ('BIEU034', 2, '2026-09-27', N'Đang áp dụng', N'Điều chỉnh lượng dùng: Ván PB phủ melamine: 1.2 lên 1.24 tấm; Chỉ may polyester: 0.43 lên 0.44 cuộn.', 'SP004'),
    ('BIEU005', 1, '2026-09-06', N'Ngừng áp dụng', N'Định mức ban đầu cho Sofa bed Roma.', 'SP005'),
    ('BIEU035', 2, '2026-09-28', N'Đang áp dụng', N'Điều chỉnh lượng dùng: Gỗ cao su ghép: 1.35 lên 1.39 tấm; Khóa kéo: 0.51 lên 0.53 mét.', 'SP005'),
    ('BIEU006', 1, '2026-09-06', N'Ngừng áp dụng', N'Định mức ban đầu cho Bàn trà Nordic.', 'SP006'),
    ('BIEU036', 2, '2026-09-28', N'Đang áp dụng', N'Điều chỉnh lượng dùng: Gỗ thông ghép: 1.5 lên 1.55 tấm; Dây viền sofa: 0.35 lên 0.36 mét.', 'SP006'),
    ('BIEU007', 1, '2026-09-07', N'Ngừng áp dụng', N'Định mức ban đầu cho Bàn ăn 4 ghế Sora.', 'SP007'),
    ('BIEU037', 2, '2026-09-29', N'Đang áp dụng', N'Điều chỉnh lượng dùng: Gỗ keo ghép: 1.65 lên 1.7 tấm; Giấy nhám: 0.43 lên 0.44 tờ.', 'SP007'),
    ('BIEU008', 1, '2026-09-07', N'Ngừng áp dụng', N'Định mức ban đầu cho Bàn ăn 6 ghế Kyoto.', 'SP008'),
    ('BIEU038', 2, '2026-09-29', N'Đang áp dụng', N'Điều chỉnh lượng dùng: Ván veneer sồi: 1.2 lên 1.24 tấm; Sơn PU: 0.51 lên 0.53 kg.', 'SP008'),
    ('BIEU009', 1, '2026-09-08', N'Ngừng áp dụng', N'Định mức ban đầu cho Ghế ăn Hana.', 'SP009'),
    ('BIEU039', 2, '2026-09-30', N'Đang áp dụng', N'Điều chỉnh lượng dùng: Ván veneer óc chó: 1.35 lên 1.39 tấm; Dung môi pha sơn: 0.35 lên 0.36 lít.', 'SP009'),
    ('BIEU010', 1, '2026-09-08', N'Ngừng áp dụng', N'Định mức ban đầu cho Ghế bar Miso.', 'SP010'),
    ('BIEU040', 2, '2026-09-30', N'Đang áp dụng', N'Điều chỉnh lượng dùng: Ván HDF: 1.5 lên 1.55 tấm; Màu stain: 0.43 lên 0.44 lít.', 'SP010'),
    ('BIEU011', 1, '2026-09-09', N'Đang áp dụng', N'Định mức ban đầu cho Giường 1m6 Aurora.', 'SP011'),
    ('BIEU012', 1, '2026-09-09', N'Đang áp dụng', N'Định mức ban đầu cho Giường 1m8 Vienna.', 'SP012'),
    ('BIEU013', 1, '2026-09-10', N'Đang áp dụng', N'Định mức ban đầu cho Tủ đầu giường Nara.', 'SP013'),
    ('BIEU014', 1, '2026-09-10', N'Đang áp dụng', N'Định mức ban đầu cho Tủ áo 2 cánh Mia.', 'SP014'),
    ('BIEU015', 1, '2026-09-11', N'Đang áp dụng', N'Định mức ban đầu cho Tủ áo 3 cánh Noah.', 'SP015'),
    ('BIEU016', 1, '2026-09-11', N'Đang áp dụng', N'Định mức ban đầu cho Kệ tivi Lumo.', 'SP016'),
    ('BIEU017', 1, '2026-09-12', N'Đang áp dụng', N'Định mức ban đầu cho Kệ sách 5 tầng Aki.', 'SP017'),
    ('BIEU018', 1, '2026-09-12', N'Đang áp dụng', N'Định mức ban đầu cho Bàn làm việc Eira.', 'SP018'),
    ('BIEU019', 1, '2026-09-13', N'Đang áp dụng', N'Định mức ban đầu cho Bàn trang điểm Livia.', 'SP019'),
    ('BIEU020', 1, '2026-09-13', N'Đang áp dụng', N'Định mức ban đầu cho Tủ giày 3 tầng Rina.', 'SP020'),
    ('BIEU021', 1, '2026-09-14', N'Đang áp dụng', N'Định mức ban đầu cho Tủ bếp dưới Module A.', 'SP021'),
    ('BIEU022', 1, '2026-09-14', N'Đang áp dụng', N'Định mức ban đầu cho Tủ bếp treo Module B.', 'SP022'),
    ('BIEU023', 1, '2026-09-15', N'Đang áp dụng', N'Định mức ban đầu cho Tủ hồ sơ 2 cánh.', 'SP023'),
    ('BIEU024', 1, '2026-09-15', N'Đang áp dụng', N'Định mức ban đầu cho Hộc tủ di động 3 ngăn.', 'SP024'),
    ('BIEU025', 1, '2026-09-16', N'Đang áp dụng', N'Định mức ban đầu cho Bàn console Elio.', 'SP025'),
    ('BIEU026', 1, '2026-09-16', N'Đang áp dụng', N'Định mức ban đầu cho Đôn sofa Pino.', 'SP026'),
    ('BIEU027', 1, '2026-09-17', N'Đang áp dụng', N'Định mức ban đầu cho Ghế băng cuối giường Mela.', 'SP027'),
    ('BIEU028', 1, '2026-09-17', N'Đang áp dụng', N'Định mức ban đầu cho Bàn cạnh sofa Taro.', 'SP028'),
    ('BIEU029', 1, '2026-09-18', N'Đang áp dụng', N'Định mức ban đầu cho Tủ trang trí Kira.', 'SP029'),
    ('BIEU030', 1, '2026-09-18', N'Đang áp dụng', N'Định mức ban đầu cho Kệ đa năng Sumi.', 'SP030');

-- NHU CẦU MUA
INSERT INTO dbo.NHUCAUMUA (MaNhuCau, NgayLap, TrangThai, GhiChu, MaDHK, MaNV) VALUES
    ('NC001', '2026-09-28', N'Đã xác nhận', N'Tính vật tư cho 500 cái Sofa 3 chỗ Milano.', 'DHK001', 'NV001'),
    ('NC002', '2026-09-29', N'Đã xác nhận', N'Tính vật tư cho 800 cái Sofa góc chữ L Verona.', 'DHK002', 'NV002'),
    ('NC003', '2026-09-30', N'Đã xác nhận', N'Tính vật tư cho 300 cái Ghế armchair Luna.', 'DHK003', 'NV003'),
    ('NC004', '2026-10-01', N'Đã xác nhận', N'Tính vật tư cho 250 cái Ghế thư giãn Oslo.', 'DHK004', 'NV004'),
    ('NC005', '2026-10-02', N'Đã xác nhận', N'Tính vật tư cho 1200 cái Sofa bed Roma.', 'DHK005', 'NV005'),
    ('NC006', '2026-10-03', N'Đã xác nhận', N'Tính vật tư cho 450 cái Bàn trà Nordic.', 'DHK006', 'NV006'),
    ('NC007', '2026-10-04', N'Đã xác nhận', N'Tính vật tư cho 600 cái Bàn ăn 4 ghế Sora.', 'DHK007', 'NV007'),
    ('NC008', '2026-10-05', N'Đã xác nhận', N'Tính vật tư cho 350 cái Bàn ăn 6 ghế Kyoto.', 'DHK008', 'NV008'),
    ('NC009', '2026-10-06', N'Đã xác nhận', N'Tính vật tư cho 240 cái Ghế ăn Hana.', 'DHK009', 'NV001'),
    ('NC010', '2026-10-07', N'Đã xác nhận', N'Tính vật tư cho 480 cái Ghế bar Miso.', 'DHK010', 'NV002'),
    ('NC011', '2026-10-08', N'Đã xác nhận', N'Tính vật tư cho 150 cái Giường 1m6 Aurora.', 'DHK011', 'NV003'),
    ('NC012', '2026-10-09', N'Đã xác nhận', N'Tính vật tư cho 280 cái Giường 1m8 Vienna.', 'DHK012', 'NV004'),
    ('NC013', '2026-10-10', N'Đã xác nhận', N'Tính vật tư cho 720 cái Tủ đầu giường Nara.', 'DHK013', 'NV005'),
    ('NC014', '2026-10-11', N'Đã xác nhận', N'Tính vật tư cho 160 cái Tủ áo 2 cánh Mia.', 'DHK014', 'NV006'),
    ('NC015', '2026-10-13', N'Đã xác nhận', N'Tính vật tư cho 400 cái Tủ áo 3 cánh Noah.', 'DHK015', 'NV007'),
    ('NC016', '2026-10-14', N'Đã xác nhận', N'Tính vật tư cho 260 cái Kệ tivi Lumo.', 'DHK016', 'NV008'),
    ('NC017', '2026-10-15', N'Đã xác nhận', N'Tính vật tư cho 550 cái Kệ sách 5 tầng Aki.', 'DHK017', 'NV001'),
    ('NC018', '2026-10-16', N'Đã xác nhận', N'Tính vật tư cho 180 cái Bàn làm việc Eira.', 'DHK018', 'NV002'),
    ('NC019', '2026-10-17', N'Đã xác nhận', N'Tính vật tư cho 320 cái Bàn trang điểm Livia.', 'DHK019', 'NV003'),
    ('NC020', '2026-10-18', N'Đã xác nhận', N'Tính vật tư cho 640 cái Tủ giày 3 tầng Rina.', 'DHK020', 'NV004'),
    ('NC021', '2026-10-19', N'Đã xác nhận', N'Tính vật tư cho 200 bộ Tủ bếp dưới Module A.', 'DHK021', 'NV005'),
    ('NC022', '2026-10-20', N'Đã xác nhận', N'Tính vật tư cho 360 bộ Tủ bếp treo Module B.', 'DHK022', 'NV006'),
    ('NC023', '2026-10-21', N'Đã xác nhận', N'Tính vật tư cho 450 cái Tủ hồ sơ 2 cánh.', 'DHK023', 'NV007'),
    ('NC024', '2026-10-22', N'Đã xác nhận', N'Tính vật tư cho 500 cái Hộc tủ di động 3 ngăn.', 'DHK024', 'NV008'),
    ('NC025', '2026-10-23', N'Đã xác nhận', N'Tính vật tư cho 300 cái Bàn console Elio.', 'DHK025', 'NV001'),
    ('NC026', '2026-10-24', N'Đã xác nhận', N'Tính vật tư cho 280 cái Đôn sofa Pino.', 'DHK026', 'NV002'),
    ('NC027', '2026-10-25', N'Đã xác nhận', N'Tính vật tư cho 600 cái Ghế băng cuối giường Mela.', 'DHK027', 'NV003'),
    ('NC028', '2026-10-26', N'Đã xác nhận', N'Tính vật tư cho 240 cái Bàn cạnh sofa Taro.', 'DHK028', 'NV004'),
    ('NC029', '2026-10-27', N'Đã xác nhận', N'Tính vật tư cho 180 cái Tủ trang trí Kira.', 'DHK029', 'NV005'),
    ('NC030', '2026-10-28', N'Đã xác nhận', N'Tính vật tư cho 320 cái Kệ đa năng Sumi.', 'DHK030', 'NV006'),
    ('NC031', '2026-11-09', N'Đã xác nhận', N'Chưa phân bổ đặt mua. Tính vật tư cho 240 cái Sofa 3 chỗ Milano; 600 cái Ghế ăn Hana.', 'DHK031', 'NV001'),
    ('NC032', '2026-11-10', N'Đã xác nhận', N'Chưa phân bổ đặt mua. Tính vật tư cho 320 cái Ghế armchair Luna; 200 cái Bàn trà Nordic.', 'DHK032', 'NV002');

-- CHI TIẾT ĐƠN HÀNG KHÁCH
INSERT INTO dbo.CHITIETDONHANGKHACH (MaDHK, MaSP, SoLuongDat) VALUES
    ('DHK001', 'SP001', 500),
    ('DHK002', 'SP002', 800),
    ('DHK003', 'SP003', 300),
    ('DHK004', 'SP004', 250),
    ('DHK005', 'SP005', 1200),
    ('DHK006', 'SP006', 450),
    ('DHK007', 'SP007', 600),
    ('DHK008', 'SP008', 350),
    ('DHK009', 'SP009', 240),
    ('DHK010', 'SP010', 480),
    ('DHK011', 'SP011', 150),
    ('DHK012', 'SP012', 280),
    ('DHK013', 'SP013', 720),
    ('DHK014', 'SP014', 160),
    ('DHK015', 'SP015', 400),
    ('DHK016', 'SP016', 260),
    ('DHK017', 'SP017', 550),
    ('DHK018', 'SP018', 180),
    ('DHK019', 'SP019', 320),
    ('DHK020', 'SP020', 640),
    ('DHK021', 'SP021', 200),
    ('DHK022', 'SP022', 360),
    ('DHK023', 'SP023', 450),
    ('DHK024', 'SP024', 500),
    ('DHK025', 'SP025', 300),
    ('DHK026', 'SP026', 280),
    ('DHK027', 'SP027', 600),
    ('DHK028', 'SP028', 240),
    ('DHK029', 'SP029', 180),
    ('DHK030', 'SP030', 320),
    ('DHK031', 'SP001', 240),
    ('DHK031', 'SP009', 600),
    ('DHK032', 'SP003', 320),
    ('DHK032', 'SP006', 200),
    ('DHK033', 'SP013', 480),
    ('DHK033', 'SP014', 160),
    ('DHK034', 'SP007', 250),
    ('DHK034', 'SP008', 300);

-- CHI TIẾT BOM
INSERT INTO dbo.CHITIETDINHMUC (MaDinhMuc, MaNVL, SoLuongSuDung) VALUES
    ('BIEU001', 'NVL001', 1.35),
    ('BIEU001', 'NVL031', 0.43),
    ('BIEU001', 'NVL041', 2.80),
    ('BIEU001', 'NVL051', 8.00),
    ('BIEU031', 'NVL001', 1.39),
    ('BIEU031', 'NVL031', 0.44),
    ('BIEU031', 'NVL041', 2.80),
    ('BIEU031', 'NVL051', 8.00),
    ('BIEU002', 'NVL002', 1.50),
    ('BIEU002', 'NVL032', 0.51),
    ('BIEU002', 'NVL042', 3.10),
    ('BIEU002', 'NVL052', 10.00),
    ('BIEU032', 'NVL002', 1.55),
    ('BIEU032', 'NVL032', 0.53),
    ('BIEU032', 'NVL042', 3.10),
    ('BIEU032', 'NVL052', 10.00),
    ('BIEU003', 'NVL003', 1.65),
    ('BIEU003', 'NVL033', 0.35),
    ('BIEU003', 'NVL043', 3.40),
    ('BIEU003', 'NVL053', 12.00),
    ('BIEU033', 'NVL003', 1.70),
    ('BIEU033', 'NVL033', 0.36),
    ('BIEU033', 'NVL043', 3.40),
    ('BIEU033', 'NVL053', 12.00),
    ('BIEU004', 'NVL004', 1.20),
    ('BIEU004', 'NVL034', 0.43),
    ('BIEU004', 'NVL044', 3.70),
    ('BIEU004', 'NVL054', 6.00),
    ('BIEU034', 'NVL004', 1.24),
    ('BIEU034', 'NVL034', 0.44),
    ('BIEU034', 'NVL044', 3.70),
    ('BIEU034', 'NVL054', 6.00),
    ('BIEU005', 'NVL005', 1.35),
    ('BIEU005', 'NVL035', 0.51),
    ('BIEU005', 'NVL045', 2.50),
    ('BIEU005', 'NVL055', 8.00),
    ('BIEU035', 'NVL005', 1.39),
    ('BIEU035', 'NVL035', 0.53),
    ('BIEU035', 'NVL045', 2.50),
    ('BIEU035', 'NVL055', 8.00),
    ('BIEU006', 'NVL006', 1.50),
    ('BIEU006', 'NVL036', 0.35),
    ('BIEU006', 'NVL046', 2.80),
    ('BIEU006', 'NVL056', 10.00),
    ('BIEU036', 'NVL006', 1.55),
    ('BIEU036', 'NVL036', 0.36),
    ('BIEU036', 'NVL046', 2.80),
    ('BIEU036', 'NVL056', 10.00),
    ('BIEU007', 'NVL007', 1.65),
    ('BIEU007', 'NVL037', 0.43),
    ('BIEU007', 'NVL047', 3.10),
    ('BIEU007', 'NVL057', 12.00),
    ('BIEU037', 'NVL007', 1.70),
    ('BIEU037', 'NVL037', 0.44),
    ('BIEU037', 'NVL047', 3.10),
    ('BIEU037', 'NVL057', 12.00),
    ('BIEU008', 'NVL008', 1.20),
    ('BIEU008', 'NVL038', 0.51),
    ('BIEU008', 'NVL048', 3.40),
    ('BIEU008', 'NVL058', 6.00),
    ('BIEU038', 'NVL008', 1.24),
    ('BIEU038', 'NVL038', 0.53),
    ('BIEU038', 'NVL048', 3.40),
    ('BIEU038', 'NVL058', 6.00),
    ('BIEU009', 'NVL009', 1.35),
    ('BIEU009', 'NVL039', 0.35),
    ('BIEU009', 'NVL049', 3.70),
    ('BIEU009', 'NVL059', 8.00),
    ('BIEU039', 'NVL009', 1.39),
    ('BIEU039', 'NVL039', 0.36),
    ('BIEU039', 'NVL049', 3.70),
    ('BIEU039', 'NVL059', 8.00),
    ('BIEU010', 'NVL010', 1.50),
    ('BIEU010', 'NVL040', 0.43),
    ('BIEU010', 'NVL050', 2.50),
    ('BIEU010', 'NVL060', 10.00),
    ('BIEU040', 'NVL010', 1.55),
    ('BIEU040', 'NVL040', 0.44),
    ('BIEU040', 'NVL050', 2.50),
    ('BIEU040', 'NVL060', 10.00),
    ('BIEU011', 'NVL011', 1.65),
    ('BIEU011', 'NVL031', 0.51),
    ('BIEU011', 'NVL041', 2.80),
    ('BIEU011', 'NVL051', 12.00),
    ('BIEU012', 'NVL012', 1.20),
    ('BIEU012', 'NVL032', 0.35),
    ('BIEU012', 'NVL042', 3.10),
    ('BIEU012', 'NVL052', 6.00),
    ('BIEU013', 'NVL013', 1.35),
    ('BIEU013', 'NVL033', 0.43),
    ('BIEU013', 'NVL043', 3.40),
    ('BIEU013', 'NVL053', 8.00),
    ('BIEU014', 'NVL014', 1.50),
    ('BIEU014', 'NVL034', 0.51),
    ('BIEU014', 'NVL044', 3.70),
    ('BIEU014', 'NVL054', 10.00),
    ('BIEU015', 'NVL015', 1.65),
    ('BIEU015', 'NVL035', 0.35),
    ('BIEU015', 'NVL045', 2.50),
    ('BIEU015', 'NVL055', 12.00),
    ('BIEU016', 'NVL016', 1.20),
    ('BIEU016', 'NVL036', 0.43),
    ('BIEU016', 'NVL046', 2.80),
    ('BIEU016', 'NVL056', 6.00),
    ('BIEU017', 'NVL017', 1.35),
    ('BIEU017', 'NVL037', 0.51),
    ('BIEU017', 'NVL047', 3.10),
    ('BIEU017', 'NVL057', 8.00),
    ('BIEU018', 'NVL018', 1.50),
    ('BIEU018', 'NVL038', 0.35),
    ('BIEU018', 'NVL048', 3.40),
    ('BIEU018', 'NVL058', 10.00),
    ('BIEU019', 'NVL019', 1.65),
    ('BIEU019', 'NVL039', 0.43),
    ('BIEU019', 'NVL049', 3.70),
    ('BIEU019', 'NVL059', 12.00),
    ('BIEU020', 'NVL020', 1.20),
    ('BIEU020', 'NVL040', 0.51),
    ('BIEU020', 'NVL050', 2.50),
    ('BIEU020', 'NVL060', 6.00),
    ('BIEU021', 'NVL021', 1.35),
    ('BIEU021', 'NVL031', 0.35),
    ('BIEU021', 'NVL041', 2.80),
    ('BIEU021', 'NVL051', 8.00),
    ('BIEU022', 'NVL022', 1.50),
    ('BIEU022', 'NVL032', 0.43),
    ('BIEU022', 'NVL042', 3.10),
    ('BIEU022', 'NVL052', 10.00),
    ('BIEU023', 'NVL023', 1.65),
    ('BIEU023', 'NVL033', 0.51),
    ('BIEU023', 'NVL043', 3.40),
    ('BIEU023', 'NVL053', 12.00),
    ('BIEU024', 'NVL024', 1.20),
    ('BIEU024', 'NVL034', 0.35),
    ('BIEU024', 'NVL044', 3.70),
    ('BIEU024', 'NVL054', 6.00),
    ('BIEU025', 'NVL025', 1.35),
    ('BIEU025', 'NVL035', 0.43),
    ('BIEU025', 'NVL045', 2.50),
    ('BIEU025', 'NVL055', 8.00),
    ('BIEU026', 'NVL026', 1.50),
    ('BIEU026', 'NVL036', 0.51),
    ('BIEU026', 'NVL046', 2.80),
    ('BIEU026', 'NVL056', 10.00),
    ('BIEU027', 'NVL027', 1.65),
    ('BIEU027', 'NVL037', 0.35),
    ('BIEU027', 'NVL047', 3.10),
    ('BIEU027', 'NVL057', 12.00),
    ('BIEU028', 'NVL028', 1.20),
    ('BIEU028', 'NVL038', 0.43),
    ('BIEU028', 'NVL048', 3.40),
    ('BIEU028', 'NVL058', 6.00),
    ('BIEU029', 'NVL029', 1.35),
    ('BIEU029', 'NVL039', 0.51),
    ('BIEU029', 'NVL049', 3.70),
    ('BIEU029', 'NVL059', 8.00),
    ('BIEU030', 'NVL030', 1.50),
    ('BIEU030', 'NVL040', 0.35),
    ('BIEU030', 'NVL050', 2.50),
    ('BIEU030', 'NVL060', 10.00);

-- BIỂU DÙNG ĐỂ LẬP NHU CẦU
INSERT INTO dbo.NHUCAUDINHMUC (MaNhuCau, MaDinhMuc) VALUES
    ('NC001', 'BIEU031'),
    ('NC002', 'BIEU032'),
    ('NC003', 'BIEU033'),
    ('NC004', 'BIEU034'),
    ('NC005', 'BIEU035'),
    ('NC006', 'BIEU036'),
    ('NC007', 'BIEU037'),
    ('NC008', 'BIEU038'),
    ('NC009', 'BIEU039'),
    ('NC010', 'BIEU040'),
    ('NC011', 'BIEU011'),
    ('NC012', 'BIEU012'),
    ('NC013', 'BIEU013'),
    ('NC014', 'BIEU014'),
    ('NC015', 'BIEU015'),
    ('NC016', 'BIEU016'),
    ('NC017', 'BIEU017'),
    ('NC018', 'BIEU018'),
    ('NC019', 'BIEU019'),
    ('NC020', 'BIEU020'),
    ('NC021', 'BIEU021'),
    ('NC022', 'BIEU022'),
    ('NC023', 'BIEU023'),
    ('NC024', 'BIEU024'),
    ('NC025', 'BIEU025'),
    ('NC026', 'BIEU026'),
    ('NC027', 'BIEU027'),
    ('NC028', 'BIEU028'),
    ('NC029', 'BIEU029'),
    ('NC030', 'BIEU030'),
    ('NC031', 'BIEU031'),
    ('NC031', 'BIEU039'),
    ('NC032', 'BIEU033'),
    ('NC032', 'BIEU036');

-- CHI TIẾT NHU CẦU MUA
-- Nhu cầu theo BOM giữ phần lẻ; cần mua làm tròn lên sau khi trừ lượng dư.
INSERT INTO dbo.CHITIETNHUCAUMUA (MaNhuCau, MaNVL, SoLuongTheoNhuCau, SoLuongDuSuDung, SoLuongCanMua) VALUES
    ('NC001', 'NVL001', 695.00, 0.00, 695.00),
    ('NC001', 'NVL031', 220.00, 0.00, 220.00),
    ('NC001', 'NVL041', 1400.00, 0.00, 1400.00),
    ('NC001', 'NVL051', 4000.00, 0.00, 4000.00),
    ('NC002', 'NVL002', 1240.00, 0.00, 1240.00),
    ('NC002', 'NVL032', 424.00, 0.00, 424.00),
    ('NC002', 'NVL042', 2480.00, 0.00, 2480.00),
    ('NC002', 'NVL052', 8000.00, 0.00, 8000.00),
    ('NC003', 'NVL003', 510.00, 0.00, 510.00),
    ('NC003', 'NVL033', 108.00, 0.00, 108.00),
    ('NC003', 'NVL043', 1020.00, 0.00, 1020.00),
    ('NC003', 'NVL053', 3600.00, 0.00, 3600.00),
    ('NC004', 'NVL004', 310.00, 0.00, 310.00),
    ('NC004', 'NVL034', 110.00, 0.00, 110.00),
    ('NC004', 'NVL044', 925.00, 0.00, 925.00),
    ('NC004', 'NVL054', 1500.00, 0.00, 1500.00),
    ('NC005', 'NVL005', 1668.00, 0.00, 1668.00),
    ('NC005', 'NVL035', 636.00, 0.00, 636.00),
    ('NC005', 'NVL045', 3000.00, 0.00, 3000.00),
    ('NC005', 'NVL055', 9600.00, 0.00, 9600.00),
    ('NC006', 'NVL006', 697.50, 0.00, 698.00),
    ('NC006', 'NVL036', 162.00, 0.00, 162.00),
    ('NC006', 'NVL046', 1260.00, 0.00, 1260.00),
    ('NC006', 'NVL056', 4500.00, 0.00, 4500.00),
    ('NC007', 'NVL007', 1020.00, 0.00, 1020.00),
    ('NC007', 'NVL037', 264.00, 0.00, 264.00),
    ('NC007', 'NVL047', 1860.00, 0.00, 1860.00),
    ('NC007', 'NVL057', 7200.00, 0.00, 7200.00),
    ('NC008', 'NVL008', 434.00, 0.00, 434.00),
    ('NC008', 'NVL038', 185.50, 0.00, 186.00),
    ('NC008', 'NVL048', 1190.00, 0.00, 1190.00),
    ('NC008', 'NVL058', 2100.00, 0.00, 2100.00),
    ('NC009', 'NVL009', 333.60, 0.00, 334.00),
    ('NC009', 'NVL039', 86.40, 0.00, 87.00),
    ('NC009', 'NVL049', 888.00, 0.00, 888.00),
    ('NC009', 'NVL059', 1920.00, 0.00, 1920.00),
    ('NC010', 'NVL010', 744.00, 0.00, 744.00),
    ('NC010', 'NVL040', 211.20, 0.00, 212.00),
    ('NC010', 'NVL050', 1200.00, 0.00, 1200.00),
    ('NC010', 'NVL060', 4800.00, 0.00, 4800.00),
    ('NC011', 'NVL011', 247.50, 0.00, 248.00),
    ('NC011', 'NVL031', 76.50, 0.00, 77.00),
    ('NC011', 'NVL041', 420.00, 0.00, 420.00),
    ('NC011', 'NVL051', 1800.00, 0.00, 1800.00),
    ('NC012', 'NVL012', 336.00, 0.00, 336.00),
    ('NC012', 'NVL032', 98.00, 0.00, 98.00),
    ('NC012', 'NVL042', 868.00, 0.00, 868.00),
    ('NC012', 'NVL052', 1680.00, 0.00, 1680.00),
    ('NC013', 'NVL013', 972.00, 0.00, 972.00),
    ('NC013', 'NVL033', 309.60, 0.00, 310.00),
    ('NC013', 'NVL043', 2448.00, 0.00, 2448.00),
    ('NC013', 'NVL053', 5760.00, 0.00, 5760.00),
    ('NC014', 'NVL014', 240.00, 0.00, 240.00),
    ('NC014', 'NVL034', 81.60, 0.00, 82.00),
    ('NC014', 'NVL044', 592.00, 0.00, 592.00),
    ('NC014', 'NVL054', 1600.00, 0.00, 1600.00),
    ('NC015', 'NVL015', 660.00, 0.00, 660.00),
    ('NC015', 'NVL035', 140.00, 0.00, 140.00),
    ('NC015', 'NVL045', 1000.00, 0.00, 1000.00),
    ('NC015', 'NVL055', 4800.00, 0.00, 4800.00),
    ('NC016', 'NVL016', 312.00, 15.60, 297.00),
    ('NC016', 'NVL036', 111.80, 0.00, 112.00),
    ('NC016', 'NVL046', 728.00, 0.00, 728.00),
    ('NC016', 'NVL056', 1560.00, 0.00, 1560.00),
    ('NC017', 'NVL017', 742.50, 0.00, 743.00),
    ('NC017', 'NVL037', 280.50, 0.00, 281.00),
    ('NC017', 'NVL047', 1705.00, 0.00, 1705.00),
    ('NC017', 'NVL057', 4400.00, 0.00, 4400.00),
    ('NC018', 'NVL018', 270.00, 0.00, 270.00),
    ('NC018', 'NVL038', 63.00, 0.00, 63.00),
    ('NC018', 'NVL048', 612.00, 0.00, 612.00),
    ('NC018', 'NVL058', 1800.00, 0.00, 1800.00),
    ('NC019', 'NVL019', 528.00, 0.00, 528.00),
    ('NC019', 'NVL039', 137.60, 0.00, 138.00),
    ('NC019', 'NVL049', 1184.00, 0.00, 1184.00),
    ('NC019', 'NVL059', 3840.00, 0.00, 3840.00),
    ('NC020', 'NVL020', 768.00, 38.40, 730.00),
    ('NC020', 'NVL040', 326.40, 0.00, 327.00),
    ('NC020', 'NVL050', 1600.00, 0.00, 1600.00),
    ('NC020', 'NVL060', 3840.00, 0.00, 3840.00),
    ('NC021', 'NVL021', 270.00, 0.00, 270.00),
    ('NC021', 'NVL031', 70.00, 0.00, 70.00),
    ('NC021', 'NVL041', 560.00, 0.00, 560.00),
    ('NC021', 'NVL051', 1600.00, 0.00, 1600.00),
    ('NC022', 'NVL022', 540.00, 0.00, 540.00),
    ('NC022', 'NVL032', 154.80, 0.00, 155.00),
    ('NC022', 'NVL042', 1116.00, 0.00, 1116.00),
    ('NC022', 'NVL052', 3600.00, 0.00, 3600.00),
    ('NC023', 'NVL023', 742.50, 0.00, 743.00),
    ('NC023', 'NVL033', 229.50, 0.00, 230.00),
    ('NC023', 'NVL043', 1530.00, 0.00, 1530.00),
    ('NC023', 'NVL053', 5400.00, 0.00, 5400.00),
    ('NC024', 'NVL024', 600.00, 0.00, 600.00),
    ('NC024', 'NVL034', 175.00, 0.00, 175.00),
    ('NC024', 'NVL044', 1850.00, 0.00, 1850.00),
    ('NC024', 'NVL054', 3000.00, 0.00, 3000.00),
    ('NC025', 'NVL025', 405.00, 0.00, 405.00),
    ('NC025', 'NVL035', 129.00, 0.00, 129.00),
    ('NC025', 'NVL045', 750.00, 0.00, 750.00),
    ('NC025', 'NVL055', 2400.00, 0.00, 2400.00),
    ('NC026', 'NVL026', 420.00, 0.00, 420.00),
    ('NC026', 'NVL036', 142.80, 0.00, 143.00),
    ('NC026', 'NVL046', 784.00, 0.00, 784.00),
    ('NC026', 'NVL056', 2800.00, 0.00, 2800.00),
    ('NC027', 'NVL027', 990.00, 0.00, 990.00),
    ('NC027', 'NVL037', 210.00, 0.00, 210.00),
    ('NC027', 'NVL047', 1860.00, 0.00, 1860.00),
    ('NC027', 'NVL057', 7200.00, 0.00, 7200.00),
    ('NC028', 'NVL028', 288.00, 0.00, 288.00),
    ('NC028', 'NVL038', 103.20, 0.00, 104.00),
    ('NC028', 'NVL048', 816.00, 0.00, 816.00),
    ('NC028', 'NVL058', 1440.00, 0.00, 1440.00),
    ('NC029', 'NVL029', 243.00, 0.00, 243.00),
    ('NC029', 'NVL039', 91.80, 0.00, 92.00),
    ('NC029', 'NVL049', 666.00, 0.00, 666.00),
    ('NC029', 'NVL059', 1440.00, 0.00, 1440.00),
    ('NC030', 'NVL030', 480.00, 0.00, 480.00),
    ('NC030', 'NVL040', 112.00, 0.00, 112.00),
    ('NC030', 'NVL050', 800.00, 0.00, 800.00),
    ('NC030', 'NVL060', 3200.00, 0.00, 3200.00),
    ('NC031', 'NVL001', 333.60, 0.00, 334.00),
    ('NC031', 'NVL009', 834.00, 0.00, 834.00),
    ('NC031', 'NVL031', 105.60, 0.00, 106.00),
    ('NC031', 'NVL039', 216.00, 0.00, 216.00),
    ('NC031', 'NVL041', 672.00, 0.00, 672.00),
    ('NC031', 'NVL049', 2220.00, 0.00, 2220.00),
    ('NC031', 'NVL051', 1920.00, 0.00, 1920.00),
    ('NC031', 'NVL059', 4800.00, 0.00, 4800.00),
    ('NC032', 'NVL003', 544.00, 0.00, 544.00),
    ('NC032', 'NVL006', 310.00, 0.00, 310.00),
    ('NC032', 'NVL033', 115.20, 0.00, 116.00),
    ('NC032', 'NVL036', 72.00, 0.00, 72.00),
    ('NC032', 'NVL043', 1088.00, 0.00, 1088.00),
    ('NC032', 'NVL046', 560.00, 0.00, 560.00),
    ('NC032', 'NVL053', 3840.00, 0.00, 3840.00),
    ('NC032', 'NVL056', 2000.00, 0.00, 2000.00);

-- YÊU CẦU MẪU
INSERT INTO dbo.YEUCAUMAU (MaYeuCauMau, NgayYeuCau, YeuCauMau, TrangThai, MaNCC, MaNVL, MaNV) VALUES
    ('YCM0001', '2026-09-03', N'Gửi mẫu Ván MDF chống ẩm (1220x2440x18 mm); kiểm tra độ dày, độ phẳng và tình trạng mép ván.', N'Đã xác nhận', 'NCC001', 'NVL001', 'NV001'),
    ('YCM0002', '2026-09-04', N'Gửi mẫu Keo sữa (Can 20 kg); kiểm tra độ đồng nhất và khả năng bám dính trên gỗ.', N'Đã xác nhận', 'NCC001', 'NVL031', 'NV001'),
    ('YCM0003', '2026-09-04', N'Gửi mẫu Thùng carton 5 lớp (1200x800x600 mm); kiểm tra kích thước, số lớp và độ nguyên vẹn của thùng.', N'Đã xác nhận', 'NCC001', 'NVL041', 'NV001'),
    ('YCM0004', '2026-09-05', N'Gửi mẫu Bulong M6 (M6x40 mm); kiểm tra đường kính, chiều dài và tình trạng ren.', N'Đã xác nhận', 'NCC001', 'NVL051', 'NV001'),
    ('YCM0005', '2026-09-05', N'Gửi mẫu Ván MDF thường (1220x2440x18 mm); kiểm tra độ dày, độ phẳng và độ nguyên vẹn bề mặt.', N'Đã xác nhận', 'NCC002', 'NVL002', 'NV002'),
    ('YCM0006', '2026-09-06', N'Gửi mẫu Keo phun (Can 18 kg); kiểm tra khả năng phun đều và bám dính trên mút, vải.', N'Đã xác nhận', 'NCC002', 'NVL032', 'NV002'),
    ('YCM0007', '2026-09-06', N'Gửi mẫu Màng PE quấn hàng (Khổ 50 cm); kiểm tra khổ màng và tình trạng rách.', N'Đã xác nhận', 'NCC002', 'NVL042', 'NV002'),
    ('YCM0008', '2026-09-07', N'Gửi mẫu Ecu M6 (M6); kiểm tra cỡ ren và khả năng lắp với bulong.', N'Đã xác nhận', 'NCC002', 'NVL052', 'NV002'),
    ('YCM0009', '2026-09-07', N'Gửi mẫu Ván plywood (1220x2440x18 mm); kiểm tra độ dày, độ phẳng và tình trạng tách lớp.', N'Đã xác nhận', 'NCC003', 'NVL003', 'NV003'),
    ('YCM0010', '2026-09-08', N'Gửi mẫu Keo hotmelt (Dạng hạt); kiểm tra độ đồng nhất của hạt và khả năng kết dính.', N'Đã xác nhận', 'NCC003', 'NVL033', 'NV003'),
    ('YCM0011', '2026-09-08', N'Gửi mẫu Xốp EPE (Dày 2 mm); kiểm tra độ dày và tình trạng rách xốp.', N'Đã xác nhận', 'NCC003', 'NVL043', 'NV003'),
    ('YCM0012', '2026-09-09', N'Gửi mẫu Long đền M6 (M6); kiểm tra kích thước lỗ và độ phẳng.', N'Đã xác nhận', 'NCC003', 'NVL053', 'NV003'),
    ('YCM0013', '2026-09-09', N'Gửi mẫu Ván PB phủ melamine (1220x2440x18 mm); kiểm tra màu lớp phủ, độ phẳng và tình trạng bong lớp melamine.', N'Đã xác nhận', 'NCC004', 'NVL004', 'NV004'),
    ('YCM0014', '2026-09-10', N'Gửi mẫu Chỉ may polyester (Cuộn 5000 m); kiểm tra màu chỉ, độ bền và chiều dài cuộn.', N'Đã xác nhận', 'NCC004', 'NVL034', 'NV004'),
    ('YCM0015', '2026-09-10', N'Gửi mẫu Túi PE (1200x800 mm); kiểm tra kích thước túi và đường hàn mép.', N'Đã xác nhận', 'NCC004', 'NVL044', 'NV004'),
    ('YCM0016', '2026-09-11', N'Gửi mẫu Vít gỗ 4x40 (4x40 mm); kiểm tra đường kính, chiều dài và ren vít.', N'Đã xác nhận', 'NCC004', 'NVL054', 'NV004'),
    ('YCM0017', '2026-09-11', N'Gửi mẫu Gỗ cao su ghép (1220x2440x18 mm); kiểm tra độ phẳng, đường ghép và vết nứt.', N'Đã xác nhận', 'NCC005', 'NVL005', 'NV005'),
    ('YCM0018', '2026-09-12', N'Gửi mẫu Khóa kéo (Số 5); kiểm tra kích cỡ răng và khả năng đóng mở.', N'Đã xác nhận', 'NCC005', 'NVL035', 'NV005'),
    ('YCM0019', '2026-09-12', N'Gửi mẫu Dây đai PP (12 mm); kiểm tra bề rộng, độ bền và tình trạng đứt gãy.', N'Đã xác nhận', 'NCC005', 'NVL045', 'NV005'),
    ('YCM0020', '2026-09-13', N'Gửi mẫu Vít gỗ 4x60 (4x60 mm); kiểm tra đường kính, chiều dài và ren vít.', N'Đã xác nhận', 'NCC005', 'NVL055', 'NV005'),
    ('YCM0021', '2026-09-13', N'Gửi mẫu Gỗ thông ghép (1220x2440x18 mm); kiểm tra độ thẳng, cong vênh và vết nứt.', N'Đã xác nhận', 'NCC006', 'NVL006', 'NV006'),
    ('YCM0022', '2026-09-14', N'Gửi mẫu Dây viền sofa (8 mm); kiểm tra đường kính, màu sắc và độ đồng đều.', N'Đã xác nhận', 'NCC006', 'NVL036', 'NV006'),
    ('YCM0023', '2026-09-14', N'Gửi mẫu Tem nhãn sản phẩm (100x70 mm); kiểm tra kích thước và độ rõ nội dung in.', N'Đã xác nhận', 'NCC006', 'NVL046', 'NV006'),
    ('YCM0024', '2026-09-15', N'Gửi mẫu Bản lề giảm chấn (35 mm); kiểm tra đường kính chén bản lề và khả năng đóng êm.', N'Đã xác nhận', 'NCC006', 'NVL056', 'NV006'),
    ('YCM0025', '2026-09-15', N'Gửi mẫu Gỗ keo ghép (1220x2440x18 mm); kiểm tra độ phẳng và độ kín đường ghép.', N'Đã xác nhận', 'NCC007', 'NVL007', 'NV007'),
    ('YCM0026', '2026-09-03', N'Gửi mẫu Giấy nhám (P240); kiểm tra cấp hạt và tình trạng bề mặt nhám.', N'Đã xác nhận', 'NCC007', 'NVL037', 'NV007'),
    ('YCM0027', '2026-09-04', N'Gửi mẫu Pallet gỗ (1000x1200 mm); kiểm tra kích thước, độ chắc và vết nứt.', N'Đã xác nhận', 'NCC007', 'NVL047', 'NV007'),
    ('YCM0028', '2026-09-04', N'Gửi mẫu Ray bi 3 tầng (400 mm); kiểm tra chiều dài ray và khả năng trượt.', N'Đã xác nhận', 'NCC007', 'NVL057', 'NV007'),
    ('YCM0029', '2026-09-05', N'Gửi mẫu Ván veneer sồi (1220x2440x18 mm); kiểm tra màu sắc, vân sồi và độ bám lớp veneer.', N'Đã xác nhận', 'NCC008', 'NVL008', 'NV008'),
    ('YCM0030', '2026-09-05', N'Gửi mẫu Sơn PU (Bộ 18 kg); kiểm tra màu màng sơn, độ bám và độ đồng đều.', N'Đã xác nhận', 'NCC008', 'NVL038', 'NV008'),
    ('YCM0031', '2026-09-06', N'Gửi mẫu Nẹp góc carton (50x50x1000 mm); kiểm tra kích thước và độ cứng nẹp.', N'Đã xác nhận', 'NCC008', 'NVL048', 'NV008'),
    ('YCM0032', '2026-09-06', N'Gửi mẫu Chân tăng chỉnh (M8x50 mm); kiểm tra cỡ ren, chiều dài và khả năng điều chỉnh.', N'Đã xác nhận', 'NCC008', 'NVL058', 'NV008'),
    ('YCM0033', '2026-09-07', N'Gửi mẫu Ván veneer óc chó (1220x2440x18 mm); kiểm tra màu sắc, vân óc chó và độ bám lớp veneer.', N'Đã xác nhận', 'NCC009', 'NVL009', 'NV001'),
    ('YCM0034', '2026-09-07', N'Gửi mẫu Dung môi pha sơn (Can 18 lít); kiểm tra độ trong và khả năng hòa tan trong hệ sơn.', N'Đã xác nhận', 'NCC009', 'NVL039', 'NV001'),
    ('YCM0035', '2026-09-08', N'Gửi mẫu Băng keo đóng gói (48 mm x 100 yd); kiểm tra khổ băng và độ bám dính.', N'Đã xác nhận', 'NCC009', 'NVL049', 'NV001'),
    ('YCM0036', '2026-09-08', N'Gửi mẫu Nút nhựa bịt chân (Phi 25 mm); kiểm tra đường kính và độ khít khi lắp.', N'Đã xác nhận', 'NCC009', 'NVL059', 'NV001'),
    ('YCM0037', '2026-09-09', N'Gửi mẫu Ván HDF (1220x2440x12 mm); kiểm tra độ dày và tình trạng sứt mép.', N'Đã xác nhận', 'NCC010', 'NVL010', 'NV002'),
    ('YCM0038', '2026-09-09', N'Gửi mẫu Màu stain (Can 5 lít); kiểm tra màu hoàn thiện trên mẫu gỗ.', N'Đã xác nhận', 'NCC010', 'NVL040', 'NV002'),
    ('YCM0039', '2026-09-10', N'Gửi mẫu Túi hút ẩm (50 g); kiểm tra khối lượng gói và độ kín bao.', N'Đã xác nhận', 'NCC010', 'NVL050', 'NV002'),
    ('YCM0040', '2026-09-10', N'Gửi mẫu Đệm cao su chống trượt (30x30x3 mm); kiểm tra kích thước, độ dày và độ bám.', N'Đã xác nhận', 'NCC010', 'NVL060', 'NV002'),
    ('YCM0041', '2026-09-11', N'Gửi mẫu Mút D25 (Khổ 1.6x2.0 m, dày 10 cm); kiểm tra độ dày và độ đàn hồi.', N'Đã xác nhận', 'NCC011', 'NVL011', 'NV003'),
    ('YCM0042', '2026-09-11', N'Gửi mẫu Keo sữa (Can 20 kg); kiểm tra độ đồng nhất và khả năng bám dính trên gỗ.', N'Đã xác nhận', 'NCC011', 'NVL031', 'NV003'),
    ('YCM0043', '2026-09-12', N'Gửi mẫu Thùng carton 5 lớp (1200x800x600 mm); kiểm tra kích thước, số lớp và độ nguyên vẹn của thùng.', N'Đã xác nhận', 'NCC011', 'NVL041', 'NV003'),
    ('YCM0044', '2026-09-12', N'Gửi mẫu Bulong M6 (M6x40 mm); kiểm tra đường kính, chiều dài và tình trạng ren.', N'Đã xác nhận', 'NCC011', 'NVL051', 'NV003'),
    ('YCM0045', '2026-09-13', N'Gửi mẫu Mút D30 (Khổ 1.6x2.0 m, dày 10 cm); kiểm tra độ dày và độ đàn hồi.', N'Đã xác nhận', 'NCC012', 'NVL012', 'NV004'),
    ('YCM0046', '2026-09-13', N'Gửi mẫu Keo phun (Can 18 kg); kiểm tra khả năng phun đều và bám dính trên mút, vải.', N'Đã xác nhận', 'NCC012', 'NVL032', 'NV004'),
    ('YCM0047', '2026-09-14', N'Gửi mẫu Màng PE quấn hàng (Khổ 50 cm); kiểm tra khổ màng và tình trạng rách.', N'Đã xác nhận', 'NCC012', 'NVL042', 'NV004'),
    ('YCM0048', '2026-09-14', N'Gửi mẫu Ecu M6 (M6); kiểm tra cỡ ren và khả năng lắp với bulong.', N'Đã xác nhận', 'NCC012', 'NVL052', 'NV004'),
    ('YCM0049', '2026-09-15', N'Gửi mẫu Mút D40 (Khổ 1.6x2.0 m, dày 10 cm); kiểm tra độ dày và độ đàn hồi.', N'Đã xác nhận', 'NCC013', 'NVL013', 'NV005'),
    ('YCM0050', '2026-09-15', N'Gửi mẫu Keo hotmelt (Dạng hạt); kiểm tra độ đồng nhất của hạt và khả năng kết dính.', N'Đã xác nhận', 'NCC013', 'NVL033', 'NV005'),
    ('YCM0051', '2026-09-03', N'Gửi mẫu Xốp EPE (Dày 2 mm); kiểm tra độ dày và tình trạng rách xốp.', N'Đã xác nhận', 'NCC013', 'NVL043', 'NV005'),
    ('YCM0052', '2026-09-04', N'Gửi mẫu Long đền M6 (M6); kiểm tra kích thước lỗ và độ phẳng.', N'Đã xác nhận', 'NCC013', 'NVL053', 'NV005'),
    ('YCM0053', '2026-09-04', N'Gửi mẫu Bông gòn polyester (Khổ 1.5 m); kiểm tra độ tơi và độ đồng đều của bông.', N'Đã xác nhận', 'NCC014', 'NVL014', 'NV006'),
    ('YCM0054', '2026-09-05', N'Gửi mẫu Chỉ may polyester (Cuộn 5000 m); kiểm tra màu chỉ, độ bền và chiều dài cuộn.', N'Đã xác nhận', 'NCC014', 'NVL034', 'NV006'),
    ('YCM0055', '2026-09-05', N'Gửi mẫu Túi PE (1200x800 mm); kiểm tra kích thước túi và đường hàn mép.', N'Đã xác nhận', 'NCC014', 'NVL044', 'NV006'),
    ('YCM0056', '2026-09-06', N'Gửi mẫu Vít gỗ 4x40 (4x40 mm); kiểm tra đường kính, chiều dài và ren vít.', N'Đã xác nhận', 'NCC014', 'NVL054', 'NV006'),
    ('YCM0057', '2026-09-06', N'Gửi mẫu Vải polyester (Khổ 1.5 m); kiểm tra màu sắc, khổ vải và lỗi dệt.', N'Đã xác nhận', 'NCC015', 'NVL015', 'NV007'),
    ('YCM0058', '2026-09-07', N'Gửi mẫu Khóa kéo (Số 5); kiểm tra kích cỡ răng và khả năng đóng mở.', N'Đã xác nhận', 'NCC015', 'NVL035', 'NV007'),
    ('YCM0059', '2026-09-07', N'Gửi mẫu Dây đai PP (12 mm); kiểm tra bề rộng, độ bền và tình trạng đứt gãy.', N'Đã xác nhận', 'NCC015', 'NVL045', 'NV007'),
    ('YCM0060', '2026-09-08', N'Gửi mẫu Vít gỗ 4x60 (4x60 mm); kiểm tra đường kính, chiều dài và ren vít.', N'Đã xác nhận', 'NCC015', 'NVL055', 'NV007'),
    ('YCM0061', '2026-09-08', N'Gửi mẫu Vải nỉ (Khổ 1.5 m); kiểm tra màu sắc, khổ vải và bề mặt nỉ.', N'Đã xác nhận', 'NCC016', 'NVL016', 'NV008'),
    ('YCM0062', '2026-09-09', N'Gửi mẫu Dây viền sofa (8 mm); kiểm tra đường kính, màu sắc và độ đồng đều.', N'Đã xác nhận', 'NCC016', 'NVL036', 'NV008'),
    ('YCM0063', '2026-09-09', N'Gửi mẫu Tem nhãn sản phẩm (100x70 mm); kiểm tra kích thước và độ rõ nội dung in.', N'Đã xác nhận', 'NCC016', 'NVL046', 'NV008'),
    ('YCM0064', '2026-09-10', N'Gửi mẫu Bản lề giảm chấn (35 mm); kiểm tra đường kính chén bản lề và khả năng đóng êm.', N'Đã xác nhận', 'NCC016', 'NVL056', 'NV008'),
    ('YCM0065', '2026-09-10', N'Gửi mẫu Vải bố (Khổ 1.5 m); kiểm tra màu sắc, khổ vải và mật độ dệt.', N'Đã xác nhận', 'NCC017', 'NVL017', 'NV001'),
    ('YCM0066', '2026-09-11', N'Gửi mẫu Giấy nhám (P240); kiểm tra cấp hạt và tình trạng bề mặt nhám.', N'Đã xác nhận', 'NCC017', 'NVL037', 'NV001'),
    ('YCM0067', '2026-09-11', N'Gửi mẫu Pallet gỗ (1000x1200 mm); kiểm tra kích thước, độ chắc và vết nứt.', N'Đã xác nhận', 'NCC017', 'NVL047', 'NV001'),
    ('YCM0068', '2026-09-12', N'Gửi mẫu Ray bi 3 tầng (400 mm); kiểm tra chiều dài ray và khả năng trượt.', N'Đã xác nhận', 'NCC017', 'NVL057', 'NV001'),
    ('YCM0069', '2026-09-12', N'Gửi mẫu Da PU (Khổ 1.4 m); kiểm tra màu sắc, khổ và tình trạng bong tróc.', N'Đã xác nhận', 'NCC018', 'NVL018', 'NV002'),
    ('YCM0070', '2026-09-13', N'Gửi mẫu Sơn PU (Bộ 18 kg); kiểm tra màu màng sơn, độ bám và độ đồng đều.', N'Đã xác nhận', 'NCC018', 'NVL038', 'NV002'),
    ('YCM0071', '2026-09-13', N'Gửi mẫu Nẹp góc carton (50x50x1000 mm); kiểm tra kích thước và độ cứng nẹp.', N'Đã xác nhận', 'NCC018', 'NVL048', 'NV002'),
    ('YCM0072', '2026-09-14', N'Gửi mẫu Chân tăng chỉnh (M8x50 mm); kiểm tra cỡ ren, chiều dài và khả năng điều chỉnh.', N'Đã xác nhận', 'NCC018', 'NVL058', 'NV002'),
    ('YCM0073', '2026-09-14', N'Gửi mẫu Da microfiber (Khổ 1.4 m); kiểm tra màu sắc, khổ và tình trạng xước bề mặt.', N'Đã xác nhận', 'NCC019', 'NVL019', 'NV003'),
    ('YCM0074', '2026-09-15', N'Gửi mẫu Dung môi pha sơn (Can 18 lít); kiểm tra độ trong và khả năng hòa tan trong hệ sơn.', N'Đã xác nhận', 'NCC019', 'NVL039', 'NV003'),
    ('YCM0075', '2026-09-15', N'Gửi mẫu Băng keo đóng gói (48 mm x 100 yd); kiểm tra khổ băng và độ bám dính.', N'Đã xác nhận', 'NCC019', 'NVL049', 'NV003'),
    ('YCM0076', '2026-09-03', N'Gửi mẫu Nút nhựa bịt chân (Phi 25 mm); kiểm tra đường kính và độ khít khi lắp.', N'Đã xác nhận', 'NCC019', 'NVL059', 'NV003'),
    ('YCM0077', '2026-09-04', N'Gửi mẫu Vải nhung (Khổ 1.5 m); kiểm tra màu sắc, khổ và chiều tuyết vải.', N'Đã xác nhận', 'NCC020', 'NVL020', 'NV004'),
    ('YCM0078', '2026-09-04', N'Gửi mẫu Màu stain (Can 5 lít); kiểm tra màu hoàn thiện trên mẫu gỗ.', N'Đã xác nhận', 'NCC020', 'NVL040', 'NV004'),
    ('YCM0079', '2026-09-05', N'Gửi mẫu Túi hút ẩm (50 g); kiểm tra khối lượng gói và độ kín bao.', N'Đã xác nhận', 'NCC020', 'NVL050', 'NV004'),
    ('YCM0080', '2026-09-05', N'Gửi mẫu Đệm cao su chống trượt (30x30x3 mm); kiểm tra kích thước, độ dày và độ bám.', N'Đã xác nhận', 'NCC020', 'NVL060', 'NV004'),
    ('YCM0081', '2026-09-06', N'Gửi mẫu Lò xo ziczac (3.8 mm); kiểm tra đường kính dây, hình dạng và độ đàn hồi.', N'Đã xác nhận', 'NCC021', 'NVL021', 'NV005'),
    ('YCM0082', '2026-09-06', N'Gửi mẫu Keo sữa (Can 20 kg); kiểm tra độ đồng nhất và khả năng bám dính trên gỗ.', N'Đã xác nhận', 'NCC021', 'NVL031', 'NV005'),
    ('YCM0083', '2026-09-07', N'Gửi mẫu Thùng carton 5 lớp (1200x800x600 mm); kiểm tra kích thước, số lớp và độ nguyên vẹn của thùng.', N'Đã xác nhận', 'NCC021', 'NVL041', 'NV005'),
    ('YCM0084', '2026-09-07', N'Gửi mẫu Bulong M6 (M6x40 mm); kiểm tra đường kính, chiều dài và tình trạng ren.', N'Đã xác nhận', 'NCC021', 'NVL051', 'NV005'),
    ('YCM0085', '2026-09-08', N'Gửi mẫu Dây đai thun sofa (70 mm); kiểm tra bề rộng và độ đàn hồi của đai.', N'Đã xác nhận', 'NCC022', 'NVL022', 'NV006'),
    ('YCM0086', '2026-09-08', N'Gửi mẫu Keo phun (Can 18 kg); kiểm tra khả năng phun đều và bám dính trên mút, vải.', N'Đã xác nhận', 'NCC022', 'NVL032', 'NV006'),
    ('YCM0087', '2026-09-09', N'Gửi mẫu Màng PE quấn hàng (Khổ 50 cm); kiểm tra khổ màng và tình trạng rách.', N'Đã xác nhận', 'NCC022', 'NVL042', 'NV006'),
    ('YCM0088', '2026-09-09', N'Gửi mẫu Ecu M6 (M6); kiểm tra cỡ ren và khả năng lắp với bulong.', N'Đã xác nhận', 'NCC022', 'NVL052', 'NV006'),
    ('YCM0089', '2026-09-10', N'Gửi mẫu Chân sofa sắt sơn tĩnh điện (Cao 120 mm); kiểm tra chiều cao, lớp sơn và độ ổn định.', N'Đã xác nhận', 'NCC023', 'NVL023', 'NV007'),
    ('YCM0090', '2026-09-10', N'Gửi mẫu Keo hotmelt (Dạng hạt); kiểm tra độ đồng nhất của hạt và khả năng kết dính.', N'Đã xác nhận', 'NCC023', 'NVL033', 'NV007'),
    ('YCM0091', '2026-09-11', N'Gửi mẫu Xốp EPE (Dày 2 mm); kiểm tra độ dày và tình trạng rách xốp.', N'Đã xác nhận', 'NCC023', 'NVL043', 'NV007'),
    ('YCM0092', '2026-09-11', N'Gửi mẫu Long đền M6 (M6); kiểm tra kích thước lỗ và độ phẳng.', N'Đã xác nhận', 'NCC023', 'NVL053', 'NV007'),
    ('YCM0093', '2026-09-12', N'Gửi mẫu Chân sofa gỗ cao su (Cao 120 mm); kiểm tra chiều cao, độ phẳng đáy và vết nứt.', N'Đã xác nhận', 'NCC024', 'NVL024', 'NV008'),
    ('YCM0094', '2026-09-12', N'Gửi mẫu Chỉ may polyester (Cuộn 5000 m); kiểm tra màu chỉ, độ bền và chiều dài cuộn.', N'Đã xác nhận', 'NCC024', 'NVL034', 'NV008'),
    ('YCM0095', '2026-09-13', N'Gửi mẫu Túi PE (1200x800 mm); kiểm tra kích thước túi và đường hàn mép.', N'Đã xác nhận', 'NCC024', 'NVL044', 'NV008'),
    ('YCM0096', '2026-09-13', N'Gửi mẫu Vít gỗ 4x40 (4x40 mm); kiểm tra đường kính, chiều dài và ren vít.', N'Đã xác nhận', 'NCC024', 'NVL054', 'NV008'),
    ('YCM0097', '2026-09-14', N'Gửi mẫu Ray trượt ngăn kéo (350 mm); kiểm tra chiều dài ray và khả năng trượt.', N'Đã xác nhận', 'NCC025', 'NVL025', 'NV001'),
    ('YCM0098', '2026-09-14', N'Gửi mẫu Khóa kéo (Số 5); kiểm tra kích cỡ răng và khả năng đóng mở.', N'Đã xác nhận', 'NCC025', 'NVL035', 'NV001'),
    ('YCM0099', '2026-09-15', N'Gửi mẫu Dây đai PP (12 mm); kiểm tra bề rộng, độ bền và tình trạng đứt gãy.', N'Đã xác nhận', 'NCC025', 'NVL045', 'NV001'),
    ('YCM0100', '2026-09-15', N'Gửi mẫu Vít gỗ 4x60 (4x60 mm); kiểm tra đường kính, chiều dài và ren vít.', N'Đã xác nhận', 'NCC025', 'NVL055', 'NV001'),
    ('YCM0101', '2026-09-03', N'Gửi mẫu Bản lề lá (75 mm); kiểm tra kích thước và độ linh hoạt của bản lề.', N'Đã xác nhận', 'NCC026', 'NVL026', 'NV002'),
    ('YCM0102', '2026-09-04', N'Gửi mẫu Dây viền sofa (8 mm); kiểm tra đường kính, màu sắc và độ đồng đều.', N'Đã xác nhận', 'NCC026', 'NVL036', 'NV002'),
    ('YCM0103', '2026-09-04', N'Gửi mẫu Tem nhãn sản phẩm (100x70 mm); kiểm tra kích thước và độ rõ nội dung in.', N'Đã xác nhận', 'NCC026', 'NVL046', 'NV002'),
    ('YCM0104', '2026-09-05', N'Gửi mẫu Bản lề giảm chấn (35 mm); kiểm tra đường kính chén bản lề và khả năng đóng êm.', N'Đã xác nhận', 'NCC026', 'NVL056', 'NV002'),
    ('YCM0105', '2026-09-05', N'Gửi mẫu Tay nắm tủ hợp kim (128 mm); kiểm tra khoảng cách lỗ lắp và bề mặt tay nắm.', N'Đã xác nhận', 'NCC027', 'NVL027', 'NV003'),
    ('YCM0106', '2026-09-06', N'Gửi mẫu Giấy nhám (P240); kiểm tra cấp hạt và tình trạng bề mặt nhám.', N'Đã xác nhận', 'NCC027', 'NVL037', 'NV003'),
    ('YCM0107', '2026-09-06', N'Gửi mẫu Pallet gỗ (1000x1200 mm); kiểm tra kích thước, độ chắc và vết nứt.', N'Đã xác nhận', 'NCC027', 'NVL047', 'NV003'),
    ('YCM0108', '2026-09-07', N'Gửi mẫu Ray bi 3 tầng (400 mm); kiểm tra chiều dài ray và khả năng trượt.', N'Đã xác nhận', 'NCC027', 'NVL057', 'NV003'),
    ('YCM0109', '2026-09-07', N'Gửi mẫu Vít tự khoan (4x25 mm); kiểm tra đường kính, chiều dài và ren vít.', N'Đã xác nhận', 'NCC028', 'NVL028', 'NV004'),
    ('YCM0110', '2026-09-08', N'Gửi mẫu Sơn PU (Bộ 18 kg); kiểm tra màu màng sơn, độ bám và độ đồng đều.', N'Đã xác nhận', 'NCC028', 'NVL038', 'NV004'),
    ('YCM0111', '2026-09-08', N'Gửi mẫu Nẹp góc carton (50x50x1000 mm); kiểm tra kích thước và độ cứng nẹp.', N'Đã xác nhận', 'NCC028', 'NVL048', 'NV004'),
    ('YCM0112', '2026-09-09', N'Gửi mẫu Chân tăng chỉnh (M8x50 mm); kiểm tra cỡ ren, chiều dài và khả năng điều chỉnh.', N'Đã xác nhận', 'NCC028', 'NVL058', 'NV004'),
    ('YCM0113', '2026-09-09', N'Gửi mẫu Đinh U bọc nệm (10 mm); kiểm tra chiều dài chân đinh và tình trạng gỉ.', N'Chờ nhận mẫu', 'NCC029', 'NVL029', 'NV005'),
    ('YCM0114', '2026-09-10', N'Gửi mẫu Dung môi pha sơn (Can 18 lít); kiểm tra độ trong và khả năng hòa tan trong hệ sơn.', N'Chờ xác nhận', 'NCC029', 'NVL039', 'NV005'),
    ('YCM0115', '2026-09-10', N'Gửi mẫu Băng keo đóng gói (48 mm x 100 yd); kiểm tra khổ băng và độ bám dính.', N'Đã xác nhận', 'NCC029', 'NVL049', 'NV005'),
    ('YCM0116', '2026-09-11', N'Gửi mẫu Nút nhựa bịt chân (Phi 25 mm); kiểm tra đường kính và độ khít khi lắp.', N'Đã xác nhận', 'NCC029', 'NVL059', 'NV005'),
    ('YCM0117', '2026-09-11', N'Gửi mẫu Ke góc thép (40x40 mm); kiểm tra kích thước, lỗ bắt vít và độ vuông góc.', N'Đã xác nhận', 'NCC030', 'NVL030', 'NV006'),
    ('YCM0118', '2026-09-12', N'Gửi mẫu Màu stain (Can 5 lít); kiểm tra màu hoàn thiện trên mẫu gỗ.', N'Đã xác nhận', 'NCC030', 'NVL040', 'NV006'),
    ('YCM0119', '2026-09-12', N'Gửi mẫu Túi hút ẩm (50 g); kiểm tra khối lượng gói và độ kín bao.', N'Đã xác nhận', 'NCC030', 'NVL050', 'NV006'),
    ('YCM0120', '2026-09-13', N'Gửi mẫu Đệm cao su chống trượt (30x30x3 mm); kiểm tra kích thước, độ dày và độ bám.', N'Đã xác nhận', 'NCC030', 'NVL060', 'NV006');

-- MẪU NGUYÊN VẬT LIỆU
INSERT INTO dbo.MAUNGUYENVATLIEU (MaMau, LanGuiMau, NgayNhanMau, NgayXacNhan, KetQuaXacNhan, NoiDungPhanHoi, MaYeuCauMau, MaNV) VALUES
    ('MAU0001', 1, '2026-09-05', '2026-09-05', N'Không đạt', N'Ván bị cong, không đạt độ phẳng. Đề nghị khắc phục và gửi lại mẫu.', 'YCM0001', 'NV009'),
    ('MAU0002', 2, '2026-09-07', '2026-09-07', N'Đạt', N'Mẫu gửi lại đạt yêu cầu về độ dày, độ phẳng và tình trạng mép ván.', 'YCM0001', 'NV009'),
    ('MAU0003', 1, '2026-09-05', '2026-09-06', N'Không đạt', N'Keo bám dính không đạt yêu cầu. Đề nghị khắc phục và gửi lại mẫu.', 'YCM0002', 'NV010'),
    ('MAU0004', 2, '2026-09-07', '2026-09-08', N'Đạt', N'Mẫu gửi lại đạt yêu cầu về độ đồng nhất và khả năng bám dính trên gỗ.', 'YCM0002', 'NV010'),
    ('MAU0005', 1, '2026-09-06', '2026-09-06', N'Không đạt', N'Thùng bị móp hoặc rách. Đề nghị khắc phục và gửi lại mẫu.', 'YCM0003', 'NV011'),
    ('MAU0006', 2, '2026-09-08', '2026-09-08', N'Đạt', N'Mẫu gửi lại đạt yêu cầu về kích thước, số lớp và độ nguyên vẹn của thùng.', 'YCM0003', 'NV011'),
    ('MAU0007', 1, '2026-09-06', '2026-09-07', N'Không đạt', N'Ren bulong bị lỗi. Đề nghị khắc phục và gửi lại mẫu.', 'YCM0004', 'NV012'),
    ('MAU0008', 2, '2026-09-08', '2026-09-09', N'Đạt', N'Mẫu gửi lại đạt yêu cầu về đường kính, chiều dài và tình trạng ren.', 'YCM0004', 'NV012'),
    ('MAU0009', 1, '2026-09-07', '2026-09-07', N'Không đạt', N'Bề mặt ván bị sứt mép. Đề nghị khắc phục và gửi lại mẫu.', 'YCM0005', 'NV013'),
    ('MAU0010', 2, '2026-09-09', '2026-09-09', N'Đạt', N'Mẫu gửi lại đạt yêu cầu về độ dày, độ phẳng và độ nguyên vẹn bề mặt.', 'YCM0005', 'NV013'),
    ('MAU0011', 1, '2026-09-07', '2026-09-08', N'Không đạt', N'Keo phun không đều. Đề nghị khắc phục và gửi lại mẫu.', 'YCM0006', 'NV009'),
    ('MAU0012', 2, '2026-09-09', '2026-09-10', N'Đạt', N'Mẫu gửi lại đạt yêu cầu về khả năng phun đều và bám dính trên mút, vải.', 'YCM0006', 'NV009'),
    ('MAU0013', 1, '2026-09-08', '2026-09-08', N'Không đạt', N'Màng PE bị rách. Đề nghị khắc phục và gửi lại mẫu.', 'YCM0007', 'NV010'),
    ('MAU0014', 2, '2026-09-10', '2026-09-10', N'Đạt', N'Mẫu gửi lại đạt yêu cầu về khổ màng và tình trạng rách.', 'YCM0007', 'NV010'),
    ('MAU0015', 1, '2026-09-08', '2026-09-09', N'Không đạt', N'Ecu không lắp vừa bulong M6. Đề nghị khắc phục và gửi lại mẫu.', 'YCM0008', 'NV011'),
    ('MAU0016', 2, '2026-09-10', '2026-09-11', N'Đạt', N'Mẫu gửi lại đạt yêu cầu về cỡ ren và khả năng lắp với bulong.', 'YCM0008', 'NV011'),
    ('MAU0017', 1, '2026-09-09', '2026-09-09', N'Không đạt', N'Ván bị tách lớp ở mép. Đề nghị khắc phục và gửi lại mẫu.', 'YCM0009', 'NV012'),
    ('MAU0018', 2, '2026-09-11', '2026-09-11', N'Đạt', N'Mẫu gửi lại đạt yêu cầu về độ dày, độ phẳng và tình trạng tách lớp.', 'YCM0009', 'NV012'),
    ('MAU0019', 1, '2026-09-09', '2026-09-10', N'Không đạt', N'Hạt keo kết dính không đạt yêu cầu. Đề nghị khắc phục và gửi lại mẫu.', 'YCM0010', 'NV013'),
    ('MAU0020', 2, '2026-09-11', '2026-09-12', N'Đạt', N'Mẫu gửi lại đạt yêu cầu về độ đồng nhất của hạt và khả năng kết dính.', 'YCM0010', 'NV013'),
    ('MAU0021', 1, '2026-09-10', '2026-09-10', N'Không đạt', N'Xốp không đủ độ dày. Đề nghị khắc phục và gửi lại mẫu.', 'YCM0011', 'NV009'),
    ('MAU0022', 2, '2026-09-12', '2026-09-12', N'Đạt', N'Mẫu gửi lại đạt yêu cầu về độ dày và tình trạng rách xốp.', 'YCM0011', 'NV009'),
    ('MAU0023', 1, '2026-09-10', '2026-09-11', N'Không đạt', N'Long đền bị cong. Đề nghị khắc phục và gửi lại mẫu.', 'YCM0012', 'NV010'),
    ('MAU0024', 2, '2026-09-12', '2026-09-13', N'Đạt', N'Mẫu gửi lại đạt yêu cầu về kích thước lỗ và độ phẳng.', 'YCM0012', 'NV010'),
    ('MAU0025', 1, '2026-09-11', '2026-09-11', N'Không đạt', N'Lớp phủ melamine bị bong. Đề nghị khắc phục và gửi lại mẫu.', 'YCM0013', 'NV011'),
    ('MAU0026', 2, '2026-09-13', '2026-09-13', N'Đạt', N'Mẫu gửi lại đạt yêu cầu về màu lớp phủ, độ phẳng và tình trạng bong lớp melamine.', 'YCM0013', 'NV011'),
    ('MAU0027', 1, '2026-09-11', '2026-09-12', N'Không đạt', N'Chỉ dễ đứt khi thử may. Đề nghị khắc phục và gửi lại mẫu.', 'YCM0014', 'NV012'),
    ('MAU0028', 2, '2026-09-13', '2026-09-14', N'Đạt', N'Mẫu gửi lại đạt yêu cầu về màu chỉ, độ bền và chiều dài cuộn.', 'YCM0014', 'NV012'),
    ('MAU0029', 1, '2026-09-12', '2026-09-12', N'Không đạt', N'Đường hàn mép túi không kín. Đề nghị khắc phục và gửi lại mẫu.', 'YCM0015', 'NV013'),
    ('MAU0030', 2, '2026-09-14', '2026-09-14', N'Đạt', N'Mẫu gửi lại đạt yêu cầu về kích thước túi và đường hàn mép.', 'YCM0015', 'NV013'),
    ('MAU0031', 1, '2026-09-12', '2026-09-13', N'Không đạt', N'Ren vít bị lỗi. Đề nghị khắc phục và gửi lại mẫu.', 'YCM0016', 'NV009'),
    ('MAU0032', 2, '2026-09-14', '2026-09-15', N'Đạt', N'Mẫu gửi lại đạt yêu cầu về đường kính, chiều dài và ren vít.', 'YCM0016', 'NV009'),
    ('MAU0033', 1, '2026-09-13', '2026-09-13', N'Không đạt', N'Đường ghép gỗ có khe hở. Đề nghị khắc phục và gửi lại mẫu.', 'YCM0017', 'NV010'),
    ('MAU0034', 2, '2026-09-15', '2026-09-15', N'Đạt', N'Mẫu gửi lại đạt yêu cầu về độ phẳng, đường ghép và vết nứt.', 'YCM0017', 'NV010'),
    ('MAU0035', 1, '2026-09-13', '2026-09-14', N'Không đạt', N'Khóa kéo bị kẹt. Đề nghị khắc phục và gửi lại mẫu.', 'YCM0018', 'NV011'),
    ('MAU0036', 2, '2026-09-15', '2026-09-16', N'Đạt', N'Mẫu gửi lại đạt yêu cầu về kích cỡ răng và khả năng đóng mở.', 'YCM0018', 'NV011'),
    ('MAU0037', 1, '2026-09-14', '2026-09-14', N'Không đạt', N'Dây đai bị đứt khi thử. Đề nghị khắc phục và gửi lại mẫu.', 'YCM0019', 'NV012'),
    ('MAU0038', 2, '2026-09-16', '2026-09-16', N'Đạt', N'Mẫu gửi lại đạt yêu cầu về bề rộng, độ bền và tình trạng đứt gãy.', 'YCM0019', 'NV012'),
    ('MAU0039', 1, '2026-09-14', '2026-09-15', N'Không đạt', N'Chiều dài vít không đúng. Đề nghị khắc phục và gửi lại mẫu.', 'YCM0020', 'NV013'),
    ('MAU0040', 2, '2026-09-16', '2026-09-17', N'Đạt', N'Mẫu gửi lại đạt yêu cầu về đường kính, chiều dài và ren vít.', 'YCM0020', 'NV013'),
    ('MAU0041', 1, '2026-09-15', '2026-09-15', N'Đạt', N'Mẫu đạt yêu cầu về độ thẳng, cong vênh và vết nứt.', 'YCM0021', 'NV009'),
    ('MAU0042', 1, '2026-09-15', '2026-09-16', N'Đạt', N'Mẫu đạt yêu cầu về đường kính, màu sắc và độ đồng đều.', 'YCM0022', 'NV010'),
    ('MAU0043', 1, '2026-09-16', '2026-09-16', N'Đạt', N'Mẫu đạt yêu cầu về kích thước và độ rõ nội dung in.', 'YCM0023', 'NV011'),
    ('MAU0044', 1, '2026-09-16', '2026-09-17', N'Đạt', N'Mẫu đạt yêu cầu về đường kính chén bản lề và khả năng đóng êm.', 'YCM0024', 'NV012'),
    ('MAU0045', 1, '2026-09-17', '2026-09-17', N'Đạt', N'Mẫu đạt yêu cầu về độ phẳng và độ kín đường ghép.', 'YCM0025', 'NV013'),
    ('MAU0046', 1, '2026-09-05', '2026-09-05', N'Đạt', N'Mẫu đạt yêu cầu về cấp hạt và tình trạng bề mặt nhám.', 'YCM0026', 'NV009'),
    ('MAU0047', 1, '2026-09-05', '2026-09-06', N'Đạt', N'Mẫu đạt yêu cầu về kích thước, độ chắc và vết nứt.', 'YCM0027', 'NV010'),
    ('MAU0048', 1, '2026-09-06', '2026-09-06', N'Đạt', N'Mẫu đạt yêu cầu về chiều dài ray và khả năng trượt.', 'YCM0028', 'NV011'),
    ('MAU0049', 1, '2026-09-06', '2026-09-07', N'Đạt', N'Mẫu đạt yêu cầu về màu sắc, vân sồi và độ bám lớp veneer.', 'YCM0029', 'NV012'),
    ('MAU0050', 1, '2026-09-07', '2026-09-07', N'Đạt', N'Mẫu đạt yêu cầu về màu màng sơn, độ bám và độ đồng đều.', 'YCM0030', 'NV013'),
    ('MAU0051', 1, '2026-09-07', '2026-09-08', N'Đạt', N'Mẫu đạt yêu cầu về kích thước và độ cứng nẹp.', 'YCM0031', 'NV009'),
    ('MAU0052', 1, '2026-09-08', '2026-09-08', N'Đạt', N'Mẫu đạt yêu cầu về cỡ ren, chiều dài và khả năng điều chỉnh.', 'YCM0032', 'NV010'),
    ('MAU0053', 1, '2026-09-08', '2026-09-09', N'Đạt', N'Mẫu đạt yêu cầu về màu sắc, vân óc chó và độ bám lớp veneer.', 'YCM0033', 'NV011'),
    ('MAU0054', 1, '2026-09-09', '2026-09-09', N'Đạt', N'Mẫu đạt yêu cầu về độ trong và khả năng hòa tan trong hệ sơn.', 'YCM0034', 'NV012'),
    ('MAU0055', 1, '2026-09-09', '2026-09-10', N'Đạt', N'Mẫu đạt yêu cầu về khổ băng và độ bám dính.', 'YCM0035', 'NV013'),
    ('MAU0056', 1, '2026-09-10', '2026-09-10', N'Đạt', N'Mẫu đạt yêu cầu về đường kính và độ khít khi lắp.', 'YCM0036', 'NV009'),
    ('MAU0057', 1, '2026-09-10', '2026-09-11', N'Đạt', N'Mẫu đạt yêu cầu về độ dày và tình trạng sứt mép.', 'YCM0037', 'NV010'),
    ('MAU0058', 1, '2026-09-11', '2026-09-11', N'Đạt', N'Mẫu đạt yêu cầu về màu hoàn thiện trên mẫu gỗ.', 'YCM0038', 'NV011'),
    ('MAU0059', 1, '2026-09-11', '2026-09-12', N'Đạt', N'Mẫu đạt yêu cầu về khối lượng gói và độ kín bao.', 'YCM0039', 'NV012'),
    ('MAU0060', 1, '2026-09-12', '2026-09-12', N'Đạt', N'Mẫu đạt yêu cầu về kích thước, độ dày và độ bám.', 'YCM0040', 'NV013'),
    ('MAU0061', 1, '2026-09-12', '2026-09-13', N'Đạt', N'Mẫu đạt yêu cầu về độ dày và độ đàn hồi.', 'YCM0041', 'NV009'),
    ('MAU0062', 1, '2026-09-13', '2026-09-13', N'Đạt', N'Mẫu đạt yêu cầu về độ đồng nhất và khả năng bám dính trên gỗ.', 'YCM0042', 'NV010'),
    ('MAU0063', 1, '2026-09-13', '2026-09-14', N'Đạt', N'Mẫu đạt yêu cầu về kích thước, số lớp và độ nguyên vẹn của thùng.', 'YCM0043', 'NV011'),
    ('MAU0064', 1, '2026-09-14', '2026-09-14', N'Đạt', N'Mẫu đạt yêu cầu về đường kính, chiều dài và tình trạng ren.', 'YCM0044', 'NV012'),
    ('MAU0065', 1, '2026-09-14', '2026-09-15', N'Đạt', N'Mẫu đạt yêu cầu về độ dày và độ đàn hồi.', 'YCM0045', 'NV013'),
    ('MAU0066', 1, '2026-09-15', '2026-09-15', N'Đạt', N'Mẫu đạt yêu cầu về khả năng phun đều và bám dính trên mút, vải.', 'YCM0046', 'NV009'),
    ('MAU0067', 1, '2026-09-15', '2026-09-16', N'Đạt', N'Mẫu đạt yêu cầu về khổ màng và tình trạng rách.', 'YCM0047', 'NV010'),
    ('MAU0068', 1, '2026-09-16', '2026-09-16', N'Đạt', N'Mẫu đạt yêu cầu về cỡ ren và khả năng lắp với bulong.', 'YCM0048', 'NV011'),
    ('MAU0069', 1, '2026-09-16', '2026-09-17', N'Đạt', N'Mẫu đạt yêu cầu về độ dày và độ đàn hồi.', 'YCM0049', 'NV012'),
    ('MAU0070', 1, '2026-09-17', '2026-09-17', N'Đạt', N'Mẫu đạt yêu cầu về độ đồng nhất của hạt và khả năng kết dính.', 'YCM0050', 'NV013'),
    ('MAU0071', 1, '2026-09-05', '2026-09-05', N'Đạt', N'Mẫu đạt yêu cầu về độ dày và tình trạng rách xốp.', 'YCM0051', 'NV009'),
    ('MAU0072', 1, '2026-09-05', '2026-09-06', N'Đạt', N'Mẫu đạt yêu cầu về kích thước lỗ và độ phẳng.', 'YCM0052', 'NV010'),
    ('MAU0073', 1, '2026-09-06', '2026-09-06', N'Đạt', N'Mẫu đạt yêu cầu về độ tơi và độ đồng đều của bông.', 'YCM0053', 'NV011'),
    ('MAU0074', 1, '2026-09-06', '2026-09-07', N'Đạt', N'Mẫu đạt yêu cầu về màu chỉ, độ bền và chiều dài cuộn.', 'YCM0054', 'NV012'),
    ('MAU0075', 1, '2026-09-07', '2026-09-07', N'Đạt', N'Mẫu đạt yêu cầu về kích thước túi và đường hàn mép.', 'YCM0055', 'NV013'),
    ('MAU0076', 1, '2026-09-07', '2026-09-08', N'Đạt', N'Mẫu đạt yêu cầu về đường kính, chiều dài và ren vít.', 'YCM0056', 'NV009'),
    ('MAU0077', 1, '2026-09-08', '2026-09-08', N'Đạt', N'Mẫu đạt yêu cầu về màu sắc, khổ vải và lỗi dệt.', 'YCM0057', 'NV010'),
    ('MAU0078', 1, '2026-09-08', '2026-09-09', N'Đạt', N'Mẫu đạt yêu cầu về kích cỡ răng và khả năng đóng mở.', 'YCM0058', 'NV011'),
    ('MAU0079', 1, '2026-09-09', '2026-09-09', N'Đạt', N'Mẫu đạt yêu cầu về bề rộng, độ bền và tình trạng đứt gãy.', 'YCM0059', 'NV012'),
    ('MAU0080', 1, '2026-09-09', '2026-09-10', N'Đạt', N'Mẫu đạt yêu cầu về đường kính, chiều dài và ren vít.', 'YCM0060', 'NV013'),
    ('MAU0081', 1, '2026-09-10', '2026-09-10', N'Đạt', N'Mẫu đạt yêu cầu về màu sắc, khổ vải và bề mặt nỉ.', 'YCM0061', 'NV009'),
    ('MAU0082', 1, '2026-09-10', '2026-09-11', N'Đạt', N'Mẫu đạt yêu cầu về đường kính, màu sắc và độ đồng đều.', 'YCM0062', 'NV010'),
    ('MAU0083', 1, '2026-09-11', '2026-09-11', N'Đạt', N'Mẫu đạt yêu cầu về kích thước và độ rõ nội dung in.', 'YCM0063', 'NV011'),
    ('MAU0084', 1, '2026-09-11', '2026-09-12', N'Đạt', N'Mẫu đạt yêu cầu về đường kính chén bản lề và khả năng đóng êm.', 'YCM0064', 'NV012'),
    ('MAU0085', 1, '2026-09-12', '2026-09-12', N'Đạt', N'Mẫu đạt yêu cầu về màu sắc, khổ vải và mật độ dệt.', 'YCM0065', 'NV013'),
    ('MAU0086', 1, '2026-09-12', '2026-09-13', N'Đạt', N'Mẫu đạt yêu cầu về cấp hạt và tình trạng bề mặt nhám.', 'YCM0066', 'NV009'),
    ('MAU0087', 1, '2026-09-13', '2026-09-13', N'Đạt', N'Mẫu đạt yêu cầu về kích thước, độ chắc và vết nứt.', 'YCM0067', 'NV010'),
    ('MAU0088', 1, '2026-09-13', '2026-09-14', N'Đạt', N'Mẫu đạt yêu cầu về chiều dài ray và khả năng trượt.', 'YCM0068', 'NV011'),
    ('MAU0089', 1, '2026-09-14', '2026-09-14', N'Đạt', N'Mẫu đạt yêu cầu về màu sắc, khổ và tình trạng bong tróc.', 'YCM0069', 'NV012'),
    ('MAU0090', 1, '2026-09-14', '2026-09-15', N'Đạt', N'Mẫu đạt yêu cầu về màu màng sơn, độ bám và độ đồng đều.', 'YCM0070', 'NV013'),
    ('MAU0091', 1, '2026-09-15', '2026-09-15', N'Đạt', N'Mẫu đạt yêu cầu về kích thước và độ cứng nẹp.', 'YCM0071', 'NV009'),
    ('MAU0092', 1, '2026-09-15', '2026-09-16', N'Đạt', N'Mẫu đạt yêu cầu về cỡ ren, chiều dài và khả năng điều chỉnh.', 'YCM0072', 'NV010'),
    ('MAU0093', 1, '2026-09-16', '2026-09-16', N'Đạt', N'Mẫu đạt yêu cầu về màu sắc, khổ và tình trạng xước bề mặt.', 'YCM0073', 'NV011'),
    ('MAU0094', 1, '2026-09-16', '2026-09-17', N'Đạt', N'Mẫu đạt yêu cầu về độ trong và khả năng hòa tan trong hệ sơn.', 'YCM0074', 'NV012'),
    ('MAU0095', 1, '2026-09-17', '2026-09-17', N'Đạt', N'Mẫu đạt yêu cầu về khổ băng và độ bám dính.', 'YCM0075', 'NV013'),
    ('MAU0096', 1, '2026-09-05', '2026-09-05', N'Đạt', N'Mẫu đạt yêu cầu về đường kính và độ khít khi lắp.', 'YCM0076', 'NV009'),
    ('MAU0097', 1, '2026-09-05', '2026-09-06', N'Đạt', N'Mẫu đạt yêu cầu về màu sắc, khổ và chiều tuyết vải.', 'YCM0077', 'NV010'),
    ('MAU0098', 1, '2026-09-06', '2026-09-06', N'Đạt', N'Mẫu đạt yêu cầu về màu hoàn thiện trên mẫu gỗ.', 'YCM0078', 'NV011'),
    ('MAU0099', 1, '2026-09-06', '2026-09-07', N'Đạt', N'Mẫu đạt yêu cầu về khối lượng gói và độ kín bao.', 'YCM0079', 'NV012'),
    ('MAU0100', 1, '2026-09-07', '2026-09-07', N'Đạt', N'Mẫu đạt yêu cầu về kích thước, độ dày và độ bám.', 'YCM0080', 'NV013'),
    ('MAU0101', 1, '2026-09-07', '2026-09-08', N'Đạt', N'Mẫu đạt yêu cầu về đường kính dây, hình dạng và độ đàn hồi.', 'YCM0081', 'NV009'),
    ('MAU0102', 1, '2026-09-08', '2026-09-08', N'Đạt', N'Mẫu đạt yêu cầu về độ đồng nhất và khả năng bám dính trên gỗ.', 'YCM0082', 'NV010'),
    ('MAU0103', 1, '2026-09-08', '2026-09-09', N'Đạt', N'Mẫu đạt yêu cầu về kích thước, số lớp và độ nguyên vẹn của thùng.', 'YCM0083', 'NV011'),
    ('MAU0104', 1, '2026-09-09', '2026-09-09', N'Đạt', N'Mẫu đạt yêu cầu về đường kính, chiều dài và tình trạng ren.', 'YCM0084', 'NV012'),
    ('MAU0105', 1, '2026-09-09', '2026-09-10', N'Đạt', N'Mẫu đạt yêu cầu về bề rộng và độ đàn hồi của đai.', 'YCM0085', 'NV013'),
    ('MAU0106', 1, '2026-09-10', '2026-09-10', N'Đạt', N'Mẫu đạt yêu cầu về khả năng phun đều và bám dính trên mút, vải.', 'YCM0086', 'NV009'),
    ('MAU0107', 1, '2026-09-10', '2026-09-11', N'Đạt', N'Mẫu đạt yêu cầu về khổ màng và tình trạng rách.', 'YCM0087', 'NV010'),
    ('MAU0108', 1, '2026-09-11', '2026-09-11', N'Đạt', N'Mẫu đạt yêu cầu về cỡ ren và khả năng lắp với bulong.', 'YCM0088', 'NV011'),
    ('MAU0109', 1, '2026-09-11', '2026-09-12', N'Đạt', N'Mẫu đạt yêu cầu về chiều cao, lớp sơn và độ ổn định.', 'YCM0089', 'NV012'),
    ('MAU0110', 1, '2026-09-12', '2026-09-12', N'Đạt', N'Mẫu đạt yêu cầu về độ đồng nhất của hạt và khả năng kết dính.', 'YCM0090', 'NV013'),
    ('MAU0111', 1, '2026-09-12', '2026-09-13', N'Đạt', N'Mẫu đạt yêu cầu về độ dày và tình trạng rách xốp.', 'YCM0091', 'NV009'),
    ('MAU0112', 1, '2026-09-13', '2026-09-13', N'Đạt', N'Mẫu đạt yêu cầu về kích thước lỗ và độ phẳng.', 'YCM0092', 'NV010'),
    ('MAU0113', 1, '2026-09-13', '2026-09-14', N'Đạt', N'Mẫu đạt yêu cầu về chiều cao, độ phẳng đáy và vết nứt.', 'YCM0093', 'NV011'),
    ('MAU0114', 1, '2026-09-14', '2026-09-14', N'Đạt', N'Mẫu đạt yêu cầu về màu chỉ, độ bền và chiều dài cuộn.', 'YCM0094', 'NV012'),
    ('MAU0115', 1, '2026-09-14', '2026-09-15', N'Đạt', N'Mẫu đạt yêu cầu về kích thước túi và đường hàn mép.', 'YCM0095', 'NV013'),
    ('MAU0116', 1, '2026-09-15', '2026-09-15', N'Đạt', N'Mẫu đạt yêu cầu về đường kính, chiều dài và ren vít.', 'YCM0096', 'NV009'),
    ('MAU0117', 1, '2026-09-15', '2026-09-16', N'Đạt', N'Mẫu đạt yêu cầu về chiều dài ray và khả năng trượt.', 'YCM0097', 'NV010'),
    ('MAU0118', 1, '2026-09-16', '2026-09-16', N'Đạt', N'Mẫu đạt yêu cầu về kích cỡ răng và khả năng đóng mở.', 'YCM0098', 'NV011'),
    ('MAU0119', 1, '2026-09-16', '2026-09-17', N'Đạt', N'Mẫu đạt yêu cầu về bề rộng, độ bền và tình trạng đứt gãy.', 'YCM0099', 'NV012'),
    ('MAU0120', 1, '2026-09-17', '2026-09-17', N'Đạt', N'Mẫu đạt yêu cầu về đường kính, chiều dài và ren vít.', 'YCM0100', 'NV013'),
    ('MAU0121', 1, '2026-09-05', '2026-09-05', N'Đạt', N'Mẫu đạt yêu cầu về kích thước và độ linh hoạt của bản lề.', 'YCM0101', 'NV009'),
    ('MAU0122', 1, '2026-09-05', '2026-09-06', N'Đạt', N'Mẫu đạt yêu cầu về đường kính, màu sắc và độ đồng đều.', 'YCM0102', 'NV010'),
    ('MAU0123', 1, '2026-09-06', '2026-09-06', N'Đạt', N'Mẫu đạt yêu cầu về kích thước và độ rõ nội dung in.', 'YCM0103', 'NV011'),
    ('MAU0124', 1, '2026-09-06', '2026-09-07', N'Đạt', N'Mẫu đạt yêu cầu về đường kính chén bản lề và khả năng đóng êm.', 'YCM0104', 'NV012'),
    ('MAU0125', 1, '2026-09-07', '2026-09-07', N'Đạt', N'Mẫu đạt yêu cầu về khoảng cách lỗ lắp và bề mặt tay nắm.', 'YCM0105', 'NV013'),
    ('MAU0126', 1, '2026-09-07', '2026-09-08', N'Đạt', N'Mẫu đạt yêu cầu về cấp hạt và tình trạng bề mặt nhám.', 'YCM0106', 'NV009'),
    ('MAU0127', 1, '2026-09-08', '2026-09-08', N'Đạt', N'Mẫu đạt yêu cầu về kích thước, độ chắc và vết nứt.', 'YCM0107', 'NV010'),
    ('MAU0128', 1, '2026-09-08', '2026-09-09', N'Đạt', N'Mẫu đạt yêu cầu về chiều dài ray và khả năng trượt.', 'YCM0108', 'NV011'),
    ('MAU0129', 1, '2026-09-09', '2026-09-09', N'Đạt', N'Mẫu đạt yêu cầu về đường kính, chiều dài và ren vít.', 'YCM0109', 'NV012'),
    ('MAU0130', 1, '2026-09-09', '2026-09-10', N'Đạt', N'Mẫu đạt yêu cầu về màu màng sơn, độ bám và độ đồng đều.', 'YCM0110', 'NV013'),
    ('MAU0131', 1, '2026-09-10', '2026-09-10', N'Đạt', N'Mẫu đạt yêu cầu về kích thước và độ cứng nẹp.', 'YCM0111', 'NV009'),
    ('MAU0132', 1, '2026-09-10', '2026-09-11', N'Đạt', N'Mẫu đạt yêu cầu về cỡ ren, chiều dài và khả năng điều chỉnh.', 'YCM0112', 'NV010'),
    ('MAU0135', 1, '2026-09-12', '2026-09-12', N'Đạt', N'Mẫu đạt yêu cầu về khổ băng và độ bám dính.', 'YCM0115', 'NV013'),
    ('MAU0136', 1, '2026-09-12', '2026-09-13', N'Đạt', N'Mẫu đạt yêu cầu về đường kính và độ khít khi lắp.', 'YCM0116', 'NV009'),
    ('MAU0137', 1, '2026-09-13', '2026-09-13', N'Đạt', N'Mẫu đạt yêu cầu về kích thước, lỗ bắt vít và độ vuông góc.', 'YCM0117', 'NV010'),
    ('MAU0138', 1, '2026-09-13', '2026-09-14', N'Đạt', N'Mẫu đạt yêu cầu về màu hoàn thiện trên mẫu gỗ.', 'YCM0118', 'NV011'),
    ('MAU0139', 1, '2026-09-14', '2026-09-14', N'Đạt', N'Mẫu đạt yêu cầu về khối lượng gói và độ kín bao.', 'YCM0119', 'NV012'),
    ('MAU0140', 1, '2026-09-14', '2026-09-15', N'Đạt', N'Mẫu đạt yêu cầu về kích thước, độ dày và độ bám.', 'YCM0120', 'NV013'),
    ('MAU0134', 1, '2026-09-11', NULL, NULL, NULL, 'YCM0114', NULL);

-- BÁO GIÁ NHÀ CUNG CẤP
INSERT INTO dbo.BAOGIANHACUNGCAP (MaGiaMua, DonGia, NgayApDung, NgayKetThuc, GhiChu, MaNCC, MaNVL) VALUES
    ('GM0001', 520000, '2026-09-18', NULL, NULL, 'NCC001', 'NVL001'),
    ('GM0002', 52000, '2026-09-18', NULL, NULL, 'NCC001', 'NVL031'),
    ('GM0003', 42000, '2026-09-18', NULL, NULL, 'NCC001', 'NVL041'),
    ('GM0004', 3200, '2026-09-18', NULL, NULL, 'NCC001', 'NVL051'),
    ('GM0005', 434300, '2026-09-18', NULL, NULL, 'NCC002', 'NVL002'),
    ('GM0006', 89890, '2026-09-18', NULL, NULL, 'NCC002', 'NVL032'),
    ('GM0007', 78780, '2026-09-18', NULL, NULL, 'NCC002', 'NVL042'),
    ('GM0008', 1212, '2026-09-18', NULL, NULL, 'NCC002', 'NVL052'),
    ('GM0009', 703800, '2026-09-18', NULL, NULL, 'NCC003', 'NVL003'),
    ('GM0010', 120360, '2026-09-18', NULL, NULL, 'NCC003', 'NVL033'),
    ('GM0011', 15300, '2026-09-18', NULL, NULL, 'NCC003', 'NVL043'),
    ('GM0012', 663, '2026-09-18', NULL, NULL, 'NCC003', 'NVL053'),
    ('GM0013', 489250, '2026-09-18', NULL, NULL, 'NCC004', 'NVL004'),
    ('GM0014', 78280, '2026-09-18', NULL, NULL, 'NCC004', 'NVL034'),
    ('GM0015', 7725, '2026-09-18', NULL, NULL, 'NCC004', 'NVL044'),
    ('GM0016', 464, '2026-09-18', NULL, NULL, 'NCC004', 'NVL054'),
    ('GM0017', 790400, '2026-09-18', NULL, NULL, 'NCC005', 'NVL005'),
    ('GM0018', 18720, '2026-09-18', NULL, NULL, 'NCC005', 'NVL035'),
    ('GM0019', 130000, '2026-09-18', NULL, NULL, 'NCC005', 'NVL045'),
    ('GM0020', 645, '2026-09-18', NULL, NULL, 'NCC005', 'NVL055'),
    ('GM0021', 820000, '2026-09-18', NULL, NULL, 'NCC006', 'NVL006'),
    ('GM0022', 12000, '2026-09-18', NULL, NULL, 'NCC006', 'NVL036'),
    ('GM0023', 1500, '2026-09-18', NULL, NULL, 'NCC006', 'NVL046'),
    ('GM0024', 48000, '2026-09-18', NULL, NULL, 'NCC006', 'NVL056'),
    ('GM0025', 717100, '2026-09-18', NULL, NULL, 'NCC007', 'NVL007'),
    ('GM0026', 6565, '2026-09-18', NULL, NULL, 'NCC007', 'NVL037'),
    ('GM0027', 186850, '2026-09-18', NULL, NULL, 'NCC007', 'NVL047'),
    ('GM0028', 126250, '2026-09-18', NULL, NULL, 'NCC007', 'NVL057'),
    ('GM0029', 999600, '2026-09-18', NULL, NULL, 'NCC008', 'NVL008'),
    ('GM0030', 137700, '2026-09-18', NULL, NULL, 'NCC008', 'NVL038'),
    ('GM0031', 6324, '2026-09-18', NULL, NULL, 'NCC008', 'NVL048'),
    ('GM0032', 9690, '2026-09-18', NULL, NULL, 'NCC008', 'NVL058'),
    ('GM0033', 1287500, '2026-09-18', NULL, NULL, 'NCC009', 'NVL009'),
    ('GM0034', 70040, '2026-09-18', NULL, NULL, 'NCC009', 'NVL039'),
    ('GM0035', 22660, '2026-09-18', NULL, NULL, 'NCC009', 'NVL049'),
    ('GM0036', 1854, '2026-09-18', NULL, NULL, 'NCC009', 'NVL059'),
    ('GM0037', 634400, '2026-09-18', NULL, NULL, 'NCC010', 'NVL010'),
    ('GM0038', 150800, '2026-09-18', NULL, NULL, 'NCC010', 'NVL040'),
    ('GM0039', 2912, '2026-09-18', NULL, NULL, 'NCC010', 'NVL050'),
    ('GM0040', 2496, '2026-09-18', NULL, NULL, 'NCC010', 'NVL060'),
    ('GM0041', 390000, '2026-09-18', NULL, NULL, 'NCC011', 'NVL011'),
    ('GM0042', 52000, '2026-09-18', NULL, NULL, 'NCC011', 'NVL031'),
    ('GM0043', 42000, '2026-09-18', NULL, NULL, 'NCC011', 'NVL041'),
    ('GM0044', 3200, '2026-09-18', NULL, NULL, 'NCC011', 'NVL051'),
    ('GM0045', 474700, '2026-09-18', NULL, NULL, 'NCC012', 'NVL012'),
    ('GM0046', 89890, '2026-09-18', NULL, NULL, 'NCC012', 'NVL032'),
    ('GM0047', 78780, '2026-09-18', NULL, NULL, 'NCC012', 'NVL042'),
    ('GM0048', 1212, '2026-09-18', NULL, NULL, 'NCC012', 'NVL052'),
    ('GM0049', 601800, '2026-09-18', NULL, NULL, 'NCC013', 'NVL013'),
    ('GM0050', 120360, '2026-09-18', NULL, NULL, 'NCC013', 'NVL033'),
    ('GM0051', 15300, '2026-09-18', NULL, NULL, 'NCC013', 'NVL043'),
    ('GM0052', 663, '2026-09-18', NULL, NULL, 'NCC013', 'NVL053'),
    ('GM0053', 80340, '2026-09-18', NULL, NULL, 'NCC014', 'NVL014'),
    ('GM0054', 78280, '2026-09-18', NULL, NULL, 'NCC014', 'NVL034'),
    ('GM0055', 7725, '2026-09-18', NULL, NULL, 'NCC014', 'NVL044'),
    ('GM0056', 464, '2026-09-18', NULL, NULL, 'NCC014', 'NVL054'),
    ('GM0057', 150800, '2026-09-18', NULL, NULL, 'NCC015', 'NVL015'),
    ('GM0058', 18720, '2026-09-18', NULL, NULL, 'NCC015', 'NVL035'),
    ('GM0059', 130000, '2026-09-18', NULL, NULL, 'NCC015', 'NVL045'),
    ('GM0060', 645, '2026-09-18', NULL, NULL, 'NCC015', 'NVL055'),
    ('GM0061', 128000, '2026-09-18', NULL, NULL, 'NCC016', 'NVL016'),
    ('GM0062', 12000, '2026-09-18', NULL, NULL, 'NCC016', 'NVL036'),
    ('GM0063', 1500, '2026-09-18', NULL, NULL, 'NCC016', 'NVL046'),
    ('GM0064', 48000, '2026-09-18', NULL, NULL, 'NCC016', 'NVL056'),
    ('GM0065', 166650, '2026-09-18', NULL, NULL, 'NCC017', 'NVL017'),
    ('GM0066', 6565, '2026-09-18', NULL, NULL, 'NCC017', 'NVL037'),
    ('GM0067', 186850, '2026-09-18', NULL, NULL, 'NCC017', 'NVL047'),
    ('GM0068', 126250, '2026-09-18', NULL, NULL, 'NCC017', 'NVL057'),
    ('GM0069', 219300, '2026-09-18', NULL, NULL, 'NCC018', 'NVL018'),
    ('GM0070', 137700, '2026-09-18', NULL, NULL, 'NCC018', 'NVL038'),
    ('GM0071', 6324, '2026-09-18', NULL, NULL, 'NCC018', 'NVL048'),
    ('GM0072', 9690, '2026-09-18', NULL, NULL, 'NCC018', 'NVL058'),
    ('GM0073', 375950, '2026-09-18', NULL, NULL, 'NCC019', 'NVL019'),
    ('GM0074', 70040, '2026-09-18', NULL, NULL, 'NCC019', 'NVL039'),
    ('GM0075', 22660, '2026-09-18', NULL, NULL, 'NCC019', 'NVL049'),
    ('GM0076', 1854, '2026-09-18', NULL, NULL, 'NCC019', 'NVL059'),
    ('GM0077', 202800, '2026-09-18', NULL, NULL, 'NCC020', 'NVL020'),
    ('GM0078', 150800, '2026-09-18', NULL, NULL, 'NCC020', 'NVL040'),
    ('GM0079', 2912, '2026-09-18', NULL, NULL, 'NCC020', 'NVL050'),
    ('GM0080', 2496, '2026-09-18', NULL, NULL, 'NCC020', 'NVL060'),
    ('GM0081', 28000, '2026-09-18', NULL, NULL, 'NCC021', 'NVL021'),
    ('GM0082', 52000, '2026-09-18', NULL, NULL, 'NCC021', 'NVL031'),
    ('GM0083', 42000, '2026-09-18', NULL, NULL, 'NCC021', 'NVL041'),
    ('GM0084', 3200, '2026-09-18', NULL, NULL, 'NCC021', 'NVL051'),
    ('GM0085', 34340, '2026-09-18', NULL, NULL, 'NCC022', 'NVL022'),
    ('GM0086', 89890, '2026-09-18', NULL, NULL, 'NCC022', 'NVL032'),
    ('GM0087', 78780, '2026-09-18', NULL, NULL, 'NCC022', 'NVL042'),
    ('GM0088', 1212, '2026-09-18', NULL, NULL, 'NCC022', 'NVL052'),
    ('GM0089', 69360, '2026-09-18', NULL, NULL, 'NCC023', 'NVL023'),
    ('GM0090', 120360, '2026-09-18', NULL, NULL, 'NCC023', 'NVL033'),
    ('GM0091', 15300, '2026-09-18', NULL, NULL, 'NCC023', 'NVL043'),
    ('GM0092', 663, '2026-09-18', NULL, NULL, 'NCC023', 'NVL053'),
    ('GM0093', 53560, '2026-09-18', NULL, NULL, 'NCC024', 'NVL024'),
    ('GM0094', 78280, '2026-09-18', NULL, NULL, 'NCC024', 'NVL034'),
    ('GM0095', 7725, '2026-09-18', NULL, NULL, 'NCC024', 'NVL044'),
    ('GM0096', 464, '2026-09-18', NULL, NULL, 'NCC024', 'NVL054'),
    ('GM0097', 88400, '2026-09-18', NULL, NULL, 'NCC025', 'NVL025'),
    ('GM0098', 18720, '2026-09-18', NULL, NULL, 'NCC025', 'NVL035'),
    ('GM0099', 130000, '2026-09-18', NULL, NULL, 'NCC025', 'NVL045'),
    ('GM0100', 645, '2026-09-18', NULL, NULL, 'NCC025', 'NVL055'),
    ('GM0101', 18000, '2026-09-18', NULL, NULL, 'NCC026', 'NVL026'),
    ('GM0102', 12000, '2026-09-18', NULL, NULL, 'NCC026', 'NVL036'),
    ('GM0103', 1500, '2026-09-18', NULL, NULL, 'NCC026', 'NVL046'),
    ('GM0104', 48000, '2026-09-18', NULL, NULL, 'NCC026', 'NVL056'),
    ('GM0105', 42420, '2026-09-18', NULL, NULL, 'NCC027', 'NVL027'),
    ('GM0106', 6565, '2026-09-18', NULL, NULL, 'NCC027', 'NVL037'),
    ('GM0107', 186850, '2026-09-18', NULL, NULL, 'NCC027', 'NVL047'),
    ('GM0108', 126250, '2026-09-18', NULL, NULL, 'NCC027', 'NVL057'),
    ('GM0109', 96900, '2026-09-18', NULL, NULL, 'NCC028', 'NVL028'),
    ('GM0110', 137700, '2026-09-18', NULL, NULL, 'NCC028', 'NVL038'),
    ('GM0111', 6324, '2026-09-18', NULL, NULL, 'NCC028', 'NVL048'),
    ('GM0112', 9690, '2026-09-18', NULL, NULL, 'NCC028', 'NVL058'),
    ('GM0113', 80340, '2026-09-18', NULL, NULL, 'NCC029', 'NVL029'),
    ('GM0114', 70040, '2026-09-18', NULL, NULL, 'NCC029', 'NVL039'),
    ('GM0115', 22660, '2026-09-18', NULL, NULL, 'NCC029', 'NVL049'),
    ('GM0116', 1854, '2026-09-18', NULL, NULL, 'NCC029', 'NVL059'),
    ('GM0117', 13000, '2026-09-18', NULL, NULL, 'NCC030', 'NVL030'),
    ('GM0118', 150800, '2026-09-18', NULL, NULL, 'NCC030', 'NVL040'),
    ('GM0119', 2912, '2026-09-18', NULL, NULL, 'NCC030', 'NVL050'),
    ('GM0120', 2496, '2026-09-18', NULL, NULL, 'NCC030', 'NVL060');

-- HỢP ĐỒNG MUA
INSERT INTO dbo.HOPDONGMUA (MaHopDong, SoHopDong, LoaiHopDong, NgayKy, NgayHieuLuc, NgayHetHan, DieuKhoanGiaoHang, SoNgayThanhToan, MaNCC) VALUES
    ('HD001', N'HĐMB/001/2026/HWF', N'Hợp đồng nguyên tắc', '2026-09-01', '2026-09-01', '2026-11-30', N'Giao tại kho bên mua theo lịch trên đơn đặt mua đã xác nhận.', 30, 'NCC001'),
    ('HD002', N'HĐMB/002/2026/HWF', N'Hợp đồng nguyên tắc', '2026-09-01', '2026-09-01', '2026-11-30', N'Giao tại kho bên mua theo lịch trên đơn đặt mua đã xác nhận.', 45, 'NCC002'),
    ('HD003', N'HĐMB/003/2026/HWF', N'Hợp đồng mua bán', '2026-09-01', '2026-09-01', '2026-11-30', N'Giao tại kho bên mua theo lịch trên đơn đặt mua đã xác nhận.', 60, 'NCC003'),
    ('HD004', N'HĐMB/004/2026/HWF', N'Hợp đồng nguyên tắc', '2026-09-01', '2026-09-01', '2026-11-30', N'Giao tại kho bên mua theo lịch trên đơn đặt mua đã xác nhận.', 30, 'NCC004'),
    ('HD005', N'HĐMB/005/2026/HWF', N'Hợp đồng nguyên tắc', '2026-09-01', '2026-09-01', '2026-11-30', N'Giao tại kho bên mua theo lịch trên đơn đặt mua đã xác nhận.', 45, 'NCC005'),
    ('HD006', N'HĐMB/006/2026/HWF', N'Hợp đồng mua bán', '2026-09-01', '2026-09-01', '2026-11-30', N'Giao tại kho bên mua theo lịch trên đơn đặt mua đã xác nhận.', 60, 'NCC006'),
    ('HD007', N'HĐMB/007/2026/HWF', N'Hợp đồng nguyên tắc', '2026-09-01', '2026-09-01', '2026-11-30', N'Giao tại kho bên mua theo lịch trên đơn đặt mua đã xác nhận.', 30, 'NCC007'),
    ('HD008', N'HĐMB/008/2026/HWF', N'Hợp đồng nguyên tắc', '2026-09-01', '2026-09-01', '2026-11-30', N'Giao tại kho bên mua theo lịch trên đơn đặt mua đã xác nhận.', 45, 'NCC008'),
    ('HD009', N'HĐMB/009/2026/HWF', N'Hợp đồng mua bán', '2026-09-01', '2026-09-01', '2026-11-30', N'Giao tại kho bên mua theo lịch trên đơn đặt mua đã xác nhận.', 60, 'NCC009'),
    ('HD010', N'HĐMB/010/2026/HWF', N'Hợp đồng nguyên tắc', '2026-09-01', '2026-09-01', '2026-11-30', N'Giao tại kho bên mua theo lịch trên đơn đặt mua đã xác nhận.', 30, 'NCC010'),
    ('HD011', N'HĐMB/011/2026/HWF', N'Hợp đồng nguyên tắc', '2026-09-01', '2026-09-01', '2026-11-30', N'Giao tại kho bên mua theo lịch trên đơn đặt mua đã xác nhận.', 45, 'NCC011'),
    ('HD012', N'HĐMB/012/2026/HWF', N'Hợp đồng mua bán', '2026-09-01', '2026-09-01', '2026-11-30', N'Giao tại kho bên mua theo lịch trên đơn đặt mua đã xác nhận.', 60, 'NCC012'),
    ('HD013', N'HĐMB/013/2026/HWF', N'Hợp đồng nguyên tắc', '2026-09-01', '2026-09-01', '2026-11-30', N'Giao tại kho bên mua theo lịch trên đơn đặt mua đã xác nhận.', 30, 'NCC013'),
    ('HD014', N'HĐMB/014/2026/HWF', N'Hợp đồng nguyên tắc', '2026-09-01', '2026-09-01', '2026-11-30', N'Giao tại kho bên mua theo lịch trên đơn đặt mua đã xác nhận.', 45, 'NCC014'),
    ('HD015', N'HĐMB/015/2026/HWF', N'Hợp đồng mua bán', '2026-09-01', '2026-09-01', '2026-11-30', N'Giao tại kho bên mua theo lịch trên đơn đặt mua đã xác nhận.', 60, 'NCC015'),
    ('HD016', N'HĐMB/016/2026/HWF', N'Hợp đồng nguyên tắc', '2026-09-01', '2026-09-01', '2026-11-30', N'Giao tại kho bên mua theo lịch trên đơn đặt mua đã xác nhận.', 30, 'NCC016'),
    ('HD017', N'HĐMB/017/2026/HWF', N'Hợp đồng nguyên tắc', '2026-09-01', '2026-09-01', '2026-11-30', N'Giao tại kho bên mua theo lịch trên đơn đặt mua đã xác nhận.', 45, 'NCC017'),
    ('HD018', N'HĐMB/018/2026/HWF', N'Hợp đồng mua bán', '2026-09-01', '2026-09-01', '2026-11-30', N'Giao tại kho bên mua theo lịch trên đơn đặt mua đã xác nhận.', 60, 'NCC018'),
    ('HD019', N'HĐMB/019/2026/HWF', N'Hợp đồng nguyên tắc', '2026-09-01', '2026-09-01', '2026-11-30', N'Giao tại kho bên mua theo lịch trên đơn đặt mua đã xác nhận.', 30, 'NCC019'),
    ('HD020', N'HĐMB/020/2026/HWF', N'Hợp đồng nguyên tắc', '2026-09-01', '2026-09-01', '2026-11-30', N'Giao tại kho bên mua theo lịch trên đơn đặt mua đã xác nhận.', 45, 'NCC020'),
    ('HD021', N'HĐMB/021/2026/HWF', N'Hợp đồng mua bán', '2026-09-01', '2026-09-01', '2026-11-30', N'Giao tại kho bên mua theo lịch trên đơn đặt mua đã xác nhận.', 60, 'NCC021'),
    ('HD022', N'HĐMB/022/2026/HWF', N'Hợp đồng nguyên tắc', '2026-09-01', '2026-09-02', '2026-11-30', N'Giao tại kho bên mua theo lịch trên đơn đặt mua đã xác nhận.', 30, 'NCC022'),
    ('HD023', N'HĐMB/023/2026/HWF', N'Hợp đồng nguyên tắc', '2026-09-01', '2026-09-02', '2026-11-30', N'Giao tại kho bên mua theo lịch trên đơn đặt mua đã xác nhận.', 45, 'NCC023'),
    ('HD024', N'HĐMB/024/2026/HWF', N'Hợp đồng mua bán', '2026-09-01', '2026-09-02', '2026-11-30', N'Giao tại kho bên mua theo lịch trên đơn đặt mua đã xác nhận.', 60, 'NCC024'),
    ('HD025', N'HĐMB/025/2026/HWF', N'Hợp đồng nguyên tắc', '2026-09-01', '2026-09-02', '2026-11-30', N'Giao tại kho bên mua theo lịch trên đơn đặt mua đã xác nhận.', 30, 'NCC025'),
    ('HD026', N'HĐMB/026/2026/HWF', N'Hợp đồng nguyên tắc', '2026-09-01', '2026-09-02', '2026-11-30', N'Giao tại kho bên mua theo lịch trên đơn đặt mua đã xác nhận.', 45, 'NCC026'),
    ('HD027', N'HĐMB/027/2026/HWF', N'Hợp đồng mua bán', '2026-09-02', '2026-09-02', '2026-11-30', N'Giao tại kho bên mua theo lịch trên đơn đặt mua đã xác nhận.', 60, 'NCC027'),
    ('HD028', N'HĐMB/028/2026/HWF', N'Hợp đồng nguyên tắc', '2026-09-02', '2026-09-02', '2026-11-30', N'Giao tại kho bên mua theo lịch trên đơn đặt mua đã xác nhận.', 30, 'NCC028'),
    ('HD029', N'HĐMB/029/2026/HWF', N'Hợp đồng nguyên tắc', '2026-09-02', '2026-09-02', '2026-11-30', N'Giao tại kho bên mua theo lịch trên đơn đặt mua đã xác nhận.', 45, 'NCC029'),
    ('HD030', N'HĐMB/030/2026/HWF', N'Hợp đồng mua bán', '2026-09-02', '2026-09-02', '2026-11-30', N'Giao tại kho bên mua theo lịch trên đơn đặt mua đã xác nhận.', 60, 'NCC030');

-- ĐƠN ĐẶT MUA
INSERT INTO dbo.DONDATMUA (MaDonDatMua, NgayLap, NgayGiaoYeuCau, LanTrinh, NgayGuiNCC, TrangThai, GhiChu, MaHopDong, MaNV) VALUES
    ('DDM001', '2026-09-29', '2026-10-08', 1, '2026-09-30', N'Đã gửi NCC', N'Bảo vệ mép ván MDF khi vận chuyển.', 'HD001', 'NV001'),
    ('DDM002', '2026-09-30', '2026-10-09', 1, '2026-10-01', N'Đã gửi NCC', N'Đậy kín bao bì keo phun khi giao hàng.', 'HD002', 'NV002'),
    ('DDM003', '2026-10-01', '2026-10-10', 1, '2026-10-02', N'Đã gửi NCC', N'Đóng gói ván plywood và xốp EPE riêng.', 'HD003', 'NV003'),
    ('DDM004', '2026-10-02', '2026-10-11', 2, '2026-10-04', N'Đã gửi NCC', N'Bảo vệ bề mặt ván phủ melamine.', 'HD004', 'NV004'),
    ('DDM005', '2026-10-03', '2026-10-13', 1, '2026-10-04', N'Đã gửi NCC', N'Kèm phiếu giao hàng để kiểm đếm.', 'HD005', 'NV005'),
    ('DDM006', '2026-10-04', '2026-10-14', 1, '2026-10-05', N'Đã gửi NCC', NULL, 'HD006', 'NV006'),
    ('DDM007', '2026-10-05', '2026-10-15', 1, '2026-10-06', N'Đã gửi NCC', N'Ghi rõ quy cách giấy nhám trên bao bì.', 'HD007', 'NV007'),
    ('DDM008', '2026-10-06', '2026-10-16', 1, '2026-10-07', N'Đã gửi NCC', N'Bảo vệ bề mặt ván veneer sồi.', 'HD008', 'NV008'),
    ('DDM009', '2026-10-07', '2026-10-17', 2, '2026-10-09', N'Đã gửi NCC', N'Đối chiếu màu veneer với mẫu đã duyệt.', 'HD009', 'NV001'),
    ('DDM010', '2026-10-08', '2026-10-18', 1, '2026-10-09', N'Đã gửi NCC', NULL, 'HD010', 'NV002'),
    ('DDM011', '2026-10-09', '2026-10-19', 1, '2026-10-10', N'Đã gửi NCC', N'Không để mút D25 bị ẩm khi vận chuyển.', 'HD011', 'NV003'),
    ('DDM012', '2026-10-10', '2026-10-20', 1, '2026-10-11', N'Đã gửi NCC', NULL, 'HD012', 'NV004'),
    ('DDM013', '2026-10-11', '2026-10-21', 1, '2026-10-13', N'Đã gửi NCC', N'Không chèn vật nặng lên mút D40.', 'HD013', 'NV005'),
    ('DDM014', '2026-10-13', '2026-10-22', 2, '2026-10-15', N'Đã gửi NCC', N'Đóng kín bao bì bông gòn, tránh bụi bẩn.', 'HD014', 'NV006'),
    ('DDM015', '2026-10-14', '2026-10-23', 1, '2026-10-15', N'Đã gửi NCC', N'Giữ vải sạch, khô khi giao hàng.', 'HD015', 'NV007'),
    ('DDM016', '2026-10-15', '2026-10-24', 1, '2026-10-16', N'Đã gửi NCC', N'Đóng gói bản lề riêng với vải nỉ.', 'HD016', 'NV008'),
    ('DDM017', '2026-10-16', '2026-10-25', 1, '2026-10-17', N'Đã gửi NCC', N'Bảo vệ vải bố khỏi bụi và ẩm.', 'HD017', 'NV001'),
    ('DDM018', '2026-10-17', '2026-10-26', 1, '2026-10-18', N'Đã gửi NCC', N'Tránh làm trầy xước bề mặt da PU.', 'HD018', 'NV002'),
    ('DDM019', '2026-10-18', '2026-10-27', 2, '2026-10-20', N'Đã gửi NCC', N'Đậy kín thùng dung môi pha sơn.', 'HD019', 'NV003'),
    ('DDM020', '2026-10-19', '2026-10-28', 1, '2026-10-20', N'Đã gửi NCC', N'Bảo vệ bề mặt vải nhung khi đóng gói.', 'HD020', 'NV004'),
    ('DDM021', '2026-10-20', '2026-10-29', 1, '2026-10-21', N'Đã gửi NCC', N'Đóng gói lò xo riêng, tránh biến dạng.', 'HD021', 'NV005'),
    ('DDM022', '2026-10-21', '2026-10-30', 1, '2026-10-22', N'Đã gửi NCC', N'Không để dây đai thun tiếp xúc với keo.', 'HD022', 'NV006'),
    ('DDM023', '2026-10-22', '2026-10-31', 1, '2026-10-23', N'Đã gửi NCC', N'Bảo vệ lớp sơn trên chân sofa sắt.', 'HD023', 'NV007'),
    ('DDM024', '2026-10-23', '2026-11-01', 2, '2026-10-25', N'Đã gửi NCC', N'Bọc riêng chân gỗ để tránh trầy xước.', 'HD024', 'NV008'),
    ('DDM025', '2026-10-24', '2026-11-02', 1, '2026-10-25', N'Đã gửi NCC', N'Đóng gói ray trượt và vít riêng.', 'HD025', 'NV001'),
    ('DDM026', '2026-10-25', '2026-11-03', 1, '2026-10-26', N'Đã gửi NCC', NULL, 'HD026', 'NV002'),
    ('DDM027', '2026-10-26', '2026-11-04', 1, '2026-10-27', N'Đã gửi NCC', N'Bảo vệ bề mặt tay nắm hợp kim.', 'HD027', 'NV003'),
    ('DDM028', '2026-10-27', '2026-11-05', 1, '2026-10-28', N'Đã gửi NCC', N'Đóng kín thùng sơn PU khi giao hàng.', 'HD028', 'NV004'),
    ('DDM029', '2026-10-28', '2026-11-06', 0, NULL, N'Nháp', N'Rà soát số lượng trước khi trình duyệt.', 'HD029', 'NV005'),
    ('DDM030', '2026-10-29', '2026-11-07', 1, NULL, N'Chờ duyệt cấp 1', N'Kiểm tra lại quy cách ke góc thép.', 'HD030', 'NV006');

-- CHI TIẾT ĐƠN ĐẶT MUA
INSERT INTO dbo.CHITIETDONDATMUA (MaDonDatMua, MaNVL, SoLuongDatMua, DonGiaDatMua, MaNhuCau) VALUES
    ('DDM001', 'NVL001', 695, 520000, 'NC001'),
    ('DDM001', 'NVL031', 220.00, 52000, 'NC001'),
    ('DDM001', 'NVL041', 1400, 42000, 'NC001'),
    ('DDM001', 'NVL051', 4000, 3200, 'NC001'),
    ('DDM002', 'NVL002', 1240, 434300, 'NC002'),
    ('DDM002', 'NVL032', 424.00, 89890, 'NC002'),
    ('DDM002', 'NVL042', 2480, 78780, 'NC002'),
    ('DDM002', 'NVL052', 8000, 1212, 'NC002'),
    ('DDM003', 'NVL003', 510, 703800, 'NC003'),
    ('DDM003', 'NVL033', 108.00, 120360, 'NC003'),
    ('DDM003', 'NVL043', 1020.00, 15300, 'NC003'),
    ('DDM003', 'NVL053', 3600, 663, 'NC003'),
    ('DDM004', 'NVL004', 310, 489250, 'NC004'),
    ('DDM004', 'NVL034', 110, 78280, 'NC004'),
    ('DDM004', 'NVL044', 925, 7725, 'NC004'),
    ('DDM004', 'NVL054', 1500, 464, 'NC004'),
    ('DDM005', 'NVL005', 1668, 790400, 'NC005'),
    ('DDM005', 'NVL035', 636.00, 18720, 'NC005'),
    ('DDM005', 'NVL045', 3000, 130000, 'NC005'),
    ('DDM005', 'NVL055', 9600, 645, 'NC005'),
    ('DDM006', 'NVL006', 698, 820000, 'NC006'),
    ('DDM006', 'NVL036', 162.00, 12000, 'NC006'),
    ('DDM006', 'NVL046', 1260, 1500, 'NC006'),
    ('DDM006', 'NVL056', 4500, 48000, 'NC006'),
    ('DDM007', 'NVL007', 1020, 717100, 'NC007'),
    ('DDM007', 'NVL037', 264, 6565, 'NC007'),
    ('DDM007', 'NVL047', 1860, 186850, 'NC007'),
    ('DDM007', 'NVL057', 7200, 126250, 'NC007'),
    ('DDM008', 'NVL008', 434, 999600, 'NC008'),
    ('DDM008', 'NVL038', 185.50, 137700, 'NC008'),
    ('DDM008', 'NVL048', 1190, 6324, 'NC008'),
    ('DDM008', 'NVL058', 2100, 9690, 'NC008'),
    ('DDM009', 'NVL009', 334, 1287500, 'NC009'),
    ('DDM009', 'NVL039', 86.40, 70040, 'NC009'),
    ('DDM009', 'NVL049', 888, 22660, 'NC009'),
    ('DDM009', 'NVL059', 1920, 1854, 'NC009'),
    ('DDM010', 'NVL010', 744, 634400, 'NC010'),
    ('DDM010', 'NVL040', 211.20, 150800, 'NC010'),
    ('DDM010', 'NVL050', 1200, 2912, 'NC010'),
    ('DDM010', 'NVL060', 4800, 2496, 'NC010'),
    ('DDM011', 'NVL011', 248, 390000, 'NC011'),
    ('DDM011', 'NVL031', 76.50, 52000, 'NC011'),
    ('DDM011', 'NVL041', 420, 42000, 'NC011'),
    ('DDM011', 'NVL051', 1800, 3200, 'NC011'),
    ('DDM012', 'NVL012', 336, 474700, 'NC012'),
    ('DDM012', 'NVL032', 98.00, 89890, 'NC012'),
    ('DDM012', 'NVL042', 868, 78780, 'NC012'),
    ('DDM012', 'NVL052', 1680, 1212, 'NC012'),
    ('DDM013', 'NVL013', 972, 601800, 'NC013'),
    ('DDM013', 'NVL033', 309.60, 120360, 'NC013'),
    ('DDM013', 'NVL043', 2448.00, 15300, 'NC013'),
    ('DDM013', 'NVL053', 5760, 663, 'NC013'),
    ('DDM014', 'NVL014', 240.00, 80340, 'NC014'),
    ('DDM014', 'NVL034', 82, 78280, 'NC014'),
    ('DDM014', 'NVL044', 592, 7725, 'NC014'),
    ('DDM014', 'NVL054', 1600, 464, 'NC014'),
    ('DDM015', 'NVL015', 660.00, 150800, 'NC015'),
    ('DDM015', 'NVL035', 140.00, 18720, 'NC015'),
    ('DDM015', 'NVL045', 1000, 130000, 'NC015'),
    ('DDM015', 'NVL055', 4800, 645, 'NC015'),
    ('DDM016', 'NVL016', 296.40, 128000, 'NC016'),
    ('DDM016', 'NVL036', 111.80, 12000, 'NC016'),
    ('DDM016', 'NVL046', 728, 1500, 'NC016'),
    ('DDM016', 'NVL056', 1560, 48000, 'NC016'),
    ('DDM017', 'NVL017', 742.50, 166650, 'NC017'),
    ('DDM017', 'NVL037', 281, 6565, 'NC017'),
    ('DDM017', 'NVL047', 1705, 186850, 'NC017'),
    ('DDM017', 'NVL057', 4400, 126250, 'NC017'),
    ('DDM018', 'NVL018', 270.00, 219300, 'NC018'),
    ('DDM018', 'NVL038', 63.00, 137700, 'NC018'),
    ('DDM018', 'NVL048', 612, 6324, 'NC018'),
    ('DDM018', 'NVL058', 1800, 9690, 'NC018'),
    ('DDM019', 'NVL019', 528.00, 375950, 'NC019'),
    ('DDM019', 'NVL039', 137.60, 70040, 'NC019'),
    ('DDM019', 'NVL049', 1184, 22660, 'NC019'),
    ('DDM019', 'NVL059', 3840, 1854, 'NC019'),
    ('DDM020', 'NVL020', 729.60, 202800, 'NC020'),
    ('DDM020', 'NVL040', 326.40, 150800, 'NC020'),
    ('DDM020', 'NVL050', 1600, 2912, 'NC020'),
    ('DDM020', 'NVL060', 3840, 2496, 'NC020'),
    ('DDM021', 'NVL021', 270.00, 28000, 'NC021'),
    ('DDM021', 'NVL031', 70.00, 52000, 'NC021'),
    ('DDM021', 'NVL041', 560, 42000, 'NC021'),
    ('DDM021', 'NVL051', 1600, 3200, 'NC021'),
    ('DDM022', 'NVL022', 540.00, 34340, 'NC022'),
    ('DDM022', 'NVL032', 154.80, 89890, 'NC022'),
    ('DDM022', 'NVL042', 1116, 78780, 'NC022'),
    ('DDM022', 'NVL052', 3600, 1212, 'NC022'),
    ('DDM023', 'NVL023', 743, 69360, 'NC023'),
    ('DDM023', 'NVL033', 229.50, 120360, 'NC023'),
    ('DDM023', 'NVL043', 1530.00, 15300, 'NC023'),
    ('DDM023', 'NVL053', 5400, 663, 'NC023'),
    ('DDM024', 'NVL024', 600, 53560, 'NC024'),
    ('DDM024', 'NVL034', 175, 78280, 'NC024'),
    ('DDM024', 'NVL044', 1850, 7725, 'NC024'),
    ('DDM024', 'NVL054', 3000, 464, 'NC024'),
    ('DDM025', 'NVL025', 405, 88400, 'NC025'),
    ('DDM025', 'NVL035', 129.00, 18720, 'NC025'),
    ('DDM025', 'NVL045', 750, 130000, 'NC025'),
    ('DDM025', 'NVL055', 2400, 645, 'NC025'),
    ('DDM026', 'NVL026', 420, 18000, 'NC026'),
    ('DDM026', 'NVL036', 142.80, 12000, 'NC026'),
    ('DDM026', 'NVL046', 784, 1500, 'NC026'),
    ('DDM026', 'NVL056', 2800, 48000, 'NC026'),
    ('DDM027', 'NVL027', 990, 42420, 'NC027'),
    ('DDM027', 'NVL037', 210, 6565, 'NC027'),
    ('DDM027', 'NVL047', 1860, 186850, 'NC027'),
    ('DDM027', 'NVL057', 7200, 126250, 'NC027'),
    ('DDM028', 'NVL028', 288, 96900, 'NC028'),
    ('DDM028', 'NVL038', 103.20, 137700, 'NC028'),
    ('DDM028', 'NVL048', 816, 6324, 'NC028'),
    ('DDM028', 'NVL058', 1440, 9690, 'NC028'),
    ('DDM029', 'NVL029', 243, 80340, 'NC029'),
    ('DDM029', 'NVL039', 91.80, 70040, 'NC029'),
    ('DDM029', 'NVL049', 666, 22660, 'NC029'),
    ('DDM029', 'NVL059', 1440, 1854, 'NC029'),
    ('DDM030', 'NVL030', 480, 13000, 'NC030'),
    ('DDM030', 'NVL040', 112.00, 150800, 'NC030'),
    ('DDM030', 'NVL050', 800, 2912, 'NC030'),
    ('DDM030', 'NVL060', 3200, 2496, 'NC030');


-- PHÊ DUYỆT ĐƠN MUA
INSERT INTO dbo.LICHSUPHEDUYETDONMUA (MaLanDuyet, LanTrinh, CapDuyet, ThoiDiemXuLy, KetQua, LyDo, MaDonDatMua, MaNV) VALUES
    ('PD0001', 1, 1, '2026-09-30 09:00:00', N'Phê duyệt', NULL, 'DDM001', 'NV023'),
    ('PD0002', 1, 2, '2026-09-30 14:00:00', N'Phê duyệt', NULL, 'DDM001', 'NV024'),
    ('PD0003', 1, 1, '2026-10-01 09:00:00', N'Phê duyệt', NULL, 'DDM002', 'NV023'),
    ('PD0004', 1, 2, '2026-10-01 14:00:00', N'Phê duyệt', NULL, 'DDM002', 'NV024'),
    ('PD0005', 1, 1, '2026-10-02 09:00:00', N'Phê duyệt', NULL, 'DDM003', 'NV023'),
    ('PD0006', 1, 2, '2026-10-02 14:00:00', N'Phê duyệt', NULL, 'DDM003', 'NV024'),
    ('PD0007', 1, 1, '2026-10-03 09:00:00', N'Từ chối', N'Yêu cầu rà soát lại thời gian giao hàng và nội dung ghi chú trước khi trình lại.', 'DDM004', 'NV023'),
    ('PD0008', 2, 1, '2026-10-03 10:00:00', N'Phê duyệt', NULL, 'DDM004', 'NV023'),
    ('PD0009', 2, 2, '2026-10-04 14:00:00', N'Phê duyệt', NULL, 'DDM004', 'NV024'),
    ('PD0010', 1, 1, '2026-10-04 09:00:00', N'Phê duyệt', NULL, 'DDM005', 'NV023'),
    ('PD0011', 1, 2, '2026-10-04 14:00:00', N'Phê duyệt', NULL, 'DDM005', 'NV024'),
    ('PD0012', 1, 1, '2026-10-05 09:00:00', N'Phê duyệt', NULL, 'DDM006', 'NV023'),
    ('PD0013', 1, 2, '2026-10-05 14:00:00', N'Phê duyệt', NULL, 'DDM006', 'NV024'),
    ('PD0014', 1, 1, '2026-10-06 09:00:00', N'Phê duyệt', NULL, 'DDM007', 'NV023'),
    ('PD0015', 1, 2, '2026-10-06 14:00:00', N'Phê duyệt', NULL, 'DDM007', 'NV024'),
    ('PD0016', 1, 1, '2026-10-07 09:00:00', N'Phê duyệt', NULL, 'DDM008', 'NV023'),
    ('PD0017', 1, 2, '2026-10-07 14:00:00', N'Phê duyệt', NULL, 'DDM008', 'NV024'),
    ('PD0018', 1, 1, '2026-10-08 09:00:00', N'Từ chối', N'Yêu cầu rà soát lại thời gian giao hàng và nội dung ghi chú trước khi trình lại.', 'DDM009', 'NV023'),
    ('PD0019', 2, 1, '2026-10-08 10:00:00', N'Phê duyệt', NULL, 'DDM009', 'NV023'),
    ('PD0020', 2, 2, '2026-10-09 14:00:00', N'Phê duyệt', NULL, 'DDM009', 'NV024'),
    ('PD0021', 1, 1, '2026-10-09 09:00:00', N'Phê duyệt', NULL, 'DDM010', 'NV023'),
    ('PD0022', 1, 2, '2026-10-09 14:00:00', N'Phê duyệt', NULL, 'DDM010', 'NV024'),
    ('PD0023', 1, 1, '2026-10-10 09:00:00', N'Phê duyệt', NULL, 'DDM011', 'NV023'),
    ('PD0024', 1, 2, '2026-10-10 14:00:00', N'Phê duyệt', NULL, 'DDM011', 'NV024'),
    ('PD0025', 1, 1, '2026-10-11 09:00:00', N'Phê duyệt', NULL, 'DDM012', 'NV023'),
    ('PD0026', 1, 2, '2026-10-11 14:00:00', N'Phê duyệt', NULL, 'DDM012', 'NV024'),
    ('PD0027', 1, 1, '2026-10-12 09:00:00', N'Phê duyệt', NULL, 'DDM013', 'NV023'),
    ('PD0028', 1, 2, '2026-10-13 14:00:00', N'Phê duyệt', NULL, 'DDM013', 'NV024'),
    ('PD0029', 1, 1, '2026-10-13 09:00:00', N'Từ chối', N'Yêu cầu rà soát lại thời gian giao hàng và nội dung ghi chú trước khi trình lại.', 'DDM014', 'NV023'),
    ('PD0030', 2, 1, '2026-10-14 10:00:00', N'Phê duyệt', NULL, 'DDM014', 'NV023'),
    ('PD0031', 2, 2, '2026-10-14 14:00:00', N'Phê duyệt', NULL, 'DDM014', 'NV024'),
    ('PD0032', 1, 1, '2026-10-14 09:00:00', N'Phê duyệt', NULL, 'DDM015', 'NV023'),
    ('PD0033', 1, 2, '2026-10-15 14:00:00', N'Phê duyệt', NULL, 'DDM015', 'NV024'),
    ('PD0034', 1, 1, '2026-10-15 09:00:00', N'Phê duyệt', NULL, 'DDM016', 'NV023'),
    ('PD0035', 1, 2, '2026-10-16 14:00:00', N'Phê duyệt', NULL, 'DDM016', 'NV024'),
    ('PD0036', 1, 1, '2026-10-16 09:00:00', N'Phê duyệt', NULL, 'DDM017', 'NV023'),
    ('PD0037', 1, 2, '2026-10-17 14:00:00', N'Phê duyệt', NULL, 'DDM017', 'NV024'),
    ('PD0038', 1, 1, '2026-10-17 09:00:00', N'Phê duyệt', NULL, 'DDM018', 'NV023'),
    ('PD0039', 1, 2, '2026-10-18 14:00:00', N'Phê duyệt', NULL, 'DDM018', 'NV024'),
    ('PD0040', 1, 1, '2026-10-18 09:00:00', N'Từ chối', N'Yêu cầu rà soát lại thời gian giao hàng và nội dung ghi chú trước khi trình lại.', 'DDM019', 'NV023'),
    ('PD0041', 2, 1, '2026-10-19 10:00:00', N'Phê duyệt', NULL, 'DDM019', 'NV023'),
    ('PD0042', 2, 2, '2026-10-19 14:00:00', N'Phê duyệt', NULL, 'DDM019', 'NV024'),
    ('PD0043', 1, 1, '2026-10-19 09:00:00', N'Phê duyệt', NULL, 'DDM020', 'NV023'),
    ('PD0044', 1, 2, '2026-10-20 14:00:00', N'Phê duyệt', NULL, 'DDM020', 'NV024'),
    ('PD0045', 1, 1, '2026-10-20 09:00:00', N'Phê duyệt', NULL, 'DDM021', 'NV023'),
    ('PD0046', 1, 2, '2026-10-21 14:00:00', N'Phê duyệt', NULL, 'DDM021', 'NV024'),
    ('PD0047', 1, 1, '2026-10-21 09:00:00', N'Phê duyệt', NULL, 'DDM022', 'NV023'),
    ('PD0048', 1, 2, '2026-10-22 14:00:00', N'Phê duyệt', NULL, 'DDM022', 'NV024'),
    ('PD0049', 1, 1, '2026-10-22 09:00:00', N'Phê duyệt', NULL, 'DDM023', 'NV023'),
    ('PD0050', 1, 2, '2026-10-23 14:00:00', N'Phê duyệt', NULL, 'DDM023', 'NV024'),
    ('PD0051', 1, 1, '2026-10-23 09:00:00', N'Từ chối', N'Yêu cầu rà soát lại thời gian giao hàng và nội dung ghi chú trước khi trình lại.', 'DDM024', 'NV023'),
    ('PD0052', 2, 1, '2026-10-24 10:00:00', N'Phê duyệt', NULL, 'DDM024', 'NV023'),
    ('PD0053', 2, 2, '2026-10-24 14:00:00', N'Phê duyệt', NULL, 'DDM024', 'NV024'),
    ('PD0054', 1, 1, '2026-10-24 09:00:00', N'Phê duyệt', NULL, 'DDM025', 'NV023'),
    ('PD0055', 1, 2, '2026-10-25 14:00:00', N'Phê duyệt', NULL, 'DDM025', 'NV024'),
    ('PD0056', 1, 1, '2026-10-25 09:00:00', N'Phê duyệt', NULL, 'DDM026', 'NV023'),
    ('PD0057', 1, 2, '2026-10-26 14:00:00', N'Phê duyệt', NULL, 'DDM026', 'NV024'),
    ('PD0058', 1, 1, '2026-10-26 09:00:00', N'Phê duyệt', NULL, 'DDM027', 'NV023'),
    ('PD0059', 1, 2, '2026-10-27 14:00:00', N'Phê duyệt', NULL, 'DDM027', 'NV024'),
    ('PD0060', 1, 1, '2026-10-27 09:00:00', N'Phê duyệt', NULL, 'DDM028', 'NV023'),
    ('PD0061', 1, 2, '2026-10-28 14:00:00', N'Phê duyệt', NULL, 'DDM028', 'NV024');

-- ĐỢT GIAO HÀNG
INSERT INTO dbo.DOTGIAOHANG (MaDotGiao, NgayGiao, SoPhieuGiaoHang, GhiChu, MaDonDatMua) VALUES
    ('DG001', '2026-10-04', N'PGH/001/01/2026', N'Giao đợt 1 theo phiếu giao hàng của nhà cung cấp.', 'DDM001'),
    ('DG002', '2026-10-07', N'PGH/001/02/2026', N'Giao đợt 2 theo phiếu giao hàng của nhà cung cấp.', 'DDM001'),
    ('DG003', '2026-10-05', N'PGH/002/01/2026', N'Giao đợt 1 theo phiếu giao hàng của nhà cung cấp.', 'DDM002'),
    ('DG004', '2026-10-08', N'PGH/002/02/2026', N'Giao đợt 2 theo phiếu giao hàng của nhà cung cấp.', 'DDM002'),
    ('DG005', '2026-10-06', N'PGH/003/01/2026', N'Giao đợt 1 theo phiếu giao hàng của nhà cung cấp.', 'DDM003'),
    ('DG006', '2026-10-09', N'PGH/003/02/2026', N'Giao đợt 2; có hàng giao bù theo phiếu PT001.', 'DDM003'),
    ('DG007', '2026-10-08', N'PGH/004/01/2026', N'Giao đợt 1 theo phiếu giao hàng của nhà cung cấp.', 'DDM004'),
    ('DG008', '2026-10-11', N'PGH/004/02/2026', N'Giao đợt 2 theo phiếu giao hàng của nhà cung cấp.', 'DDM004'),
    ('DG009', '2026-10-08', N'PGH/005/01/2026', N'Giao đợt 1 theo phiếu giao hàng của nhà cung cấp.', 'DDM005'),
    ('DG010', '2026-10-11', N'PGH/005/02/2026', N'Giao đợt 2 theo phiếu giao hàng của nhà cung cấp.', 'DDM005'),
    ('DG011', '2026-10-09', N'PGH/006/01/2026', N'Giao đợt 1 theo phiếu giao hàng của nhà cung cấp.', 'DDM006'),
    ('DG012', '2026-10-13', N'PGH/006/02/2026', N'Giao đợt 2; có hàng giao bù theo phiếu PT002.', 'DDM006'),
    ('DG013', '2026-10-10', N'PGH/007/01/2026', N'Giao đợt 1 theo phiếu giao hàng của nhà cung cấp.', 'DDM007'),
    ('DG014', '2026-10-14', N'PGH/007/02/2026', N'Giao đợt 2 theo phiếu giao hàng của nhà cung cấp.', 'DDM007'),
    ('DG015', '2026-10-11', N'PGH/008/01/2026', N'Giao đợt 1 theo phiếu giao hàng của nhà cung cấp.', 'DDM008'),
    ('DG016', '2026-10-15', N'PGH/008/02/2026', N'Giao đợt 2 theo phiếu giao hàng của nhà cung cấp.', 'DDM008'),
    ('DG017', '2026-10-13', N'PGH/009/01/2026', N'Giao đợt 1 theo phiếu giao hàng của nhà cung cấp.', 'DDM009'),
    ('DG018', '2026-10-17', N'PGH/009/02/2026', N'Giao đợt 2; có hàng giao bù theo phiếu PT003.', 'DDM009'),
    ('DG019', '2026-10-13', N'PGH/010/01/2026', N'Giao đợt 1 theo phiếu giao hàng của nhà cung cấp.', 'DDM010'),
    ('DG020', '2026-10-17', N'PGH/010/02/2026', N'Giao đợt 2 theo phiếu giao hàng của nhà cung cấp.', 'DDM010'),
    ('DG021', '2026-10-14', N'PGH/011/01/2026', N'Giao đợt 1 theo phiếu giao hàng của nhà cung cấp.', 'DDM011'),
    ('DG022', '2026-10-18', N'PGH/011/02/2026', N'Giao đợt 2 theo phiếu giao hàng của nhà cung cấp.', 'DDM011'),
    ('DG023', '2026-10-15', N'PGH/012/01/2026', N'Giao đợt 1 theo phiếu giao hàng của nhà cung cấp.', 'DDM012'),
    ('DG024', '2026-10-19', N'PGH/012/02/2026', N'Giao đợt 2; có hàng giao bù theo phiếu PT004.', 'DDM012'),
    ('DG025', '2026-10-16', N'PGH/013/01/2026', N'Giao đợt 1 theo phiếu giao hàng của nhà cung cấp.', 'DDM013'),
    ('DG026', '2026-10-20', N'PGH/013/02/2026', N'Giao đợt 2 theo phiếu giao hàng của nhà cung cấp.', 'DDM013'),
    ('DG027', '2026-10-18', N'PGH/014/01/2026', N'Giao đợt 1 theo phiếu giao hàng của nhà cung cấp.', 'DDM014'),
    ('DG028', '2026-10-22', N'PGH/014/02/2026', N'Giao đợt 2 theo phiếu giao hàng của nhà cung cấp.', 'DDM014'),
    ('DG029', '2026-10-18', N'PGH/015/01/2026', N'Giao đợt 1 theo phiếu giao hàng của nhà cung cấp.', 'DDM015'),
    ('DG030', '2026-10-22', N'PGH/015/02/2026', N'Giao đợt 2; có hàng giao bù theo phiếu PT005.', 'DDM015'),
    ('DG031', '2026-10-19', N'PGH/016/01/2026', N'Giao đợt 1 theo phiếu giao hàng của nhà cung cấp.', 'DDM016'),
    ('DG032', '2026-10-23', N'PGH/016/02/2026', N'Giao đợt 2 theo phiếu giao hàng của nhà cung cấp.', 'DDM016'),
    ('DG033', '2026-10-20', N'PGH/017/01/2026', N'Giao đợt 1 theo phiếu giao hàng của nhà cung cấp.', 'DDM017'),
    ('DG034', '2026-10-24', N'PGH/017/02/2026', N'Giao đợt 2 theo phiếu giao hàng của nhà cung cấp.', 'DDM017'),
    ('DG035', '2026-10-21', N'PGH/018/01/2026', N'Giao đợt 1 theo phiếu giao hàng của nhà cung cấp.', 'DDM018'),
    ('DG036', '2026-10-25', N'PGH/018/02/2026', N'Giao đợt 2; có hàng giao bù theo phiếu PT006.', 'DDM018'),
    ('DG037', '2026-10-23', N'PGH/019/01/2026', N'Giao đợt 1 theo phiếu giao hàng của nhà cung cấp.', 'DDM019'),
    ('DG038', '2026-10-27', N'PGH/019/02/2026', N'Giao đợt 2 theo phiếu giao hàng của nhà cung cấp.', 'DDM019'),
    ('DG039', '2026-10-23', N'PGH/020/01/2026', N'Giao đợt 1 theo phiếu giao hàng của nhà cung cấp.', 'DDM020'),
    ('DG040', '2026-10-27', N'PGH/020/02/2026', N'Giao đợt 2 theo phiếu giao hàng của nhà cung cấp.', 'DDM020'),
    ('DG041', '2026-10-24', N'PGH/021/01/2026', N'Giao đợt 1 theo phiếu giao hàng của nhà cung cấp.', 'DDM021'),
    ('DG042', '2026-10-28', N'PGH/021/02/2026', N'Giao đợt 2; có hàng giao bù theo phiếu PT007.', 'DDM021'),
    ('DG043', '2026-10-25', N'PGH/022/01/2026', N'Giao đợt 1 theo phiếu giao hàng của nhà cung cấp.', 'DDM022'),
    ('DG044', '2026-10-29', N'PGH/022/02/2026', N'Giao đợt 2 theo phiếu giao hàng của nhà cung cấp.', 'DDM022'),
    ('DG045', '2026-10-26', N'PGH/023/01/2026', N'Giao đợt 1 theo phiếu giao hàng của nhà cung cấp.', 'DDM023'),
    ('DG046', '2026-10-30', N'PGH/023/02/2026', N'Giao đợt 2 theo phiếu giao hàng của nhà cung cấp.', 'DDM023'),
    ('DG047', '2026-10-28', N'PGH/024/01/2026', N'Giao đợt 1 theo phiếu giao hàng của nhà cung cấp.', 'DDM024'),
    ('DG049', '2026-10-28', N'PGH/025/01/2026', N'Giao đợt 1 theo phiếu giao hàng của nhà cung cấp.', 'DDM025'),
    ('DG051', '2026-10-29', N'PGH/026/01/2026', N'Giao đợt 1 theo phiếu giao hàng của nhà cung cấp.', 'DDM026');

-- CHI TIẾT GIAO HÀNG
INSERT INTO dbo.CHITIETGIAOHANG (MaDotGiao, MaNVL, SoLuongGiao) VALUES
    ('DG001', 'NVL001', 382),
    ('DG002', 'NVL001', 313),
    ('DG001', 'NVL031', 121.00),
    ('DG002', 'NVL031', 99.00),
    ('DG001', 'NVL041', 770),
    ('DG002', 'NVL041', 630),
    ('DG001', 'NVL051', 2200),
    ('DG002', 'NVL051', 1800),
    ('DG003', 'NVL002', 682),
    ('DG004', 'NVL002', 558),
    ('DG003', 'NVL032', 233.20),
    ('DG004', 'NVL032', 190.80),
    ('DG003', 'NVL042', 1364),
    ('DG004', 'NVL042', 1116),
    ('DG003', 'NVL052', 4400),
    ('DG004', 'NVL052', 3600),
    ('DG005', 'NVL003', 281),
    ('DG006', 'NVL003', 239),
    ('DG005', 'NVL033', 59.40),
    ('DG006', 'NVL033', 48.60),
    ('DG005', 'NVL043', 561.00),
    ('DG006', 'NVL043', 459.00),
    ('DG005', 'NVL053', 1980),
    ('DG006', 'NVL053', 1620),
    ('DG007', 'NVL004', 171),
    ('DG008', 'NVL004', 139),
    ('DG007', 'NVL034', 61),
    ('DG008', 'NVL034', 49),
    ('DG007', 'NVL044', 509),
    ('DG008', 'NVL044', 416),
    ('DG007', 'NVL054', 825),
    ('DG008', 'NVL054', 675),
    ('DG009', 'NVL005', 917),
    ('DG010', 'NVL005', 751),
    ('DG009', 'NVL035', 349.80),
    ('DG010', 'NVL035', 286.20),
    ('DG009', 'NVL045', 1650),
    ('DG010', 'NVL045', 1350),
    ('DG009', 'NVL055', 5280),
    ('DG010', 'NVL055', 4320),
    ('DG011', 'NVL006', 384),
    ('DG012', 'NVL006', 327),
    ('DG011', 'NVL036', 89.10),
    ('DG012', 'NVL036', 72.90),
    ('DG011', 'NVL046', 693),
    ('DG012', 'NVL046', 567),
    ('DG011', 'NVL056', 2475),
    ('DG012', 'NVL056', 2025),
    ('DG013', 'NVL007', 561),
    ('DG014', 'NVL007', 459),
    ('DG013', 'NVL037', 145),
    ('DG014', 'NVL037', 119),
    ('DG013', 'NVL047', 1023),
    ('DG014', 'NVL047', 837),
    ('DG013', 'NVL057', 3960),
    ('DG014', 'NVL057', 3240),
    ('DG015', 'NVL008', 239),
    ('DG016', 'NVL008', 195),
    ('DG015', 'NVL038', 102.03),
    ('DG016', 'NVL038', 83.47),
    ('DG015', 'NVL048', 655),
    ('DG016', 'NVL048', 535),
    ('DG015', 'NVL058', 1155),
    ('DG016', 'NVL058', 945),
    ('DG017', 'NVL009', 184),
    ('DG018', 'NVL009', 156),
    ('DG017', 'NVL039', 47.52),
    ('DG018', 'NVL039', 38.88),
    ('DG017', 'NVL049', 488),
    ('DG018', 'NVL049', 400),
    ('DG017', 'NVL059', 1056),
    ('DG018', 'NVL059', 864),
    ('DG019', 'NVL010', 409),
    ('DG020', 'NVL010', 335),
    ('DG019', 'NVL040', 116.16),
    ('DG020', 'NVL040', 95.04),
    ('DG019', 'NVL050', 660),
    ('DG020', 'NVL050', 540),
    ('DG019', 'NVL060', 2640),
    ('DG020', 'NVL060', 2160),
    ('DG021', 'NVL011', 136),
    ('DG022', 'NVL011', 112),
    ('DG021', 'NVL031', 42.08),
    ('DG022', 'NVL031', 34.42),
    ('DG021', 'NVL041', 231),
    ('DG022', 'NVL041', 189),
    ('DG021', 'NVL051', 990),
    ('DG022', 'NVL051', 810),
    ('DG023', 'NVL012', 185),
    ('DG024', 'NVL012', 157),
    ('DG023', 'NVL032', 53.90),
    ('DG024', 'NVL032', 44.10),
    ('DG023', 'NVL042', 477),
    ('DG024', 'NVL042', 391),
    ('DG023', 'NVL052', 924),
    ('DG024', 'NVL052', 756),
    ('DG025', 'NVL013', 535),
    ('DG026', 'NVL013', 437),
    ('DG025', 'NVL033', 170.28),
    ('DG026', 'NVL033', 139.32),
    ('DG025', 'NVL043', 1346.40),
    ('DG026', 'NVL043', 1101.60),
    ('DG025', 'NVL053', 3168),
    ('DG026', 'NVL053', 2592),
    ('DG027', 'NVL014', 132.00),
    ('DG028', 'NVL014', 108.00),
    ('DG027', 'NVL034', 45),
    ('DG028', 'NVL034', 37),
    ('DG027', 'NVL044', 326),
    ('DG028', 'NVL044', 266),
    ('DG027', 'NVL054', 880),
    ('DG028', 'NVL054', 720),
    ('DG029', 'NVL015', 363.00),
    ('DG030', 'NVL015', 309.71),
    ('DG029', 'NVL035', 77.00),
    ('DG030', 'NVL035', 63.00),
    ('DG029', 'NVL045', 550),
    ('DG030', 'NVL045', 450),
    ('DG029', 'NVL055', 2640),
    ('DG030', 'NVL055', 2160),
    ('DG031', 'NVL016', 163.02),
    ('DG032', 'NVL016', 133.38),
    ('DG031', 'NVL036', 61.49),
    ('DG032', 'NVL036', 50.31),
    ('DG031', 'NVL046', 400),
    ('DG032', 'NVL046', 328),
    ('DG031', 'NVL056', 858),
    ('DG032', 'NVL056', 702),
    ('DG033', 'NVL017', 408.38),
    ('DG034', 'NVL017', 334.12),
    ('DG033', 'NVL037', 155),
    ('DG034', 'NVL037', 126),
    ('DG033', 'NVL047', 938),
    ('DG034', 'NVL047', 767),
    ('DG033', 'NVL057', 2420),
    ('DG034', 'NVL057', 1980),
    ('DG035', 'NVL018', 148.50),
    ('DG036', 'NVL018', 126.70),
    ('DG035', 'NVL038', 34.65),
    ('DG036', 'NVL038', 28.35),
    ('DG035', 'NVL048', 337),
    ('DG036', 'NVL048', 275),
    ('DG035', 'NVL058', 990),
    ('DG036', 'NVL058', 810),
    ('DG037', 'NVL019', 290.40),
    ('DG038', 'NVL019', 237.60),
    ('DG037', 'NVL039', 75.68),
    ('DG038', 'NVL039', 61.92),
    ('DG037', 'NVL049', 651),
    ('DG038', 'NVL049', 533),
    ('DG037', 'NVL059', 2112),
    ('DG038', 'NVL059', 1728),
    ('DG039', 'NVL020', 401.28),
    ('DG040', 'NVL020', 328.32),
    ('DG039', 'NVL040', 179.52),
    ('DG040', 'NVL040', 146.88),
    ('DG039', 'NVL050', 880),
    ('DG040', 'NVL050', 720),
    ('DG039', 'NVL060', 2112),
    ('DG040', 'NVL060', 1728),
    ('DG041', 'NVL021', 148.50),
    ('DG042', 'NVL021', 126.70),
    ('DG041', 'NVL031', 38.50),
    ('DG042', 'NVL031', 31.50),
    ('DG041', 'NVL041', 308),
    ('DG042', 'NVL041', 252),
    ('DG041', 'NVL051', 880),
    ('DG042', 'NVL051', 720),
    ('DG043', 'NVL022', 297.00),
    ('DG044', 'NVL022', 243.00),
    ('DG043', 'NVL032', 85.14),
    ('DG044', 'NVL032', 69.66),
    ('DG043', 'NVL042', 614),
    ('DG044', 'NVL042', 502),
    ('DG043', 'NVL052', 1980),
    ('DG044', 'NVL052', 1620),
    ('DG045', 'NVL023', 409),
    ('DG046', 'NVL023', 334),
    ('DG045', 'NVL033', 126.23),
    ('DG046', 'NVL033', 103.27),
    ('DG045', 'NVL043', 841.50),
    ('DG046', 'NVL043', 688.50),
    ('DG045', 'NVL053', 2970),
    ('DG046', 'NVL053', 2430),
    ('DG047', 'NVL024', 330),
    ('DG047', 'NVL034', 96),
    ('DG047', 'NVL044', 1018),
    ('DG047', 'NVL054', 1650),
    ('DG049', 'NVL025', 223),
    ('DG049', 'NVL035', 70.95),
    ('DG049', 'NVL045', 413),
    ('DG049', 'NVL055', 1320),
    ('DG051', 'NVL026', 231),
    ('DG051', 'NVL036', 78.54),
    ('DG051', 'NVL046', 431),
    ('DG051', 'NVL056', 1540);

-- CHI TIẾT GIAO HÀNG


-- KIỂM TRA CHẤT LƯỢNG
INSERT INTO dbo.KIEMTRACHATLUONG (MaKiemTra, NgayKiemTra, SoPhieuKhongDat, GhiChu, MaDotGiao, MaNV) VALUES
    ('KT001', '2026-10-04', NULL, N'Các dòng hàng kiểm tra đều đạt yêu cầu.', 'DG001', 'NV009'),
    ('KT002', '2026-10-07', NULL, N'Các dòng hàng kiểm tra đều đạt yêu cầu.', 'DG002', 'NV010'),
    ('KT003', '2026-10-05', NULL, N'Các dòng hàng kiểm tra đều đạt yêu cầu.', 'DG003', 'NV010'),
    ('KT004', '2026-10-08', NULL, N'Các dòng hàng kiểm tra đều đạt yêu cầu.', 'DG004', 'NV011'),
    ('KT005', '2026-10-06', N'KDAT/003/2026', N'Phát hiện Ván plywood không đạt; tách riêng phần hàng lỗi.', 'DG005', 'NV011'),
    ('KT006', '2026-10-09', NULL, N'Các dòng hàng kiểm tra đều đạt yêu cầu.', 'DG006', 'NV012'),
    ('KT007', '2026-10-08', NULL, N'Các dòng hàng kiểm tra đều đạt yêu cầu.', 'DG007', 'NV012'),
    ('KT008', '2026-10-11', NULL, N'Các dòng hàng kiểm tra đều đạt yêu cầu.', 'DG008', 'NV013'),
    ('KT009', '2026-10-08', NULL, N'Các dòng hàng kiểm tra đều đạt yêu cầu.', 'DG009', 'NV013'),
    ('KT010', '2026-10-11', NULL, N'Các dòng hàng kiểm tra đều đạt yêu cầu.', 'DG010', 'NV009'),
    ('KT011', '2026-10-09', N'KDAT/006/2026', N'Phát hiện Gỗ thông ghép không đạt; tách riêng phần hàng lỗi.', 'DG011', 'NV009'),
    ('KT012', '2026-10-13', NULL, N'Các dòng hàng kiểm tra đều đạt yêu cầu.', 'DG012', 'NV010'),
    ('KT013', '2026-10-10', NULL, N'Các dòng hàng kiểm tra đều đạt yêu cầu.', 'DG013', 'NV010'),
    ('KT014', '2026-10-14', NULL, N'Các dòng hàng kiểm tra đều đạt yêu cầu.', 'DG014', 'NV011'),
    ('KT015', '2026-10-11', NULL, N'Các dòng hàng kiểm tra đều đạt yêu cầu.', 'DG015', 'NV011'),
    ('KT016', '2026-10-15', NULL, N'Các dòng hàng kiểm tra đều đạt yêu cầu.', 'DG016', 'NV012'),
    ('KT017', '2026-10-13', N'KDAT/009/2026', N'Phát hiện Ván veneer óc chó không đạt; tách riêng phần hàng lỗi.', 'DG017', 'NV012'),
    ('KT018', '2026-10-17', NULL, N'Các dòng hàng kiểm tra đều đạt yêu cầu.', 'DG018', 'NV013'),
    ('KT019', '2026-10-13', NULL, N'Các dòng hàng kiểm tra đều đạt yêu cầu.', 'DG019', 'NV013'),
    ('KT020', '2026-10-17', NULL, N'Các dòng hàng kiểm tra đều đạt yêu cầu.', 'DG020', 'NV009'),
    ('KT021', '2026-10-14', NULL, N'Các dòng hàng kiểm tra đều đạt yêu cầu.', 'DG021', 'NV009'),
    ('KT022', '2026-10-18', NULL, N'Các dòng hàng kiểm tra đều đạt yêu cầu.', 'DG022', 'NV010'),
    ('KT023', '2026-10-15', N'KDAT/012/2026', N'Phát hiện Mút D30 không đạt; tách riêng phần hàng lỗi.', 'DG023', 'NV010'),
    ('KT024', '2026-10-19', NULL, N'Các dòng hàng kiểm tra đều đạt yêu cầu.', 'DG024', 'NV011'),
    ('KT025', '2026-10-16', NULL, N'Các dòng hàng kiểm tra đều đạt yêu cầu.', 'DG025', 'NV011'),
    ('KT026', '2026-10-20', NULL, N'Các dòng hàng kiểm tra đều đạt yêu cầu.', 'DG026', 'NV012'),
    ('KT027', '2026-10-18', NULL, N'Các dòng hàng kiểm tra đều đạt yêu cầu.', 'DG027', 'NV012'),
    ('KT028', '2026-10-22', NULL, N'Các dòng hàng kiểm tra đều đạt yêu cầu.', 'DG028', 'NV013'),
    ('KT029', '2026-10-18', N'KDAT/015/2026', N'Phát hiện Vải polyester không đạt; tách riêng phần hàng lỗi.', 'DG029', 'NV013'),
    ('KT030', '2026-10-22', NULL, N'Các dòng hàng kiểm tra đều đạt yêu cầu.', 'DG030', 'NV009'),
    ('KT031', '2026-10-19', NULL, N'Các dòng hàng kiểm tra đều đạt yêu cầu.', 'DG031', 'NV009'),
    ('KT032', '2026-10-23', NULL, N'Các dòng hàng kiểm tra đều đạt yêu cầu.', 'DG032', 'NV010'),
    ('KT033', '2026-10-20', NULL, N'Các dòng hàng kiểm tra đều đạt yêu cầu.', 'DG033', 'NV010'),
    ('KT034', '2026-10-24', NULL, N'Các dòng hàng kiểm tra đều đạt yêu cầu.', 'DG034', 'NV011'),
    ('KT035', '2026-10-21', N'KDAT/018/2026', N'Phát hiện Da PU không đạt; tách riêng phần hàng lỗi.', 'DG035', 'NV011'),
    ('KT036', '2026-10-25', NULL, N'Các dòng hàng kiểm tra đều đạt yêu cầu.', 'DG036', 'NV012'),
    ('KT037', '2026-10-23', NULL, N'Các dòng hàng kiểm tra đều đạt yêu cầu.', 'DG037', 'NV012'),
    ('KT038', '2026-10-27', NULL, N'Các dòng hàng kiểm tra đều đạt yêu cầu.', 'DG038', 'NV013'),
    ('KT039', '2026-10-23', NULL, N'Các dòng hàng kiểm tra đều đạt yêu cầu.', 'DG039', 'NV013'),
    ('KT040', '2026-10-27', NULL, N'Các dòng hàng kiểm tra đều đạt yêu cầu.', 'DG040', 'NV009'),
    ('KT041', '2026-10-24', N'KDAT/021/2026', N'Phát hiện Lò xo ziczac không đạt; tách riêng phần hàng lỗi.', 'DG041', 'NV009'),
    ('KT042', '2026-10-28', NULL, N'Các dòng hàng kiểm tra đều đạt yêu cầu.', 'DG042', 'NV010'),
    ('KT043', '2026-10-25', NULL, N'Các dòng hàng kiểm tra đều đạt yêu cầu.', 'DG043', 'NV010'),
    ('KT044', '2026-10-29', NULL, N'Các dòng hàng kiểm tra đều đạt yêu cầu.', 'DG044', 'NV011'),
    ('KT045', '2026-10-26', NULL, N'Các dòng hàng kiểm tra đều đạt yêu cầu.', 'DG045', 'NV011'),
    ('KT046', '2026-10-30', NULL, N'Các dòng hàng kiểm tra đều đạt yêu cầu.', 'DG046', 'NV012'),
    ('KT047', '2026-10-28', N'KDAT/024/2026', N'Phát hiện Chân sofa gỗ cao su không đạt; tách riêng phần hàng lỗi.', 'DG047', 'NV012'),
    ('KT049', '2026-10-28', NULL, N'Các dòng hàng kiểm tra đều đạt yêu cầu.', 'DG049', 'NV013'),
    ('KT051', '2026-10-29', NULL, N'Các dòng hàng kiểm tra đều đạt yêu cầu.', 'DG051', 'NV009');

-- CHI TIẾT KIỂM TRA
INSERT INTO dbo.CHITIETKIEMTRACHATLUONG (MaKiemTra, MaNVL, SoLuongDat, SoLuongKhongDat, LyDoKhongDat) VALUES
    ('KT001', 'NVL001', 382, 0, NULL),
    ('KT002', 'NVL001', 313, 0, NULL),
    ('KT001', 'NVL031', 121.00, 0, NULL),
    ('KT002', 'NVL031', 99.00, 0, NULL),
    ('KT001', 'NVL041', 770, 0, NULL),
    ('KT002', 'NVL041', 630, 0, NULL),
    ('KT001', 'NVL051', 2200, 0, NULL),
    ('KT002', 'NVL051', 1800, 0, NULL),
    ('KT003', 'NVL002', 682, 0, NULL),
    ('KT004', 'NVL002', 558, 0, NULL),
    ('KT003', 'NVL032', 233.20, 0, NULL),
    ('KT004', 'NVL032', 190.80, 0, NULL),
    ('KT003', 'NVL042', 1364, 0, NULL),
    ('KT004', 'NVL042', 1116, 0, NULL),
    ('KT003', 'NVL052', 4400, 0, NULL),
    ('KT004', 'NVL052', 3600, 0, NULL),
    ('KT005', 'NVL003', 271, 10, N'Ván bị tách lớp ở mép.'),
    ('KT006', 'NVL003', 239, 0, NULL),
    ('KT005', 'NVL033', 59.40, 0, NULL),
    ('KT006', 'NVL033', 48.60, 0, NULL),
    ('KT005', 'NVL043', 561.00, 0, NULL),
    ('KT006', 'NVL043', 459.00, 0, NULL),
    ('KT005', 'NVL053', 1980, 0, NULL),
    ('KT006', 'NVL053', 1620, 0, NULL),
    ('KT007', 'NVL004', 171, 0, NULL),
    ('KT008', 'NVL004', 139, 0, NULL),
    ('KT007', 'NVL034', 61, 0, NULL),
    ('KT008', 'NVL034', 49, 0, NULL),
    ('KT007', 'NVL044', 509, 0, NULL),
    ('KT008', 'NVL044', 416, 0, NULL),
    ('KT007', 'NVL054', 825, 0, NULL),
    ('KT008', 'NVL054', 675, 0, NULL),
    ('KT009', 'NVL005', 917, 0, NULL),
    ('KT010', 'NVL005', 751, 0, NULL),
    ('KT009', 'NVL035', 349.80, 0, NULL),
    ('KT010', 'NVL035', 286.20, 0, NULL),
    ('KT009', 'NVL045', 1650, 0, NULL),
    ('KT010', 'NVL045', 1350, 0, NULL),
    ('KT009', 'NVL055', 5280, 0, NULL),
    ('KT010', 'NVL055', 4320, 0, NULL),
    ('KT011', 'NVL006', 371, 13, N'Tấm gỗ bị cong vênh.'),
    ('KT012', 'NVL006', 327, 0, NULL),
    ('KT011', 'NVL036', 89.10, 0, NULL),
    ('KT012', 'NVL036', 72.90, 0, NULL),
    ('KT011', 'NVL046', 693, 0, NULL),
    ('KT012', 'NVL046', 567, 0, NULL),
    ('KT011', 'NVL056', 2475, 0, NULL),
    ('KT012', 'NVL056', 2025, 0, NULL),
    ('KT013', 'NVL007', 561, 0, NULL),
    ('KT014', 'NVL007', 459, 0, NULL),
    ('KT013', 'NVL037', 145, 0, NULL),
    ('KT014', 'NVL037', 119, 0, NULL),
    ('KT013', 'NVL047', 1023, 0, NULL),
    ('KT014', 'NVL047', 837, 0, NULL),
    ('KT013', 'NVL057', 3960, 0, NULL),
    ('KT014', 'NVL057', 3240, 0, NULL),
    ('KT015', 'NVL008', 239, 0, NULL),
    ('KT016', 'NVL008', 195, 0, NULL),
    ('KT015', 'NVL038', 102.03, 0, NULL),
    ('KT016', 'NVL038', 83.47, 0, NULL),
    ('KT015', 'NVL048', 655, 0, NULL),
    ('KT016', 'NVL048', 535, 0, NULL),
    ('KT015', 'NVL058', 1155, 0, NULL),
    ('KT016', 'NVL058', 945, 0, NULL),
    ('KT017', 'NVL009', 178, 6, N'Màu veneer lệch mẫu đã duyệt.'),
    ('KT018', 'NVL009', 156, 0, NULL),
    ('KT017', 'NVL039', 47.52, 0, NULL),
    ('KT018', 'NVL039', 38.88, 0, NULL),
    ('KT017', 'NVL049', 488, 0, NULL),
    ('KT018', 'NVL049', 400, 0, NULL),
    ('KT017', 'NVL059', 1056, 0, NULL),
    ('KT018', 'NVL059', 864, 0, NULL),
    ('KT019', 'NVL010', 409, 0, NULL),
    ('KT020', 'NVL010', 335, 0, NULL),
    ('KT019', 'NVL040', 116.16, 0, NULL),
    ('KT020', 'NVL040', 95.04, 0, NULL),
    ('KT019', 'NVL050', 660, 0, NULL),
    ('KT020', 'NVL050', 540, 0, NULL),
    ('KT019', 'NVL060', 2640, 0, NULL),
    ('KT020', 'NVL060', 2160, 0, NULL),
    ('KT021', 'NVL011', 136, 0, NULL),
    ('KT022', 'NVL011', 112, 0, NULL),
    ('KT021', 'NVL031', 42.08, 0, NULL),
    ('KT022', 'NVL031', 34.42, 0, NULL),
    ('KT021', 'NVL041', 231, 0, NULL),
    ('KT022', 'NVL041', 189, 0, NULL),
    ('KT021', 'NVL051', 990, 0, NULL),
    ('KT022', 'NVL051', 810, 0, NULL),
    ('KT023', 'NVL012', 179, 6, N'Mút không đủ độ dày.'),
    ('KT024', 'NVL012', 157, 0, NULL),
    ('KT023', 'NVL032', 53.90, 0, NULL),
    ('KT024', 'NVL032', 44.10, 0, NULL),
    ('KT023', 'NVL042', 477, 0, NULL),
    ('KT024', 'NVL042', 391, 0, NULL),
    ('KT023', 'NVL052', 924, 0, NULL),
    ('KT024', 'NVL052', 756, 0, NULL),
    ('KT025', 'NVL013', 535, 0, NULL),
    ('KT026', 'NVL013', 437, 0, NULL),
    ('KT025', 'NVL033', 170.28, 0, NULL),
    ('KT026', 'NVL033', 139.32, 0, NULL),
    ('KT025', 'NVL043', 1346.40, 0, NULL),
    ('KT026', 'NVL043', 1101.60, 0, NULL),
    ('KT025', 'NVL053', 3168, 0, NULL),
    ('KT026', 'NVL053', 2592, 0, NULL),
    ('KT027', 'NVL014', 132.00, 0, NULL),
    ('KT028', 'NVL014', 108.00, 0, NULL),
    ('KT027', 'NVL034', 45, 0, NULL),
    ('KT028', 'NVL034', 37, 0, NULL),
    ('KT027', 'NVL044', 326, 0, NULL),
    ('KT028', 'NVL044', 266, 0, NULL),
    ('KT027', 'NVL054', 880, 0, NULL),
    ('KT028', 'NVL054', 720, 0, NULL),
    ('KT029', 'NVL015', 350.29, 12.71, N'Vải có lỗi dệt.'),
    ('KT030', 'NVL015', 309.71, 0, NULL),
    ('KT029', 'NVL035', 77.00, 0, NULL),
    ('KT030', 'NVL035', 63.00, 0, NULL),
    ('KT029', 'NVL045', 550, 0, NULL),
    ('KT030', 'NVL045', 450, 0, NULL),
    ('KT029', 'NVL055', 2640, 0, NULL),
    ('KT030', 'NVL055', 2160, 0, NULL),
    ('KT031', 'NVL016', 163.02, 0, NULL),
    ('KT032', 'NVL016', 133.38, 0, NULL),
    ('KT031', 'NVL036', 61.49, 0, NULL),
    ('KT032', 'NVL036', 50.31, 0, NULL),
    ('KT031', 'NVL046', 400, 0, NULL),
    ('KT032', 'NVL046', 328, 0, NULL),
    ('KT031', 'NVL056', 858, 0, NULL),
    ('KT032', 'NVL056', 702, 0, NULL),
    ('KT033', 'NVL017', 408.38, 0, NULL),
    ('KT034', 'NVL017', 334.12, 0, NULL),
    ('KT033', 'NVL037', 155, 0, NULL),
    ('KT034', 'NVL037', 126, 0, NULL),
    ('KT033', 'NVL047', 938, 0, NULL),
    ('KT034', 'NVL047', 767, 0, NULL),
    ('KT033', 'NVL057', 2420, 0, NULL),
    ('KT034', 'NVL057', 1980, 0, NULL),
    ('KT035', 'NVL018', 143.30, 5.20, N'Bề mặt da PU bị bong tróc.'),
    ('KT036', 'NVL018', 126.70, 0, NULL),
    ('KT035', 'NVL038', 34.65, 0, NULL),
    ('KT036', 'NVL038', 28.35, 0, NULL),
    ('KT035', 'NVL048', 337, 0, NULL),
    ('KT036', 'NVL048', 275, 0, NULL),
    ('KT035', 'NVL058', 990, 0, NULL),
    ('KT036', 'NVL058', 810, 0, NULL),
    ('KT037', 'NVL019', 290.40, 0, NULL),
    ('KT038', 'NVL019', 237.60, 0, NULL),
    ('KT037', 'NVL039', 75.68, 0, NULL),
    ('KT038', 'NVL039', 61.92, 0, NULL),
    ('KT037', 'NVL049', 651, 0, NULL),
    ('KT038', 'NVL049', 533, 0, NULL),
    ('KT037', 'NVL059', 2112, 0, NULL),
    ('KT038', 'NVL059', 1728, 0, NULL),
    ('KT039', 'NVL020', 401.28, 0, NULL),
    ('KT040', 'NVL020', 328.32, 0, NULL),
    ('KT039', 'NVL040', 179.52, 0, NULL),
    ('KT040', 'NVL040', 146.88, 0, NULL),
    ('KT039', 'NVL050', 880, 0, NULL),
    ('KT040', 'NVL050', 720, 0, NULL),
    ('KT039', 'NVL060', 2112, 0, NULL),
    ('KT040', 'NVL060', 1728, 0, NULL),
    ('KT041', 'NVL021', 143.30, 5.20, N'Lò xo biến dạng.'),
    ('KT042', 'NVL021', 126.70, 0, NULL),
    ('KT041', 'NVL031', 38.50, 0, NULL),
    ('KT042', 'NVL031', 31.50, 0, NULL),
    ('KT041', 'NVL041', 308, 0, NULL),
    ('KT042', 'NVL041', 252, 0, NULL),
    ('KT041', 'NVL051', 880, 0, NULL),
    ('KT042', 'NVL051', 720, 0, NULL),
    ('KT043', 'NVL022', 297.00, 0, NULL),
    ('KT044', 'NVL022', 243.00, 0, NULL),
    ('KT043', 'NVL032', 85.14, 0, NULL),
    ('KT044', 'NVL032', 69.66, 0, NULL),
    ('KT043', 'NVL042', 614, 0, NULL),
    ('KT044', 'NVL042', 502, 0, NULL),
    ('KT043', 'NVL052', 1980, 0, NULL),
    ('KT044', 'NVL052', 1620, 0, NULL),
    ('KT045', 'NVL023', 409, 0, NULL),
    ('KT046', 'NVL023', 334, 0, NULL),
    ('KT045', 'NVL033', 126.23, 0, NULL),
    ('KT046', 'NVL033', 103.27, 0, NULL),
    ('KT045', 'NVL043', 841.50, 0, NULL),
    ('KT046', 'NVL043', 688.50, 0, NULL),
    ('KT045', 'NVL053', 2970, 0, NULL),
    ('KT046', 'NVL053', 2430, 0, NULL),
    ('KT047', 'NVL024', 318, 12, N'Chân gỗ có vết nứt.'),
    ('KT047', 'NVL034', 96, 0, NULL),
    ('KT047', 'NVL044', 1018, 0, NULL),
    ('KT047', 'NVL054', 1650, 0, NULL),
    ('KT049', 'NVL025', 223, 0, NULL),
    ('KT049', 'NVL035', 70.95, 0, NULL),
    ('KT049', 'NVL045', 413, 0, NULL),
    ('KT049', 'NVL055', 1320, 0, NULL),
    ('KT051', 'NVL026', 231, 0, NULL),
    ('KT051', 'NVL036', 78.54, 0, NULL),
    ('KT051', 'NVL046', 431, 0, NULL),
    ('KT051', 'NVL056', 1540, 0, NULL);

-- CHI TIẾT KIỂM TRA


-- PHIẾU NHẬP KHO
INSERT INTO dbo.PHIEUNHAPKHO (MaPhieuNhap, NgayNhap, GhiChu, MaNV) VALUES
    ('PN001', '2026-10-04', N'Chỉ nhập số lượng đã được QC xác nhận đạt.', 'NV014'),
    ('PN002', '2026-10-07', N'Chỉ nhập số lượng đã được QC xác nhận đạt.', 'NV015'),
    ('PN003', '2026-10-05', N'Chỉ nhập số lượng đã được QC xác nhận đạt.', 'NV015'),
    ('PN004', '2026-10-08', N'Chỉ nhập số lượng đã được QC xác nhận đạt.', 'NV016'),
    ('PN005', '2026-10-06', N'Chỉ nhập số lượng đã được QC xác nhận đạt.', 'NV016'),
    ('PN006', '2026-10-09', N'Chỉ nhập số lượng đã được QC xác nhận đạt.', 'NV017'),
    ('PN007', '2026-10-08', N'Chỉ nhập số lượng đã được QC xác nhận đạt.', 'NV017'),
    ('PN008', '2026-10-11', N'Chỉ nhập số lượng đã được QC xác nhận đạt.', 'NV018'),
    ('PN009', '2026-10-08', N'Chỉ nhập số lượng đã được QC xác nhận đạt.', 'NV018'),
    ('PN010', '2026-10-11', N'Chỉ nhập số lượng đã được QC xác nhận đạt.', 'NV014'),
    ('PN011', '2026-10-09', N'Chỉ nhập số lượng đã được QC xác nhận đạt.', 'NV014'),
    ('PN012', '2026-10-13', N'Chỉ nhập số lượng đã được QC xác nhận đạt.', 'NV015'),
    ('PN013', '2026-10-10', N'Chỉ nhập số lượng đã được QC xác nhận đạt.', 'NV015'),
    ('PN014', '2026-10-14', N'Chỉ nhập số lượng đã được QC xác nhận đạt.', 'NV016'),
    ('PN015', '2026-10-11', N'Chỉ nhập số lượng đã được QC xác nhận đạt.', 'NV016'),
    ('PN016', '2026-10-15', N'Chỉ nhập số lượng đã được QC xác nhận đạt.', 'NV017'),
    ('PN017', '2026-10-13', N'Chỉ nhập số lượng đã được QC xác nhận đạt.', 'NV017'),
    ('PN018', '2026-10-17', N'Chỉ nhập số lượng đã được QC xác nhận đạt.', 'NV018'),
    ('PN019', '2026-10-13', N'Chỉ nhập số lượng đã được QC xác nhận đạt.', 'NV018'),
    ('PN020', '2026-10-17', N'Chỉ nhập số lượng đã được QC xác nhận đạt.', 'NV014'),
    ('PN021', '2026-10-14', N'Chỉ nhập số lượng đã được QC xác nhận đạt.', 'NV014'),
    ('PN022', '2026-10-18', N'Chỉ nhập số lượng đã được QC xác nhận đạt.', 'NV015'),
    ('PN023', '2026-10-15', N'Chỉ nhập số lượng đã được QC xác nhận đạt.', 'NV015'),
    ('PN024', '2026-10-19', N'Chỉ nhập số lượng đã được QC xác nhận đạt.', 'NV016'),
    ('PN025', '2026-10-16', N'Chỉ nhập số lượng đã được QC xác nhận đạt.', 'NV016'),
    ('PN026', '2026-10-20', N'Chỉ nhập số lượng đã được QC xác nhận đạt.', 'NV017'),
    ('PN027', '2026-10-18', N'Chỉ nhập số lượng đã được QC xác nhận đạt.', 'NV017'),
    ('PN028', '2026-10-22', N'Chỉ nhập số lượng đã được QC xác nhận đạt.', 'NV018'),
    ('PN029', '2026-10-18', N'Chỉ nhập số lượng đã được QC xác nhận đạt.', 'NV018'),
    ('PN030', '2026-10-22', N'Chỉ nhập số lượng đã được QC xác nhận đạt.', 'NV014'),
    ('PN031', '2026-10-19', N'Chỉ nhập số lượng đã được QC xác nhận đạt.', 'NV014'),
    ('PN032', '2026-10-23', N'Chỉ nhập số lượng đã được QC xác nhận đạt.', 'NV015'),
    ('PN033', '2026-10-20', N'Chỉ nhập số lượng đã được QC xác nhận đạt.', 'NV015'),
    ('PN034', '2026-10-24', N'Chỉ nhập số lượng đã được QC xác nhận đạt.', 'NV016'),
    ('PN035', '2026-10-21', N'Chỉ nhập số lượng đã được QC xác nhận đạt.', 'NV016'),
    ('PN036', '2026-10-25', N'Chỉ nhập số lượng đã được QC xác nhận đạt.', 'NV017'),
    ('PN037', '2026-10-23', N'Chỉ nhập số lượng đã được QC xác nhận đạt.', 'NV017'),
    ('PN038', '2026-10-27', N'Chỉ nhập số lượng đã được QC xác nhận đạt.', 'NV018'),
    ('PN039', '2026-10-23', N'Chỉ nhập số lượng đã được QC xác nhận đạt.', 'NV018'),
    ('PN040', '2026-10-27', N'Chỉ nhập số lượng đã được QC xác nhận đạt.', 'NV014'),
    ('PN041', '2026-10-24', N'Chỉ nhập số lượng đã được QC xác nhận đạt.', 'NV014'),
    ('PN042', '2026-10-28', N'Chỉ nhập số lượng đã được QC xác nhận đạt.', 'NV015'),
    ('PN043', '2026-10-25', N'Chỉ nhập số lượng đã được QC xác nhận đạt.', 'NV015'),
    ('PN044', '2026-10-29', N'Chỉ nhập số lượng đã được QC xác nhận đạt.', 'NV016'),
    ('PN045', '2026-10-26', N'Chỉ nhập số lượng đã được QC xác nhận đạt.', 'NV016'),
    ('PN046', '2026-10-30', N'Chỉ nhập số lượng đã được QC xác nhận đạt.', 'NV017'),
    ('PN047', '2026-10-28', N'Chỉ nhập số lượng đã được QC xác nhận đạt.', 'NV017'),
    ('PN049', '2026-10-28', N'Chỉ nhập số lượng đã được QC xác nhận đạt.', 'NV018'),
    ('PN051', '2026-10-29', N'Chỉ nhập số lượng đã được QC xác nhận đạt.', 'NV014');

-- CHI TIẾT PHIẾU NHẬP
INSERT INTO dbo.CHITIETPHIEUNHAPKHO (MaPhieuNhap, MaKiemTra, MaNVL, SoLuongNhap) VALUES
    ('PN001', 'KT001', 'NVL001', 382),
    ('PN002', 'KT002', 'NVL001', 313),
    ('PN001', 'KT001', 'NVL031', 121.00),
    ('PN002', 'KT002', 'NVL031', 99.00),
    ('PN001', 'KT001', 'NVL041', 770),
    ('PN002', 'KT002', 'NVL041', 630),
    ('PN001', 'KT001', 'NVL051', 2200),
    ('PN002', 'KT002', 'NVL051', 1800),
    ('PN003', 'KT003', 'NVL002', 682),
    ('PN004', 'KT004', 'NVL002', 558),
    ('PN003', 'KT003', 'NVL032', 233.20),
    ('PN004', 'KT004', 'NVL032', 190.80),
    ('PN003', 'KT003', 'NVL042', 1364),
    ('PN004', 'KT004', 'NVL042', 1116),
    ('PN003', 'KT003', 'NVL052', 4400),
    ('PN004', 'KT004', 'NVL052', 3600),
    ('PN005', 'KT005', 'NVL003', 271),
    ('PN006', 'KT006', 'NVL003', 239),
    ('PN005', 'KT005', 'NVL033', 59.40),
    ('PN006', 'KT006', 'NVL033', 48.60),
    ('PN005', 'KT005', 'NVL043', 561.00),
    ('PN006', 'KT006', 'NVL043', 459.00),
    ('PN005', 'KT005', 'NVL053', 1980),
    ('PN006', 'KT006', 'NVL053', 1620),
    ('PN007', 'KT007', 'NVL004', 171),
    ('PN008', 'KT008', 'NVL004', 139),
    ('PN007', 'KT007', 'NVL034', 61),
    ('PN008', 'KT008', 'NVL034', 49),
    ('PN007', 'KT007', 'NVL044', 509),
    ('PN008', 'KT008', 'NVL044', 416),
    ('PN007', 'KT007', 'NVL054', 825),
    ('PN008', 'KT008', 'NVL054', 675),
    ('PN009', 'KT009', 'NVL005', 917),
    ('PN010', 'KT010', 'NVL005', 751),
    ('PN009', 'KT009', 'NVL035', 349.80),
    ('PN010', 'KT010', 'NVL035', 286.20),
    ('PN009', 'KT009', 'NVL045', 1650),
    ('PN010', 'KT010', 'NVL045', 1350),
    ('PN009', 'KT009', 'NVL055', 5280),
    ('PN010', 'KT010', 'NVL055', 4320),
    ('PN011', 'KT011', 'NVL006', 371),
    ('PN012', 'KT012', 'NVL006', 327),
    ('PN011', 'KT011', 'NVL036', 89.10),
    ('PN012', 'KT012', 'NVL036', 72.90),
    ('PN011', 'KT011', 'NVL046', 693),
    ('PN012', 'KT012', 'NVL046', 567),
    ('PN011', 'KT011', 'NVL056', 2475),
    ('PN012', 'KT012', 'NVL056', 2025),
    ('PN013', 'KT013', 'NVL007', 561),
    ('PN014', 'KT014', 'NVL007', 459),
    ('PN013', 'KT013', 'NVL037', 145),
    ('PN014', 'KT014', 'NVL037', 119),
    ('PN013', 'KT013', 'NVL047', 1023),
    ('PN014', 'KT014', 'NVL047', 837),
    ('PN013', 'KT013', 'NVL057', 3960),
    ('PN014', 'KT014', 'NVL057', 3240),
    ('PN015', 'KT015', 'NVL008', 239),
    ('PN016', 'KT016', 'NVL008', 195),
    ('PN015', 'KT015', 'NVL038', 102.03),
    ('PN016', 'KT016', 'NVL038', 83.47),
    ('PN015', 'KT015', 'NVL048', 655),
    ('PN016', 'KT016', 'NVL048', 535),
    ('PN015', 'KT015', 'NVL058', 1155),
    ('PN016', 'KT016', 'NVL058', 945),
    ('PN017', 'KT017', 'NVL009', 178),
    ('PN018', 'KT018', 'NVL009', 156),
    ('PN017', 'KT017', 'NVL039', 47.52),
    ('PN018', 'KT018', 'NVL039', 38.88),
    ('PN017', 'KT017', 'NVL049', 488),
    ('PN018', 'KT018', 'NVL049', 400),
    ('PN017', 'KT017', 'NVL059', 1056),
    ('PN018', 'KT018', 'NVL059', 864),
    ('PN019', 'KT019', 'NVL010', 409),
    ('PN020', 'KT020', 'NVL010', 335),
    ('PN019', 'KT019', 'NVL040', 116.16),
    ('PN020', 'KT020', 'NVL040', 95.04),
    ('PN019', 'KT019', 'NVL050', 660),
    ('PN020', 'KT020', 'NVL050', 540),
    ('PN019', 'KT019', 'NVL060', 2640),
    ('PN020', 'KT020', 'NVL060', 2160),
    ('PN021', 'KT021', 'NVL011', 136),
    ('PN022', 'KT022', 'NVL011', 112),
    ('PN021', 'KT021', 'NVL031', 42.08),
    ('PN022', 'KT022', 'NVL031', 34.42),
    ('PN021', 'KT021', 'NVL041', 231),
    ('PN022', 'KT022', 'NVL041', 189),
    ('PN021', 'KT021', 'NVL051', 990),
    ('PN022', 'KT022', 'NVL051', 810),
    ('PN023', 'KT023', 'NVL012', 179),
    ('PN024', 'KT024', 'NVL012', 157),
    ('PN023', 'KT023', 'NVL032', 53.90),
    ('PN024', 'KT024', 'NVL032', 44.10),
    ('PN023', 'KT023', 'NVL042', 477),
    ('PN024', 'KT024', 'NVL042', 391),
    ('PN023', 'KT023', 'NVL052', 924),
    ('PN024', 'KT024', 'NVL052', 756),
    ('PN025', 'KT025', 'NVL013', 535),
    ('PN026', 'KT026', 'NVL013', 437),
    ('PN025', 'KT025', 'NVL033', 170.28),
    ('PN026', 'KT026', 'NVL033', 139.32),
    ('PN025', 'KT025', 'NVL043', 1346.40),
    ('PN026', 'KT026', 'NVL043', 1101.60),
    ('PN025', 'KT025', 'NVL053', 3168),
    ('PN026', 'KT026', 'NVL053', 2592),
    ('PN027', 'KT027', 'NVL014', 132.00),
    ('PN028', 'KT028', 'NVL014', 108.00),
    ('PN027', 'KT027', 'NVL034', 45),
    ('PN028', 'KT028', 'NVL034', 37),
    ('PN027', 'KT027', 'NVL044', 326),
    ('PN028', 'KT028', 'NVL044', 266),
    ('PN027', 'KT027', 'NVL054', 880),
    ('PN028', 'KT028', 'NVL054', 720),
    ('PN029', 'KT029', 'NVL015', 350.29),
    ('PN030', 'KT030', 'NVL015', 309.71),
    ('PN029', 'KT029', 'NVL035', 77.00),
    ('PN030', 'KT030', 'NVL035', 63.00),
    ('PN029', 'KT029', 'NVL045', 550),
    ('PN030', 'KT030', 'NVL045', 450),
    ('PN029', 'KT029', 'NVL055', 2640),
    ('PN030', 'KT030', 'NVL055', 2160),
    ('PN031', 'KT031', 'NVL016', 163.02),
    ('PN032', 'KT032', 'NVL016', 133.38),
    ('PN031', 'KT031', 'NVL036', 61.49),
    ('PN032', 'KT032', 'NVL036', 50.31),
    ('PN031', 'KT031', 'NVL046', 400),
    ('PN032', 'KT032', 'NVL046', 328),
    ('PN031', 'KT031', 'NVL056', 858),
    ('PN032', 'KT032', 'NVL056', 702),
    ('PN033', 'KT033', 'NVL017', 408.38),
    ('PN034', 'KT034', 'NVL017', 334.12),
    ('PN033', 'KT033', 'NVL037', 155),
    ('PN034', 'KT034', 'NVL037', 126),
    ('PN033', 'KT033', 'NVL047', 938),
    ('PN034', 'KT034', 'NVL047', 767),
    ('PN033', 'KT033', 'NVL057', 2420),
    ('PN034', 'KT034', 'NVL057', 1980),
    ('PN035', 'KT035', 'NVL018', 143.30),
    ('PN036', 'KT036', 'NVL018', 126.70),
    ('PN035', 'KT035', 'NVL038', 34.65),
    ('PN036', 'KT036', 'NVL038', 28.35),
    ('PN035', 'KT035', 'NVL048', 337),
    ('PN036', 'KT036', 'NVL048', 275),
    ('PN035', 'KT035', 'NVL058', 990),
    ('PN036', 'KT036', 'NVL058', 810),
    ('PN037', 'KT037', 'NVL019', 290.40),
    ('PN038', 'KT038', 'NVL019', 237.60),
    ('PN037', 'KT037', 'NVL039', 75.68),
    ('PN038', 'KT038', 'NVL039', 61.92),
    ('PN037', 'KT037', 'NVL049', 651),
    ('PN038', 'KT038', 'NVL049', 533),
    ('PN037', 'KT037', 'NVL059', 2112),
    ('PN038', 'KT038', 'NVL059', 1728),
    ('PN039', 'KT039', 'NVL020', 401.28),
    ('PN040', 'KT040', 'NVL020', 328.32),
    ('PN039', 'KT039', 'NVL040', 179.52),
    ('PN040', 'KT040', 'NVL040', 146.88),
    ('PN039', 'KT039', 'NVL050', 880),
    ('PN040', 'KT040', 'NVL050', 720),
    ('PN039', 'KT039', 'NVL060', 2112),
    ('PN040', 'KT040', 'NVL060', 1728),
    ('PN041', 'KT041', 'NVL021', 143.30),
    ('PN042', 'KT042', 'NVL021', 126.70),
    ('PN041', 'KT041', 'NVL031', 38.50),
    ('PN042', 'KT042', 'NVL031', 31.50),
    ('PN041', 'KT041', 'NVL041', 308),
    ('PN042', 'KT042', 'NVL041', 252),
    ('PN041', 'KT041', 'NVL051', 880),
    ('PN042', 'KT042', 'NVL051', 720),
    ('PN043', 'KT043', 'NVL022', 297.00),
    ('PN044', 'KT044', 'NVL022', 243.00),
    ('PN043', 'KT043', 'NVL032', 85.14),
    ('PN044', 'KT044', 'NVL032', 69.66),
    ('PN043', 'KT043', 'NVL042', 614),
    ('PN044', 'KT044', 'NVL042', 502),
    ('PN043', 'KT043', 'NVL052', 1980),
    ('PN044', 'KT044', 'NVL052', 1620),
    ('PN045', 'KT045', 'NVL023', 409),
    ('PN046', 'KT046', 'NVL023', 334),
    ('PN045', 'KT045', 'NVL033', 126.23),
    ('PN046', 'KT046', 'NVL033', 103.27),
    ('PN045', 'KT045', 'NVL043', 841.50),
    ('PN046', 'KT046', 'NVL043', 688.50),
    ('PN045', 'KT045', 'NVL053', 2970),
    ('PN046', 'KT046', 'NVL053', 2430),
    ('PN047', 'KT047', 'NVL024', 318),
    ('PN047', 'KT047', 'NVL034', 96),
    ('PN047', 'KT047', 'NVL044', 1018),
    ('PN047', 'KT047', 'NVL054', 1650),
    ('PN049', 'KT049', 'NVL025', 223),
    ('PN049', 'KT049', 'NVL035', 70.95),
    ('PN049', 'KT049', 'NVL045', 413),
    ('PN049', 'KT049', 'NVL055', 1320),
    ('PN051', 'KT051', 'NVL026', 231),
    ('PN051', 'KT051', 'NVL036', 78.54),
    ('PN051', 'KT051', 'NVL046', 431),
    ('PN051', 'KT051', 'NVL056', 1540);

-- CHI TIẾT PHIẾU NHẬP


-- PHIẾU TRẢ HÀNG
INSERT INTO dbo.PHIEUTRAHANG (MaPhieuTra, NgayTra, LyDoTra, GhiChu, MaNV) VALUES
    ('PT001', '2026-10-06', N'Ván plywood: Ván bị tách lớp ở mép.', N'Trả 10 tấm; yêu cầu giao bù.', 'NV003'),
    ('PT002', '2026-10-09', N'Gỗ thông ghép: Tấm gỗ bị cong vênh.', N'Trả 13 tấm; yêu cầu giao bù.', 'NV006'),
    ('PT003', '2026-10-14', N'Ván veneer óc chó: Màu veneer lệch mẫu đã duyệt.', N'Trả 6 tấm; yêu cầu giao bù.', 'NV001'),
    ('PT004', '2026-10-16', N'Mút D30: Mút không đủ độ dày.', N'Trả 6 tấm; yêu cầu giao bù.', 'NV004'),
    ('PT005', '2026-10-19', N'Vải polyester: Vải có lỗi dệt.', N'Trả 12.71 mét; yêu cầu giao bù.', 'NV007'),
    ('PT006', '2026-10-22', N'Da PU: Bề mặt da PU bị bong tróc.', N'Trả 5.2 mét; yêu cầu giao bù.', 'NV002'),
    ('PT007', '2026-10-25', N'Lò xo ziczac: Lò xo biến dạng.', N'Trả 5.2 mét; yêu cầu giao bù.', 'NV005'),
    ('PT008', '2026-10-29', N'Chân sofa gỗ cao su: Chân gỗ có vết nứt.', N'Trả 12 cái; yêu cầu giao bù.', 'NV008');

-- CHI TIẾT PHIẾU TRẢ
INSERT INTO dbo.CHITIETPHIEUTRAHANG (MaPhieuTra, MaKiemTra, MaNVL, SoLuongTra, PhuongAnKhacPhuc) VALUES
    ('PT001', 'KT005', 'NVL003', 10, N'Giao bù'),
    ('PT002', 'KT011', 'NVL006', 13, N'Giao bù'),
    ('PT003', 'KT017', 'NVL009', 6, N'Giao bù'),
    ('PT004', 'KT023', 'NVL012', 6, N'Giao bù'),
    ('PT005', 'KT029', 'NVL015', 12.71, N'Giao bù'),
    ('PT006', 'KT035', 'NVL018', 5.20, N'Giao bù'),
    ('PT007', 'KT041', 'NVL021', 5.20, N'Giao bù'),
    ('PT008', 'KT047', 'NVL024', 12, N'Giao bù');

-- Gắn dữ liệu giao bù mẫu vào dòng giao hàng (giữ cả lượng giao thường).
UPDATE g SET MaPhieuTra=x.MaPhieuTra, MaKiemTra=x.MaKiemTra, SoLuongBu=x.SoLuongBu
FROM dbo.CHITIETGIAOHANG g
JOIN (VALUES
('DG006', 'NVL003', 'PT001', 'KT005', 10),
    ('DG012', 'NVL006', 'PT002', 'KT011', 13),
    ('DG018', 'NVL009', 'PT003', 'KT017', 6),
    ('DG024', 'NVL012', 'PT004', 'KT023', 6),
    ('DG030', 'NVL015', 'PT005', 'KT029', 12.71),
    ('DG036', 'NVL018', 'PT006', 'KT035', 5.20),
    ('DG042', 'NVL021', 'PT007', 'KT041', 5.20)
) x(MaDotGiao,MaNVL,MaPhieuTra,MaKiemTra,SoLuongBu)
ON g.MaDotGiao=x.MaDotGiao AND g.MaNVL=x.MaNVL;
IF @@ROWCOUNT <> 7 THROW 50990,N'Thiếu dòng giao bù mẫu khi tích hợp.',1;

-- ĐỐI CHIẾU CÔNG NỢ
INSERT INTO dbo.DOICHIEUCONGNO (MaDoiChieu, TuNgay, DenNgay, NgayThuMuaXacNhan, NgayHoanTatChot, TrangThai, GhiChu, MaNCC, MaNVLap, MaNVRaSoat) VALUES
    ('DC001', '2026-10-03', '2026-10-08', '2026-10-09', '2026-10-09', N'Đã chốt', N'Đã đối chiếu số lượng, đơn giá và chứng từ nhập kho.', 'NCC001', 'NV001', 'NV019'),
    ('DC002', '2026-10-04', '2026-10-09', '2026-10-10', '2026-10-10', N'Đã chốt', N'Đã đối chiếu số lượng, đơn giá và chứng từ nhập kho.', 'NCC002', 'NV002', 'NV020'),
    ('DC003', '2026-10-05', '2026-10-10', '2026-10-11', '2026-10-11', N'Đã chốt', N'Đã đối chiếu số lượng, đơn giá và chứng từ nhập kho.', 'NCC003', 'NV003', 'NV021'),
    ('DC004', '2026-10-07', '2026-10-13', '2026-10-13', '2026-10-14', N'Đã chốt', N'Đã đối chiếu số lượng, đơn giá và chứng từ nhập kho.', 'NCC004', 'NV004', 'NV022'),
    ('DC005', '2026-10-07', '2026-10-13', '2026-10-13', '2026-10-14', N'Đã chốt', N'Đã đối chiếu số lượng, đơn giá và chứng từ nhập kho.', 'NCC005', 'NV005', 'NV019'),
    ('DC006', '2026-10-08', '2026-10-14', '2026-10-14', '2026-10-15', N'Đã chốt', N'Đã đối chiếu số lượng, đơn giá và chứng từ nhập kho.', 'NCC006', 'NV006', 'NV020'),
    ('DC007', '2026-10-09', '2026-10-15', '2026-10-15', '2026-10-16', N'Đã chốt', N'Đã đối chiếu số lượng, đơn giá và chứng từ nhập kho.', 'NCC007', 'NV007', 'NV021'),
    ('DC008', '2026-10-10', '2026-10-16', '2026-10-16', '2026-10-17', N'Đã chốt', N'Đã đối chiếu số lượng, đơn giá và chứng từ nhập kho.', 'NCC008', 'NV008', 'NV022'),
    ('DC009', '2026-10-12', '2026-10-18', '2026-10-18', '2026-10-19', N'Đã chốt', N'Đã đối chiếu số lượng, đơn giá và chứng từ nhập kho.', 'NCC009', 'NV001', 'NV019'),
    ('DC010', '2026-10-12', '2026-10-18', '2026-10-18', '2026-10-19', N'Đã chốt', N'Đã đối chiếu số lượng, đơn giá và chứng từ nhập kho.', 'NCC010', 'NV002', 'NV020'),
    ('DC011', '2026-10-13', '2026-10-19', '2026-10-19', '2026-10-20', N'Đã chốt', N'Đã đối chiếu số lượng, đơn giá và chứng từ nhập kho.', 'NCC011', 'NV003', 'NV021'),
    ('DC012', '2026-10-14', '2026-10-20', '2026-10-20', '2026-10-21', N'Đã chốt', N'Đã đối chiếu số lượng, đơn giá và chứng từ nhập kho.', 'NCC012', 'NV004', 'NV022'),
    ('DC013', '2026-10-15', '2026-10-21', '2026-10-21', '2026-10-22', N'Đã chốt', N'Đã đối chiếu số lượng, đơn giá và chứng từ nhập kho.', 'NCC013', 'NV005', 'NV019'),
    ('DC014', '2026-10-17', '2026-10-23', '2026-10-23', '2026-10-24', N'Đã chốt', N'Đã đối chiếu số lượng, đơn giá và chứng từ nhập kho.', 'NCC014', 'NV006', 'NV020'),
    ('DC015', '2026-10-17', '2026-10-23', '2026-10-23', '2026-10-24', N'Đã chốt', N'Đã đối chiếu số lượng, đơn giá và chứng từ nhập kho.', 'NCC015', 'NV007', 'NV021'),
    ('DC016', '2026-10-18', '2026-10-24', '2026-10-24', '2026-10-25', N'Đã chốt', N'Đã đối chiếu số lượng, đơn giá và chứng từ nhập kho.', 'NCC016', 'NV008', 'NV022'),
    ('DC017', '2026-10-19', '2026-10-25', '2026-10-25', '2026-10-26', N'Đã chốt', N'Đã đối chiếu số lượng, đơn giá và chứng từ nhập kho.', 'NCC017', 'NV001', 'NV019'),
    ('DC018', '2026-10-20', '2026-10-26', '2026-10-26', '2026-10-27', N'Đã chốt', N'Đã đối chiếu số lượng, đơn giá và chứng từ nhập kho.', 'NCC018', 'NV002', 'NV020'),
    ('DC019', '2026-10-22', '2026-10-28', '2026-10-28', '2026-10-29', N'Đã chốt', N'Đã đối chiếu số lượng, đơn giá và chứng từ nhập kho.', 'NCC019', 'NV003', 'NV021'),
    ('DC020', '2026-10-22', '2026-10-28', '2026-10-28', '2026-10-29', N'Đã chốt', N'Đã đối chiếu số lượng, đơn giá và chứng từ nhập kho.', 'NCC020', 'NV004', 'NV022'),
    ('DC021', '2026-10-23', '2026-10-29', '2026-10-29', '2026-10-30', N'Đã chốt', N'Đã đối chiếu số lượng, đơn giá và chứng từ nhập kho.', 'NCC021', 'NV005', 'NV019'),
    ('DC022', '2026-10-24', '2026-10-30', '2026-10-30', '2026-10-31', N'Đã chốt', N'Đã đối chiếu số lượng, đơn giá và chứng từ nhập kho.', 'NCC022', 'NV006', 'NV020'),
    ('DC023', '2026-10-25', '2026-10-31', '2026-10-31', '2026-11-01', N'Đã chốt', N'Đã đối chiếu số lượng, đơn giá và chứng từ nhập kho.', 'NCC023', 'NV007', 'NV021'),
    ('DC024', '2026-10-27', '2026-11-02', NULL, NULL, N'Chờ thu mua xác nhận', N'Đối chiếu phần hàng đã nhập; còn đợt giao tiếp theo.', 'NCC024', 'NV008', NULL),
    ('DC025', '2026-10-27', '2026-11-02', NULL, NULL, N'Chờ thu mua xác nhận', N'Đối chiếu phần hàng đã nhập; còn đợt giao tiếp theo.', 'NCC025', 'NV001', NULL);

-- CHI TIẾT ĐỐI CHIẾU
INSERT INTO dbo.CHITIETDOICHIEUCONGNO (MaDongDoiChieu, SoDonDatMuaNCC, MaHangNCC, DienGiaiNCC, SoLuongNCC, DonGiaNCC, ThanhTienNCC, KetQuaDoiChieu, NoiDungXuLy, MaDoiChieu) VALUES
    ('DCD0001', N'DDM001', N'NCC001-NVL001', N'Ván MDF chống ẩm', 695, 520000, 361400000, N'Khớp', NULL, 'DC001'),
    ('DCD0002', N'DDM001', N'NCC001-NVL031', N'Keo sữa', 220.00, 52000, 11440000, N'Khớp', NULL, 'DC001'),
    ('DCD0003', N'DDM001', N'NCC001-NVL041', N'Thùng carton 5 lớp', 1400, 42000, 58800000, N'Khớp', NULL, 'DC001'),
    ('DCD0004', N'DDM001', N'NCC001-NVL051', N'Bulong M6', 4000, 3200, 12800000, N'Khớp', NULL, 'DC001'),
    ('DCD0005', N'DDM002', N'NCC002-NVL002', N'Ván MDF thường', 1240, 434300, 538532000, N'Khớp', NULL, 'DC002'),
    ('DCD0006', N'DDM002', N'NCC002-NVL032', N'Keo phun', 424.00, 89890, 38113360, N'Khớp', NULL, 'DC002'),
    ('DCD0007', N'DDM002', N'NCC002-NVL042', N'Màng PE quấn hàng', 2480, 78780, 195374400, N'Khớp', NULL, 'DC002'),
    ('DCD0008', N'DDM002', N'NCC002-NVL052', N'Ecu M6', 8000, 1212, 9696000, N'Khớp', NULL, 'DC002'),
    ('DCD0009', N'DDM003', N'NCC003-NVL003', N'Ván plywood', 510, 703800, 358938000, N'Khớp', NULL, 'DC003'),
    ('DCD0010', N'DDM003', N'NCC003-NVL033', N'Keo hotmelt', 108.00, 120360, 12998880, N'Khớp', NULL, 'DC003'),
    ('DCD0011', N'DDM003', N'NCC003-NVL043', N'Xốp EPE', 1020.00, 15300, 15606000, N'Khớp', NULL, 'DC003'),
    ('DCD0012', N'DDM003', N'NCC003-NVL053', N'Long đền M6', 3600, 663, 2386800, N'Khớp', NULL, 'DC003'),
    ('DCD0013', N'DDM004', N'NCC004-NVL004', N'Ván PB phủ melamine', 310, 489250, 151667500, N'Khớp', NULL, 'DC004'),
    ('DCD0014', N'DDM004', N'NCC004-NVL034', N'Chỉ may polyester', 110, 78280, 8610800, N'Khớp', NULL, 'DC004'),
    ('DCD0015', N'DDM004', N'NCC004-NVL044', N'Túi PE', 925, 7725, 7145625, N'Khớp', NULL, 'DC004'),
    ('DCD0016', N'DDM004', N'NCC004-NVL054', N'Vít gỗ 4x40', 1500, 464, 696000, N'Khớp', NULL, 'DC004'),
    ('DCD0017', N'DDM005', N'NCC005-NVL005', N'Gỗ cao su ghép', 1668, 790400, 1318387200, N'Khớp', NULL, 'DC005'),
    ('DCD0018', N'DDM005', N'NCC005-NVL035', N'Khóa kéo', 636.00, 18720, 11905920, N'Khớp', NULL, 'DC005'),
    ('DCD0019', N'DDM005', N'NCC005-NVL045', N'Dây đai PP', 3000, 130000, 390000000, N'Khớp', NULL, 'DC005'),
    ('DCD0020', N'DDM005', N'NCC005-NVL055', N'Vít gỗ 4x60', 9600, 645, 6192000, N'Khớp', NULL, 'DC005'),
    ('DCD0021', N'DDM006', N'NCC006-NVL006', N'Gỗ thông ghép', 698, 820000, 572360000, N'Khớp', NULL, 'DC006'),
    ('DCD0022', N'DDM006', N'NCC006-NVL036', N'Dây viền sofa', 162.00, 12000, 1944000, N'Khớp', NULL, 'DC006'),
    ('DCD0023', N'DDM006', N'NCC006-NVL046', N'Tem nhãn sản phẩm', 1260, 1500, 1890000, N'Khớp', NULL, 'DC006'),
    ('DCD0024', N'DDM006', N'NCC006-NVL056', N'Bản lề giảm chấn', 4500, 48000, 216000000, N'Khớp', NULL, 'DC006'),
    ('DCD0025', N'DDM007', N'NCC007-NVL007', N'Gỗ keo ghép', 1020, 717100, 731442000, N'Khớp', NULL, 'DC007'),
    ('DCD0026', N'DDM007', N'NCC007-NVL037', N'Giấy nhám', 264, 6565, 1733160, N'Khớp', NULL, 'DC007'),
    ('DCD0027', N'DDM007', N'NCC007-NVL047', N'Pallet gỗ', 1860, 186850, 347541000, N'Khớp', NULL, 'DC007'),
    ('DCD0028', N'DDM007', N'NCC007-NVL057', N'Ray bi 3 tầng', 7200, 126250, 909000000, N'Đã xử lý chênh lệch', N'Nhà cung cấp đã điều chỉnh bảng kê theo số lượng và đơn giá của PO.', 'DC007'),
    ('DCD0029', N'DDM008', N'NCC008-NVL008', N'Ván veneer sồi', 434, 999600, 433826400, N'Khớp', NULL, 'DC008'),
    ('DCD0030', N'DDM008', N'NCC008-NVL038', N'Sơn PU', 185.50, 137700, 25543350, N'Khớp', NULL, 'DC008'),
    ('DCD0031', N'DDM008', N'NCC008-NVL048', N'Nẹp góc carton', 1190, 6324, 7525560, N'Đã xử lý chênh lệch', N'Nhà cung cấp đã điều chỉnh bảng kê theo số lượng và đơn giá của PO.', 'DC008'),
    ('DCD0032', N'DDM008', N'NCC008-NVL058', N'Chân tăng chỉnh', 2100, 9690, 20349000, N'Khớp', NULL, 'DC008'),
    ('DCD0033', N'DDM009', N'NCC009-NVL009', N'Ván veneer óc chó', 334, 1287500, 430025000, N'Khớp', NULL, 'DC009'),
    ('DCD0034', N'DDM009', N'NCC009-NVL039', N'Dung môi pha sơn', 86.40, 70040, 6051456, N'Đã xử lý chênh lệch', N'Nhà cung cấp đã điều chỉnh bảng kê theo số lượng và đơn giá của PO.', 'DC009'),
    ('DCD0035', N'DDM009', N'NCC009-NVL049', N'Băng keo đóng gói', 888, 22660, 20122080, N'Khớp', NULL, 'DC009'),
    ('DCD0036', N'DDM009', N'NCC009-NVL059', N'Nút nhựa bịt chân', 1920, 1854, 3559680, N'Khớp', NULL, 'DC009'),
    ('DCD0037', N'DDM010', N'NCC010-NVL010', N'Ván HDF', 744, 634400, 471993600, N'Đã xử lý chênh lệch', N'Nhà cung cấp đã điều chỉnh bảng kê theo số lượng và đơn giá của PO.', 'DC010'),
    ('DCD0038', N'DDM010', N'NCC010-NVL040', N'Màu stain', 211.20, 150800, 31848960, N'Khớp', NULL, 'DC010'),
    ('DCD0039', N'DDM010', N'NCC010-NVL050', N'Túi hút ẩm', 1200, 2912, 3494400, N'Khớp', NULL, 'DC010'),
    ('DCD0040', N'DDM010', N'NCC010-NVL060', N'Đệm cao su chống trượt', 4800, 2496, 11980800, N'Khớp', NULL, 'DC010'),
    ('DCD0041', N'DDM011', N'NCC011-NVL011', N'Mút D25', 248, 390000, 96720000, N'Khớp', NULL, 'DC011'),
    ('DCD0042', N'DDM011', N'NCC011-NVL031', N'Keo sữa', 76.50, 52000, 3978000, N'Khớp', NULL, 'DC011'),
    ('DCD0043', N'DDM011', N'NCC011-NVL041', N'Thùng carton 5 lớp', 420, 42000, 17640000, N'Khớp', NULL, 'DC011'),
    ('DCD0044', N'DDM011', N'NCC011-NVL051', N'Bulong M6', 1800, 3200, 5760000, N'Khớp', NULL, 'DC011'),
    ('DCD0045', N'DDM012', N'NCC012-NVL012', N'Mút D30', 336, 474700, 159499200, N'Khớp', NULL, 'DC012'),
    ('DCD0046', N'DDM012', N'NCC012-NVL032', N'Keo phun', 98.00, 89890, 8809220, N'Khớp', NULL, 'DC012'),
    ('DCD0047', N'DDM012', N'NCC012-NVL042', N'Màng PE quấn hàng', 868, 78780, 68381040, N'Khớp', NULL, 'DC012'),
    ('DCD0048', N'DDM012', N'NCC012-NVL052', N'Ecu M6', 1680, 1212, 2036160, N'Khớp', NULL, 'DC012'),
    ('DCD0049', N'DDM013', N'NCC013-NVL013', N'Mút D40', 972, 601800, 584949600, N'Khớp', NULL, 'DC013'),
    ('DCD0050', N'DDM013', N'NCC013-NVL033', N'Keo hotmelt', 309.60, 120360, 37263456, N'Khớp', NULL, 'DC013'),
    ('DCD0051', N'DDM013', N'NCC013-NVL043', N'Xốp EPE', 2448.00, 15300, 37454400, N'Khớp', NULL, 'DC013'),
    ('DCD0052', N'DDM013', N'NCC013-NVL053', N'Long đền M6', 5760, 663, 3818880, N'Khớp', NULL, 'DC013'),
    ('DCD0053', N'DDM014', N'NCC014-NVL014', N'Bông gòn polyester', 240.00, 80340, 19281600, N'Khớp', NULL, 'DC014'),
    ('DCD0054', N'DDM014', N'NCC014-NVL034', N'Chỉ may polyester', 82, 78280, 6418960, N'Khớp', NULL, 'DC014'),
    ('DCD0055', N'DDM014', N'NCC014-NVL044', N'Túi PE', 592, 7725, 4573200, N'Khớp', NULL, 'DC014'),
    ('DCD0056', N'DDM014', N'NCC014-NVL054', N'Vít gỗ 4x40', 1600, 464, 742400, N'Khớp', NULL, 'DC014'),
    ('DCD0057', N'DDM015', N'NCC015-NVL015', N'Vải polyester', 660.00, 150800, 99528000, N'Khớp', NULL, 'DC015'),
    ('DCD0058', N'DDM015', N'NCC015-NVL035', N'Khóa kéo', 140.00, 18720, 2620800, N'Khớp', NULL, 'DC015'),
    ('DCD0059', N'DDM015', N'NCC015-NVL045', N'Dây đai PP', 1000, 130000, 130000000, N'Khớp', NULL, 'DC015'),
    ('DCD0060', N'DDM015', N'NCC015-NVL055', N'Vít gỗ 4x60', 4800, 645, 3096000, N'Khớp', NULL, 'DC015'),
    ('DCD0061', N'DDM016', N'NCC016-NVL016', N'Vải nỉ', 296.40, 128000, 37939200, N'Khớp', NULL, 'DC016'),
    ('DCD0062', N'DDM016', N'NCC016-NVL036', N'Dây viền sofa', 111.80, 12000, 1341600, N'Khớp', NULL, 'DC016'),
    ('DCD0063', N'DDM016', N'NCC016-NVL046', N'Tem nhãn sản phẩm', 728, 1500, 1092000, N'Khớp', NULL, 'DC016'),
    ('DCD0064', N'DDM016', N'NCC016-NVL056', N'Bản lề giảm chấn', 1560, 48000, 74880000, N'Khớp', NULL, 'DC016'),
    ('DCD0065', N'DDM017', N'NCC017-NVL017', N'Vải bố', 742.50, 166650, 123737625, N'Khớp', NULL, 'DC017'),
    ('DCD0066', N'DDM017', N'NCC017-NVL037', N'Giấy nhám', 281, 6565, 1844765, N'Khớp', NULL, 'DC017'),
    ('DCD0067', N'DDM017', N'NCC017-NVL047', N'Pallet gỗ', 1705, 186850, 318579250, N'Khớp', NULL, 'DC017'),
    ('DCD0068', N'DDM017', N'NCC017-NVL057', N'Ray bi 3 tầng', 4400, 126250, 555500000, N'Khớp', NULL, 'DC017'),
    ('DCD0069', N'DDM018', N'NCC018-NVL018', N'Da PU', 270.00, 219300, 59211000, N'Khớp', NULL, 'DC018'),
    ('DCD0070', N'DDM018', N'NCC018-NVL038', N'Sơn PU', 63.00, 137700, 8675100, N'Khớp', NULL, 'DC018'),
    ('DCD0071', N'DDM018', N'NCC018-NVL048', N'Nẹp góc carton', 612, 6324, 3870288, N'Khớp', NULL, 'DC018'),
    ('DCD0072', N'DDM018', N'NCC018-NVL058', N'Chân tăng chỉnh', 1800, 9690, 17442000, N'Đã xử lý chênh lệch', N'Nhà cung cấp đã điều chỉnh bảng kê theo số lượng và đơn giá của PO.', 'DC018'),
    ('DCD0073', N'DDM019', N'NCC019-NVL019', N'Da microfiber', 528.00, 375950, 198501600, N'Khớp', NULL, 'DC019'),
    ('DCD0074', N'DDM019', N'NCC019-NVL039', N'Dung môi pha sơn', 137.60, 70040, 9637504, N'Khớp', NULL, 'DC019'),
    ('DCD0075', N'DDM019', N'NCC019-NVL049', N'Băng keo đóng gói', 1184, 22660, 26829440, N'Đã xử lý chênh lệch', N'Nhà cung cấp đã điều chỉnh bảng kê theo số lượng và đơn giá của PO.', 'DC019'),
    ('DCD0076', N'DDM019', N'NCC019-NVL059', N'Nút nhựa bịt chân', 3840, 1854, 7119360, N'Khớp', NULL, 'DC019'),
    ('DCD0077', N'DDM020', N'NCC020-NVL020', N'Vải nhung', 729.60, 202800, 147962880, N'Khớp', NULL, 'DC020'),
    ('DCD0078', N'DDM020', N'NCC020-NVL040', N'Màu stain', 326.40, 150800, 49221120, N'Đã xử lý chênh lệch', N'Nhà cung cấp đã điều chỉnh bảng kê theo số lượng và đơn giá của PO.', 'DC020'),
    ('DCD0079', N'DDM020', N'NCC020-NVL050', N'Túi hút ẩm', 1600, 2912, 4659200, N'Khớp', NULL, 'DC020'),
    ('DCD0080', N'DDM020', N'NCC020-NVL060', N'Đệm cao su chống trượt', 3840, 2496, 9584640, N'Khớp', NULL, 'DC020'),
    ('DCD0081', N'DDM021', N'NCC021-NVL021', N'Lò xo ziczac', 270.00, 28000, 7560000, N'Đã xử lý chênh lệch', N'Nhà cung cấp đã điều chỉnh bảng kê theo số lượng và đơn giá của PO.', 'DC021'),
    ('DCD0082', N'DDM021', N'NCC021-NVL031', N'Keo sữa', 70.00, 52000, 3640000, N'Khớp', NULL, 'DC021'),
    ('DCD0083', N'DDM021', N'NCC021-NVL041', N'Thùng carton 5 lớp', 560, 42000, 23520000, N'Khớp', NULL, 'DC021'),
    ('DCD0084', N'DDM021', N'NCC021-NVL051', N'Bulong M6', 1600, 3200, 5120000, N'Khớp', NULL, 'DC021'),
    ('DCD0085', N'DDM022', N'NCC022-NVL022', N'Dây đai thun sofa', 540.00, 34340, 18543600, N'Khớp', NULL, 'DC022'),
    ('DCD0086', N'DDM022', N'NCC022-NVL032', N'Keo phun', 154.80, 89890, 13914972, N'Khớp', NULL, 'DC022'),
    ('DCD0087', N'DDM022', N'NCC022-NVL042', N'Màng PE quấn hàng', 1116, 78780, 87918480, N'Khớp', NULL, 'DC022'),
    ('DCD0088', N'DDM022', N'NCC022-NVL052', N'Ecu M6', 3600, 1212, 4363200, N'Khớp', NULL, 'DC022'),
    ('DCD0089', N'DDM023', N'NCC023-NVL023', N'Chân sofa sắt sơn tĩnh điện', 743, 69360, 51534480, N'Khớp', NULL, 'DC023'),
    ('DCD0090', N'DDM023', N'NCC023-NVL033', N'Keo hotmelt', 229.50, 120360, 27622620, N'Khớp', NULL, 'DC023'),
    ('DCD0091', N'DDM023', N'NCC023-NVL043', N'Xốp EPE', 1530.00, 15300, 23409000, N'Khớp', NULL, 'DC023'),
    ('DCD0092', N'DDM023', N'NCC023-NVL053', N'Long đền M6', 5400, 663, 3580200, N'Khớp', NULL, 'DC023'),
    ('DCD0093', N'DDM024', N'NCC024-NVL024', N'Chân sofa gỗ cao su', 318, 53560, 17032080, N'Khớp', NULL, 'DC024'),
    ('DCD0094', N'DDM024', N'NCC024-NVL034', N'Chỉ may polyester', 96, 78280, 7514880, N'Khớp', NULL, 'DC024'),
    ('DCD0095', N'DDM024', N'NCC024-NVL044', N'Túi PE', 1018, 7725, 7864050, N'Khớp', NULL, 'DC024'),
    ('DCD0096', N'DDM024', N'NCC024-NVL054', N'Vít gỗ 4x40', 1650, 464, 765600, N'Khớp', NULL, 'DC024'),
    ('DCD0097', N'DDM025', N'NCC025-NVL025', N'Ray trượt ngăn kéo', 223, 88400, 19713200, N'Khớp', NULL, 'DC025'),
    ('DCD0098', N'DDM025', N'NCC025-NVL035', N'Khóa kéo', 70.95, 18720, 1328184, N'Khớp', NULL, 'DC025'),
    ('DCD0099', N'DDM025', N'NCC025-NVL045', N'Dây đai PP', 413, 130000, 53690000, N'Khớp', NULL, 'DC025'),
    ('DCD0100', N'DDM025', N'NCC025-NVL055', N'Vít gỗ 4x60', 1320, 645, 851400, N'Khớp', NULL, 'DC025');

-- Gắn dòng nhập mẫu vào dòng đối chiếu tương ứng; số lượng lấy từ dòng nhập.
UPDATE p SET MaDongDoiChieu=x.MaDongDoiChieu
FROM dbo.CHITIETPHIEUNHAPKHO p
JOIN (VALUES
('DCD0001', 'PN001', 'KT001', 'NVL001', 382),
    ('DCD0001', 'PN002', 'KT002', 'NVL001', 313),
    ('DCD0002', 'PN001', 'KT001', 'NVL031', 121.00),
    ('DCD0002', 'PN002', 'KT002', 'NVL031', 99.00),
    ('DCD0003', 'PN001', 'KT001', 'NVL041', 770),
    ('DCD0003', 'PN002', 'KT002', 'NVL041', 630),
    ('DCD0004', 'PN001', 'KT001', 'NVL051', 2200),
    ('DCD0004', 'PN002', 'KT002', 'NVL051', 1800),
    ('DCD0005', 'PN003', 'KT003', 'NVL002', 682),
    ('DCD0005', 'PN004', 'KT004', 'NVL002', 558),
    ('DCD0006', 'PN003', 'KT003', 'NVL032', 233.20),
    ('DCD0006', 'PN004', 'KT004', 'NVL032', 190.80),
    ('DCD0007', 'PN003', 'KT003', 'NVL042', 1364),
    ('DCD0007', 'PN004', 'KT004', 'NVL042', 1116),
    ('DCD0008', 'PN003', 'KT003', 'NVL052', 4400),
    ('DCD0008', 'PN004', 'KT004', 'NVL052', 3600),
    ('DCD0009', 'PN005', 'KT005', 'NVL003', 271),
    ('DCD0009', 'PN006', 'KT006', 'NVL003', 239),
    ('DCD0010', 'PN005', 'KT005', 'NVL033', 59.40),
    ('DCD0010', 'PN006', 'KT006', 'NVL033', 48.60),
    ('DCD0011', 'PN005', 'KT005', 'NVL043', 561.00),
    ('DCD0011', 'PN006', 'KT006', 'NVL043', 459.00),
    ('DCD0012', 'PN005', 'KT005', 'NVL053', 1980),
    ('DCD0012', 'PN006', 'KT006', 'NVL053', 1620),
    ('DCD0013', 'PN007', 'KT007', 'NVL004', 171),
    ('DCD0013', 'PN008', 'KT008', 'NVL004', 139),
    ('DCD0014', 'PN007', 'KT007', 'NVL034', 61),
    ('DCD0014', 'PN008', 'KT008', 'NVL034', 49),
    ('DCD0015', 'PN007', 'KT007', 'NVL044', 509),
    ('DCD0015', 'PN008', 'KT008', 'NVL044', 416),
    ('DCD0016', 'PN007', 'KT007', 'NVL054', 825),
    ('DCD0016', 'PN008', 'KT008', 'NVL054', 675),
    ('DCD0017', 'PN009', 'KT009', 'NVL005', 917),
    ('DCD0017', 'PN010', 'KT010', 'NVL005', 751),
    ('DCD0018', 'PN009', 'KT009', 'NVL035', 349.80),
    ('DCD0018', 'PN010', 'KT010', 'NVL035', 286.20),
    ('DCD0019', 'PN009', 'KT009', 'NVL045', 1650),
    ('DCD0019', 'PN010', 'KT010', 'NVL045', 1350),
    ('DCD0020', 'PN009', 'KT009', 'NVL055', 5280),
    ('DCD0020', 'PN010', 'KT010', 'NVL055', 4320),
    ('DCD0021', 'PN011', 'KT011', 'NVL006', 371),
    ('DCD0021', 'PN012', 'KT012', 'NVL006', 327),
    ('DCD0022', 'PN011', 'KT011', 'NVL036', 89.10),
    ('DCD0022', 'PN012', 'KT012', 'NVL036', 72.90),
    ('DCD0023', 'PN011', 'KT011', 'NVL046', 693),
    ('DCD0023', 'PN012', 'KT012', 'NVL046', 567),
    ('DCD0024', 'PN011', 'KT011', 'NVL056', 2475),
    ('DCD0024', 'PN012', 'KT012', 'NVL056', 2025),
    ('DCD0025', 'PN013', 'KT013', 'NVL007', 561),
    ('DCD0025', 'PN014', 'KT014', 'NVL007', 459),
    ('DCD0026', 'PN013', 'KT013', 'NVL037', 145),
    ('DCD0026', 'PN014', 'KT014', 'NVL037', 119),
    ('DCD0027', 'PN013', 'KT013', 'NVL047', 1023),
    ('DCD0027', 'PN014', 'KT014', 'NVL047', 837),
    ('DCD0028', 'PN013', 'KT013', 'NVL057', 3960),
    ('DCD0028', 'PN014', 'KT014', 'NVL057', 3240),
    ('DCD0029', 'PN015', 'KT015', 'NVL008', 239),
    ('DCD0029', 'PN016', 'KT016', 'NVL008', 195),
    ('DCD0030', 'PN015', 'KT015', 'NVL038', 102.03),
    ('DCD0030', 'PN016', 'KT016', 'NVL038', 83.47),
    ('DCD0031', 'PN015', 'KT015', 'NVL048', 655),
    ('DCD0031', 'PN016', 'KT016', 'NVL048', 535),
    ('DCD0032', 'PN015', 'KT015', 'NVL058', 1155),
    ('DCD0032', 'PN016', 'KT016', 'NVL058', 945),
    ('DCD0033', 'PN017', 'KT017', 'NVL009', 178),
    ('DCD0033', 'PN018', 'KT018', 'NVL009', 156),
    ('DCD0034', 'PN017', 'KT017', 'NVL039', 47.52),
    ('DCD0034', 'PN018', 'KT018', 'NVL039', 38.88),
    ('DCD0035', 'PN017', 'KT017', 'NVL049', 488),
    ('DCD0035', 'PN018', 'KT018', 'NVL049', 400),
    ('DCD0036', 'PN017', 'KT017', 'NVL059', 1056),
    ('DCD0036', 'PN018', 'KT018', 'NVL059', 864),
    ('DCD0037', 'PN019', 'KT019', 'NVL010', 409),
    ('DCD0037', 'PN020', 'KT020', 'NVL010', 335),
    ('DCD0038', 'PN019', 'KT019', 'NVL040', 116.16),
    ('DCD0038', 'PN020', 'KT020', 'NVL040', 95.04),
    ('DCD0039', 'PN019', 'KT019', 'NVL050', 660),
    ('DCD0039', 'PN020', 'KT020', 'NVL050', 540),
    ('DCD0040', 'PN019', 'KT019', 'NVL060', 2640),
    ('DCD0040', 'PN020', 'KT020', 'NVL060', 2160),
    ('DCD0041', 'PN021', 'KT021', 'NVL011', 136),
    ('DCD0041', 'PN022', 'KT022', 'NVL011', 112),
    ('DCD0042', 'PN021', 'KT021', 'NVL031', 42.08),
    ('DCD0042', 'PN022', 'KT022', 'NVL031', 34.42),
    ('DCD0043', 'PN021', 'KT021', 'NVL041', 231),
    ('DCD0043', 'PN022', 'KT022', 'NVL041', 189),
    ('DCD0044', 'PN021', 'KT021', 'NVL051', 990),
    ('DCD0044', 'PN022', 'KT022', 'NVL051', 810),
    ('DCD0045', 'PN023', 'KT023', 'NVL012', 179),
    ('DCD0045', 'PN024', 'KT024', 'NVL012', 157),
    ('DCD0046', 'PN023', 'KT023', 'NVL032', 53.90),
    ('DCD0046', 'PN024', 'KT024', 'NVL032', 44.10),
    ('DCD0047', 'PN023', 'KT023', 'NVL042', 477),
    ('DCD0047', 'PN024', 'KT024', 'NVL042', 391),
    ('DCD0048', 'PN023', 'KT023', 'NVL052', 924),
    ('DCD0048', 'PN024', 'KT024', 'NVL052', 756),
    ('DCD0049', 'PN025', 'KT025', 'NVL013', 535),
    ('DCD0049', 'PN026', 'KT026', 'NVL013', 437),
    ('DCD0050', 'PN025', 'KT025', 'NVL033', 170.28),
    ('DCD0050', 'PN026', 'KT026', 'NVL033', 139.32),
    ('DCD0051', 'PN025', 'KT025', 'NVL043', 1346.40),
    ('DCD0051', 'PN026', 'KT026', 'NVL043', 1101.60),
    ('DCD0052', 'PN025', 'KT025', 'NVL053', 3168),
    ('DCD0052', 'PN026', 'KT026', 'NVL053', 2592),
    ('DCD0053', 'PN027', 'KT027', 'NVL014', 132.00),
    ('DCD0053', 'PN028', 'KT028', 'NVL014', 108.00),
    ('DCD0054', 'PN027', 'KT027', 'NVL034', 45),
    ('DCD0054', 'PN028', 'KT028', 'NVL034', 37),
    ('DCD0055', 'PN027', 'KT027', 'NVL044', 326),
    ('DCD0055', 'PN028', 'KT028', 'NVL044', 266),
    ('DCD0056', 'PN027', 'KT027', 'NVL054', 880),
    ('DCD0056', 'PN028', 'KT028', 'NVL054', 720),
    ('DCD0057', 'PN029', 'KT029', 'NVL015', 350.29),
    ('DCD0057', 'PN030', 'KT030', 'NVL015', 309.71),
    ('DCD0058', 'PN029', 'KT029', 'NVL035', 77.00),
    ('DCD0058', 'PN030', 'KT030', 'NVL035', 63.00),
    ('DCD0059', 'PN029', 'KT029', 'NVL045', 550),
    ('DCD0059', 'PN030', 'KT030', 'NVL045', 450),
    ('DCD0060', 'PN029', 'KT029', 'NVL055', 2640),
    ('DCD0060', 'PN030', 'KT030', 'NVL055', 2160),
    ('DCD0061', 'PN031', 'KT031', 'NVL016', 163.02),
    ('DCD0061', 'PN032', 'KT032', 'NVL016', 133.38),
    ('DCD0062', 'PN031', 'KT031', 'NVL036', 61.49),
    ('DCD0062', 'PN032', 'KT032', 'NVL036', 50.31),
    ('DCD0063', 'PN031', 'KT031', 'NVL046', 400),
    ('DCD0063', 'PN032', 'KT032', 'NVL046', 328),
    ('DCD0064', 'PN031', 'KT031', 'NVL056', 858),
    ('DCD0064', 'PN032', 'KT032', 'NVL056', 702),
    ('DCD0065', 'PN033', 'KT033', 'NVL017', 408.38),
    ('DCD0065', 'PN034', 'KT034', 'NVL017', 334.12),
    ('DCD0066', 'PN033', 'KT033', 'NVL037', 155),
    ('DCD0066', 'PN034', 'KT034', 'NVL037', 126),
    ('DCD0067', 'PN033', 'KT033', 'NVL047', 938),
    ('DCD0067', 'PN034', 'KT034', 'NVL047', 767),
    ('DCD0068', 'PN033', 'KT033', 'NVL057', 2420),
    ('DCD0068', 'PN034', 'KT034', 'NVL057', 1980),
    ('DCD0069', 'PN035', 'KT035', 'NVL018', 143.30),
    ('DCD0069', 'PN036', 'KT036', 'NVL018', 126.70),
    ('DCD0070', 'PN035', 'KT035', 'NVL038', 34.65),
    ('DCD0070', 'PN036', 'KT036', 'NVL038', 28.35),
    ('DCD0071', 'PN035', 'KT035', 'NVL048', 337),
    ('DCD0071', 'PN036', 'KT036', 'NVL048', 275),
    ('DCD0072', 'PN035', 'KT035', 'NVL058', 990),
    ('DCD0072', 'PN036', 'KT036', 'NVL058', 810),
    ('DCD0073', 'PN037', 'KT037', 'NVL019', 290.40),
    ('DCD0073', 'PN038', 'KT038', 'NVL019', 237.60),
    ('DCD0074', 'PN037', 'KT037', 'NVL039', 75.68),
    ('DCD0074', 'PN038', 'KT038', 'NVL039', 61.92),
    ('DCD0075', 'PN037', 'KT037', 'NVL049', 651),
    ('DCD0075', 'PN038', 'KT038', 'NVL049', 533),
    ('DCD0076', 'PN037', 'KT037', 'NVL059', 2112),
    ('DCD0076', 'PN038', 'KT038', 'NVL059', 1728),
    ('DCD0077', 'PN039', 'KT039', 'NVL020', 401.28),
    ('DCD0077', 'PN040', 'KT040', 'NVL020', 328.32),
    ('DCD0078', 'PN039', 'KT039', 'NVL040', 179.52),
    ('DCD0078', 'PN040', 'KT040', 'NVL040', 146.88),
    ('DCD0079', 'PN039', 'KT039', 'NVL050', 880),
    ('DCD0079', 'PN040', 'KT040', 'NVL050', 720),
    ('DCD0080', 'PN039', 'KT039', 'NVL060', 2112),
    ('DCD0080', 'PN040', 'KT040', 'NVL060', 1728),
    ('DCD0081', 'PN041', 'KT041', 'NVL021', 143.30),
    ('DCD0081', 'PN042', 'KT042', 'NVL021', 126.70),
    ('DCD0082', 'PN041', 'KT041', 'NVL031', 38.50),
    ('DCD0082', 'PN042', 'KT042', 'NVL031', 31.50),
    ('DCD0083', 'PN041', 'KT041', 'NVL041', 308),
    ('DCD0083', 'PN042', 'KT042', 'NVL041', 252),
    ('DCD0084', 'PN041', 'KT041', 'NVL051', 880),
    ('DCD0084', 'PN042', 'KT042', 'NVL051', 720),
    ('DCD0085', 'PN043', 'KT043', 'NVL022', 297.00),
    ('DCD0085', 'PN044', 'KT044', 'NVL022', 243.00),
    ('DCD0086', 'PN043', 'KT043', 'NVL032', 85.14),
    ('DCD0086', 'PN044', 'KT044', 'NVL032', 69.66),
    ('DCD0087', 'PN043', 'KT043', 'NVL042', 614),
    ('DCD0087', 'PN044', 'KT044', 'NVL042', 502),
    ('DCD0088', 'PN043', 'KT043', 'NVL052', 1980),
    ('DCD0088', 'PN044', 'KT044', 'NVL052', 1620),
    ('DCD0089', 'PN045', 'KT045', 'NVL023', 409),
    ('DCD0089', 'PN046', 'KT046', 'NVL023', 334),
    ('DCD0090', 'PN045', 'KT045', 'NVL033', 126.23),
    ('DCD0090', 'PN046', 'KT046', 'NVL033', 103.27),
    ('DCD0091', 'PN045', 'KT045', 'NVL043', 841.50),
    ('DCD0091', 'PN046', 'KT046', 'NVL043', 688.50),
    ('DCD0092', 'PN045', 'KT045', 'NVL053', 2970),
    ('DCD0092', 'PN046', 'KT046', 'NVL053', 2430),
    ('DCD0093', 'PN047', 'KT047', 'NVL024', 318),
    ('DCD0094', 'PN047', 'KT047', 'NVL034', 96),
    ('DCD0095', 'PN047', 'KT047', 'NVL044', 1018),
    ('DCD0096', 'PN047', 'KT047', 'NVL054', 1650),
    ('DCD0097', 'PN049', 'KT049', 'NVL025', 223),
    ('DCD0098', 'PN049', 'KT049', 'NVL035', 70.95),
    ('DCD0099', 'PN049', 'KT049', 'NVL045', 413),
    ('DCD0100', 'PN049', 'KT049', 'NVL055', 1320)
) x(MaDongDoiChieu,MaPhieuNhap,MaKiemTra,MaNVL,SoLuongDoiChieu)
ON p.MaPhieuNhap=x.MaPhieuNhap AND p.MaKiemTra=x.MaKiemTra AND p.MaNVL=x.MaNVL AND p.SoLuongNhap=x.SoLuongDoiChieu;
IF @@ROWCOUNT <> 192 THROW 50990,N'Thiếu dòng đối chiếu mẫu khi tích hợp.',1;

-- PHÂN BỔ PHIẾU NHẬP CHO ĐỐI CHIẾU


-- HÓA ĐƠN NHÀ CUNG CẤP
INSERT INTO dbo.HOADONNHACUNGCAP (MaHoaDon, SoHoaDon, KyHieu, NgayHoaDon, TienTruocThue, TienThue, TongThanhToan, SoNgayThanhToan, HanThanhToan, MaDoiChieu) VALUES
    ('HDON001', '08000001', '1C26THW', '2026-10-10', 444440000, 35555200, 479995200, 30, '2026-11-08', 'DC001'),
    ('HDON002', '08000002', '1C26THW', '2026-10-11', 781715760, 62537261, 844253021, 45, '2026-11-24', 'DC002'),
    ('HDON003', '08000003', '1C26THW', '2026-10-12', 389929680, 31194374, 421124054, 60, '2026-12-10', 'DC003'),
    ('HDON004', '08000004', '1C26THW', '2026-10-14', 168119925, 13449594, 181569519, 30, '2026-11-13', 'DC004'),
    ('HDON005', '08000005', '1C26THW', '2026-10-14', 1726485120, 138118810, 1864603930, 45, '2026-11-28', 'DC005'),
    ('HDON006', '08000006', '1C26THW', '2026-10-15', 792194000, 63375520, 855569520, 60, '2026-12-14', 'DC006'),
    ('HDON007', '08000007', '1C26THW', '2026-10-16', 1989716160, 159177293, 2148893453, 30, '2026-11-15', 'DC007'),
    ('HDON008', '08000008', '1C26THW', '2026-10-17', 487244310, 38979545, 526223855, 45, '2026-12-01', 'DC008'),
    ('HDON009', '08000009', '1C26THW', '2026-10-19', 459758216, 36780657, 496538873, 60, '2026-12-18', 'DC009'),
    ('HDON010', '08000010', '1C26THW', '2026-10-19', 519317760, 41545421, 560863181, 30, '2026-11-18', 'DC010'),
    ('HDON011', '08000011', '1C26THW', '2026-10-20', 124098000, 9927840, 134025840, 45, '2026-12-04', 'DC011'),
    ('HDON012', '08000012', '1C26THW', '2026-10-21', 238725620, 19098050, 257823670, 60, '2026-12-20', 'DC012'),
    ('HDON013', '08000013', '1C26THW', '2026-10-22', 663486336, 53078907, 716565243, 30, '2026-11-21', 'DC013'),
    ('HDON014', '08000014', '1C26THW', '2026-10-24', 31016160, 2481293, 33497453, 45, '2026-12-08', 'DC014'),
    ('HDON015', '08000015', '1C26THW', '2026-10-24', 235244800, 18819584, 254064384, 60, '2026-12-23', 'DC015'),
    ('HDON016', '08000016', '1C26THW', '2026-10-25', 115252800, 9220224, 124473024, 30, '2026-11-24', 'DC016'),
    ('HDON017', '08000017', '1C26THW', '2026-10-26', 999661640, 79972931, 1079634571, 45, '2026-12-10', 'DC017'),
    ('HDON018', '08000018', '1C26THW', '2026-10-27', 89198388, 7135871, 96334259, 60, '2026-12-26', 'DC018'),
    ('HDON019', '08000019', '1C26THW', '2026-10-29', 242087904, 19367032, 261454936, 30, '2026-11-28', 'DC019'),
    ('HDON020', '08000020', '1C26THW', '2026-10-29', 211427840, 16914227, 228342067, 45, '2026-12-13', 'DC020'),
    ('HDON021', '08000021', '1C26THW', '2026-10-30', 39840000, 3187200, 43027200, 60, '2026-12-29', 'DC021'),
    ('HDON022', '08000022', '1C26THW', '2026-10-31', 124740252, 9979220, 134719472, 30, '2026-11-30', 'DC022'),
    ('HDON023', '08000023', '1C26THW', '2026-11-01', 106146300, 8491704, 114638004, 45, '2026-12-16', 'DC023');

-- THANH TOÁN HÓA ĐƠN
INSERT INTO dbo.THANHTOANHOADON (MaThanhToan, MaHoaDon, NgayThanhToan, SoTien, HinhThuc, SoChungTu, GhiChu, MaNV) VALUES
    ('TT001', 'HDON001', '2026-10-15', 139336857, N'Chuyển khoản', N'UNC-20261015-001', N'Thanh toán đợt 1.', 'NV019'),
    ('TT002', 'HDON001', '2026-10-28', 340658343, N'Chuyển khoản', N'UNC-20261028-001', N'Thanh toán đủ hóa đơn.', 'NV019'),
    ('TT003', 'HDON002', '2026-10-20', 844253021, N'Chuyển khoản', N'UNC-20261020-002', N'Thanh toán đủ hóa đơn.', 'NV020'),
    ('TT004', 'HDON003', '2026-10-25', 191917352, N'Chuyển khoản', N'UNC-20261025-003', N'Thanh toán một phần.', 'NV021'),
    ('TT005', 'HDON004', '2026-10-25', 181569519, N'Chuyển khoản', N'UNC-20261025-004', N'Thanh toán đủ hóa đơn.', 'NV022'),
    ('TT006', 'HDON005', '2026-11-05', 1049388423, N'Chuyển khoản', N'UNC-20261105-005', N'Thanh toán đợt 1.', 'NV019'),
    ('TT007', 'HDON006', '2026-11-10', 855569520, N'Chuyển khoản', N'UNC-20261110-006', N'Thanh toán đủ hóa đơn.', 'NV020'),
    ('TT008', 'HDON007', '2026-11-15', 968328524, N'Chuyển khoản', N'UNC-20261115-007', N'Thanh toán một phần.', 'NV021'),
    ('TT009', 'HDON008', '2026-11-18', 526223855, N'Chuyển khoản', N'UNC-20261118-008', N'Thanh toán đủ hóa đơn.', 'NV022');

-- VAI TRÒ
INSERT INTO dbo.VAITRO (MaVaiTro, TenVaiTro, MoTa) VALUES
    ('VT001', N'Nhân viên thu mua', N'Lập nhu cầu, yêu cầu mẫu, đơn đặt mua, theo dõi giao hàng và công nợ.'),
    ('VT002', N'Trưởng phòng thu mua', N'Phê duyệt cấp 1 và giám sát hoạt động thu mua.'),
    ('VT003', N'Giám đốc', N'Phê duyệt cấp 2 đối với đơn đặt mua hàng.'),
    ('VT004', N'Nhân viên kiểm soát chất lượng', N'Xác nhận mẫu và kiểm tra chất lượng hàng giao.'),
    ('VT005', N'Nhân viên kho', N'Lập phiếu nhập kho và phối hợp xử lý hàng trả.'),
    ('VT006', N'Kế toán công nợ', N'Rà soát hồ sơ đối chiếu, theo dõi hóa đơn và hạn thanh toán.'),
    ('VT007', N'Nhân viên kế hoạch', N'Quản lý sản phẩm và biểu chi tiết nguyên vật liệu.'),
    ('VT008', N'Quản trị hệ thống', N'Quản lý tài khoản, vai trò và quyền sử dụng hệ thống.');


-- TÀI KHOẢN DEMO
-- Tạo ở script riêng 02_CreateDemoAccounts.sql để không lưu mật khẩu khởi tạo trong mã nguồn.

-- Ba view chỉ phục vụ truy vấn, không lưu trữ thêm dữ liệu.
EXEC(N'CREATE VIEW dbo.VW_NHUCAUDATMUA AS
 SELECT MaDonDatMua,MaNhuCau,MaNVL,SoLuongDatMua AS SoLuongPhanBo FROM dbo.CHITIETDONDATMUA');
EXEC(N'CREATE VIEW dbo.VW_GIAOBUTHEOPHIEUTRA AS
 SELECT MaDotGiao,MaNVL,MaPhieuTra,MaKiemTra,SoLuongBu FROM dbo.CHITIETGIAOHANG WHERE MaPhieuTra IS NOT NULL');
EXEC(N'CREATE VIEW dbo.VW_PHIEUNHAPDOICHIEU AS
 SELECT MaDongDoiChieu,MaPhieuNhap,MaKiemTra,MaNVL,SoLuongNhap AS SoLuongDoiChieu FROM dbo.CHITIETPHIEUNHAPKHO WHERE MaDongDoiChieu IS NOT NULL');
CREATE INDEX IX_CTDONDATMUA_NhuCau ON dbo.CHITIETDONDATMUA(MaNhuCau,MaNVL);
CREATE INDEX IX_CTGIAOHANG_PhieuTra ON dbo.CHITIETGIAOHANG(MaPhieuTra,MaKiemTra,MaNVL) WHERE MaPhieuTra IS NOT NULL;
CREATE INDEX IX_CTPHIEUNHAP_DoiChieu ON dbo.CHITIETPHIEUNHAPKHO(MaDongDoiChieu) WHERE MaDongDoiChieu IS NOT NULL;

-- NHATKYHETHONG: để trống, chương trình ghi nhật ký khi người dùng thao tác.

-- ============================================================
-- V. CHỈ MỤC VÀ TRIGGER KIỂM SOÁT NGHIỆP VỤ
-- ============================================================

CREATE UNIQUE INDEX UX_HOADONNHACUNGCAP_DoiChieu ON HOADONNHACUNGCAP(MaDoiChieu);
CREATE UNIQUE INDEX UX_DINHMUCNGUYENVATLIEU_DangApDung ON DINHMUCNGUYENVATLIEU(MaSP) WHERE TrangThai = N'Đang áp dụng';
CREATE INDEX IX_DONHANGKHACH_MaKH ON DONHANGKHACH(MaKH, NgayTiepNhan);
CREATE INDEX IX_THANHTOANHOADON_MaHoaDon ON THANHTOANHOADON(MaHoaDon, NgayThanhToan);
CREATE INDEX IX_NHATKYHETHONG_ThoiGian ON NHATKYHETHONG(ThoiGian DESC);

END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO
IF XACT_STATE() <> 1 OR (SELECT COUNT(*) FROM sys.indexes WHERE name IN ('UX_HOADONNHACUNGCAP_DoiChieu','UX_DINHMUCNGUYENVATLIEU_DangApDung','IX_DONHANGKHACH_MaKH','IX_THANHTOANHOADON_MaHoaDon','IX_NHATKYHETHONG_ThoiGian')) <> 5
BEGIN
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    RAISERROR(N'Dữ liệu hoặc chỉ mục chưa hoàn tất. Đã dừng cài đặt.', 16, 1);
    SET NOEXEC ON;
END;
GO

-- Mỗi trigger nằm trong một batch riêng, theo cú pháp SQL Server.

-- TR_NHUCAUDINHMUC_KiemTra
-- CÀI ĐẶT CÁC RÀNG BUỘC NGHIỆP VỤ LIÊN QUAN HỆ
-- ============================================================

-- RBTV 4: Biểu dùng để lập nhu cầu phải thuộc sản phẩm có trong đơn hàng khách;
-- trong một nhu cầu, mỗi sản phẩm chỉ sử dụng một phiên bản biểu.
CREATE TRIGGER dbo.TR_NHUCAUDINHMUC_KiemTra
ON dbo.NHUCAUDINHMUC
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1
        FROM inserted i
        JOIN NHUCAUMUA n ON n.MaNhuCau = i.MaNhuCau
        JOIN DINHMUCNGUYENVATLIEU b ON b.MaDinhMuc = i.MaDinhMuc
        LEFT JOIN CHITIETDONHANGKHACH c
            ON c.MaDHK = n.MaDHK AND c.MaSP = b.MaSP
        WHERE c.MaDHK IS NULL
    )
        BEGIN
            THROW 50001, N'Biểu chi tiết không thuộc sản phẩm có trong đơn hàng khách của nhu cầu.', 1;
        END;

    IF EXISTS (
        SELECT l.MaNhuCau, b.MaSP
        FROM NHUCAUDINHMUC l
        JOIN DINHMUCNGUYENVATLIEU b ON b.MaDinhMuc = l.MaDinhMuc
        GROUP BY l.MaNhuCau, b.MaSP
        HAVING COUNT(*) > 1
    )
        BEGIN
            THROW 50002, N'Mỗi sản phẩm trong một nhu cầu chỉ được sử dụng một phiên bản biểu chi tiết.', 1;
        END;
END;
GO

IF XACT_STATE() <> 1 OR OBJECT_ID(N'dbo.TR_NHUCAUDINHMUC_KiemTra', N'TR') IS NULL
BEGIN
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    RAISERROR(N'Không tạo được trigger TR_NHUCAUDINHMUC_KiemTra. Đã dừng cài đặt.', 16, 1);
    SET NOEXEC ON;
END;
GO


-- TR_CHITIETDONDATMUA_PhanBo
CREATE TRIGGER dbo.TR_CHITIETDONDATMUA_PhanBo
ON dbo.CHITIETDONDATMUA
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT p.MaNhuCau, p.MaNVL
        FROM VW_NHUCAUDATMUA p
        JOIN CHITIETNHUCAUMUA n
            ON n.MaNhuCau = p.MaNhuCau AND n.MaNVL = p.MaNVL
        GROUP BY p.MaNhuCau, p.MaNVL, n.SoLuongCanMua
        HAVING SUM(p.SoLuongPhanBo) > n.SoLuongCanMua
    )
        BEGIN
            THROW 50003, N'Tổng số lượng phân bổ vượt số lượng cần mua của nhu cầu.', 1;
        END;

    IF EXISTS (
        SELECT p.MaDonDatMua, p.MaNVL
        FROM VW_NHUCAUDATMUA p
        JOIN CHITIETDONDATMUA d
            ON d.MaDonDatMua = p.MaDonDatMua AND d.MaNVL = p.MaNVL
        GROUP BY p.MaDonDatMua, p.MaNVL, d.SoLuongDatMua
        HAVING SUM(p.SoLuongPhanBo) > d.SoLuongDatMua
    )
        BEGIN
            THROW 50004, N'Tổng số lượng phân bổ vượt số lượng đặt mua trên đơn.', 1;
        END;
END;
GO

IF XACT_STATE() <> 1 OR OBJECT_ID(N'dbo.TR_CHITIETDONDATMUA_PhanBo', N'TR') IS NULL
BEGIN
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    RAISERROR(N'Không tạo được trigger TR_CHITIETDONDATMUA_PhanBo. Đã dừng cài đặt.', 16, 1);
    SET NOEXEC ON;
END;
GO


-- TR_DONDATMUA_KiemTraTrinh
-- giá mua đúng nhà cung cấp, mẫu đạt nếu là mặt hàng mua lần đầu và phân bổ đủ.
CREATE TRIGGER dbo.TR_DONDATMUA_KiemTraTrinh
ON dbo.DONDATMUA
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1
        FROM inserted i
        WHERE i.LanTrinh > 0
          AND NOT EXISTS (
              SELECT 1
              FROM CHITIETDONDATMUA d
              WHERE d.MaDonDatMua = i.MaDonDatMua
          )
    )
        BEGIN
            THROW 50005, N'Đơn đặt mua phải có ít nhất một dòng nguyên vật liệu trước khi trình duyệt.', 1;
        END;

    IF EXISTS (
        SELECT 1
        FROM inserted i
        JOIN HOPDONGMUA h ON h.MaHopDong = i.MaHopDong
        WHERE i.LanTrinh > 0
          AND (
              h.NgayKy > i.NgayLap
              OR h.NgayHieuLuc > i.NgayLap
              OR (h.NgayHetHan IS NOT NULL AND h.NgayHetHan < i.NgayLap)
          )
    )
        BEGIN
            THROW 50006, N'Hợp đồng mua hàng chưa có hiệu lực hoặc đã hết hiệu lực tại ngày lập đơn.', 1;
        END;

    IF EXISTS (
        SELECT 1
        FROM inserted i
        JOIN HOPDONGMUA h ON h.MaHopDong = i.MaHopDong
        JOIN CHITIETDONDATMUA d ON d.MaDonDatMua = i.MaDonDatMua
        WHERE i.LanTrinh > 0
          AND NOT EXISTS (
              SELECT 1
              FROM BAOGIANHACUNGCAP g
              WHERE g.MaNCC = h.MaNCC
                AND g.MaNVL = d.MaNVL
                AND g.NgayApDung <= i.NgayLap
                AND (g.NgayKetThuc IS NULL OR g.NgayKetThuc >= i.NgayLap)
                AND g.DonGia = d.DonGiaDatMua
          )
    )
        BEGIN
            THROW 50007, N'Đơn giá đặt mua chưa khớp với giá đã thống nhất với đúng nhà cung cấp.', 1;
        END;

    IF EXISTS (
        SELECT 1
        FROM inserted i
        JOIN HOPDONGMUA h ON h.MaHopDong = i.MaHopDong
        JOIN CHITIETDONDATMUA d ON d.MaDonDatMua = i.MaDonDatMua
        JOIN NGUYENVATLIEU v ON v.MaNVL = d.MaNVL
        WHERE i.LanTrinh > 0
          AND v.YeuCauXacNhanMau = 1
          AND NOT EXISTS (
              SELECT 1
              FROM DONDATMUA d0
              JOIN HOPDONGMUA h0 ON h0.MaHopDong = d0.MaHopDong
              JOIN CHITIETDONDATMUA c0 ON c0.MaDonDatMua = d0.MaDonDatMua
              WHERE h0.MaNCC = h.MaNCC
                AND c0.MaNVL = d.MaNVL
                AND d0.NgayLap < i.NgayLap
                AND d0.NgayGuiNCC IS NOT NULL
          )
          AND NOT EXISTS (
              SELECT 1
              FROM YEUCAUMAU y
              JOIN MAUNGUYENVATLIEU m ON m.MaYeuCauMau = y.MaYeuCauMau
              WHERE y.MaNCC = h.MaNCC
                AND y.MaNVL = d.MaNVL
                AND m.KetQuaXacNhan = N'Đạt'
                AND m.NgayXacNhan <= i.NgayLap
          )
    )
        BEGIN
            THROW 50008, N'Mặt hàng mua lần đầu phải có mẫu được QC xác nhận đạt trước khi trình duyệt.', 1;
        END;

    IF EXISTS (
        SELECT 1
        FROM inserted i
        JOIN CHITIETDONDATMUA d ON d.MaDonDatMua = i.MaDonDatMua
        OUTER APPLY (
            SELECT SUM(p.SoLuongPhanBo) AS TongPhanBo
            FROM VW_NHUCAUDATMUA p
            WHERE p.MaDonDatMua = d.MaDonDatMua
              AND p.MaNVL = d.MaNVL
        ) x
        WHERE i.LanTrinh > 0
          AND ISNULL(x.TongPhanBo, 0) <> d.SoLuongDatMua
    )
        BEGIN
            THROW 50009, N'Khi trình đơn, tổng số lượng phân bổ phải bằng số lượng đặt mua của từng dòng.', 1;
        END;
END;
GO

IF XACT_STATE() <> 1 OR OBJECT_ID(N'dbo.TR_DONDATMUA_KiemTraTrinh', N'TR') IS NULL
BEGIN
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    RAISERROR(N'Không tạo được trigger TR_DONDATMUA_KiemTraTrinh. Đã dừng cài đặt.', 16, 1);
    SET NOEXEC ON;
END;
GO


-- TR_LICHSUPHEDUYETDONMUA_KiemTra
CREATE TRIGGER dbo.TR_LICHSUPHEDUYETDONMUA_KiemTra
ON dbo.LICHSUPHEDUYETDONMUA
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1
        FROM inserted i
        JOIN NHANVIEN n ON n.MaNV = i.MaNV
        WHERE (i.CapDuyet = 1 AND n.ChucVu <> N'Trưởng phòng thu mua')
           OR (i.CapDuyet = 2 AND n.ChucVu <> N'Giám đốc')
    )
        BEGIN
            THROW 50010, N'Người phê duyệt không đúng thẩm quyền của cấp duyệt.', 1;
        END;

    IF EXISTS (
        SELECT 1
        FROM inserted i
        WHERE i.CapDuyet = 2
          AND NOT EXISTS (
              SELECT 1
              FROM LICHSUPHEDUYETDONMUA p
              WHERE p.MaDonDatMua = i.MaDonDatMua
                AND p.LanTrinh = i.LanTrinh
                AND p.CapDuyet = 1
                AND p.KetQua = N'Phê duyệt'
                AND p.ThoiDiemXuLy <= i.ThoiDiemXuLy
          )
    )
        BEGIN
            THROW 50011, N'Chỉ được phê duyệt cấp 2 sau khi cấp 1 đã chấp thuận trong cùng lần trình.', 1;
        END;
END;
GO

IF XACT_STATE() <> 1 OR OBJECT_ID(N'dbo.TR_LICHSUPHEDUYETDONMUA_KiemTra', N'TR') IS NULL
BEGIN
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    RAISERROR(N'Không tạo được trigger TR_LICHSUPHEDUYETDONMUA_KiemTra. Đã dừng cài đặt.', 16, 1);
    SET NOEXEC ON;
END;
GO


-- TR_DONDATMUA_KiemTraGuiNCC
-- trong lần trình hiện tại.
CREATE TRIGGER dbo.TR_DONDATMUA_KiemTraGuiNCC
ON dbo.DONDATMUA
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1
        FROM inserted i
        WHERE i.NgayGuiNCC IS NOT NULL
          AND (
              NOT EXISTS (
                  SELECT 1
                  FROM LICHSUPHEDUYETDONMUA p
                  WHERE p.MaDonDatMua = i.MaDonDatMua
                    AND p.LanTrinh = i.LanTrinh
                    AND p.CapDuyet = 1
                    AND p.KetQua = N'Phê duyệt'
              )
              OR NOT EXISTS (
                  SELECT 1
                  FROM LICHSUPHEDUYETDONMUA p
                  WHERE p.MaDonDatMua = i.MaDonDatMua
                    AND p.LanTrinh = i.LanTrinh
                    AND p.CapDuyet = 2
                    AND p.KetQua = N'Phê duyệt'
                    AND CAST(p.ThoiDiemXuLy AS DATE) <= i.NgayGuiNCC
              )
          )
    )
    BEGIN
        THROW 50027, N'Chỉ được gửi đơn cho nhà cung cấp sau khi hai cấp đã phê duyệt lần trình hiện tại.', 1;
    END;
END;
GO

IF XACT_STATE() <> 1 OR OBJECT_ID(N'dbo.TR_DONDATMUA_KiemTraGuiNCC', N'TR') IS NULL
BEGIN
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    RAISERROR(N'Không tạo được trigger TR_DONDATMUA_KiemTraGuiNCC. Đã dừng cài đặt.', 16, 1);
    SET NOEXEC ON;
END;
GO


-- TR_DOTGIAOHANG_KiemTra
CREATE TRIGGER dbo.TR_DOTGIAOHANG_KiemTra
ON dbo.DOTGIAOHANG
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1
        FROM inserted i
        JOIN DONDATMUA d ON d.MaDonDatMua = i.MaDonDatMua
        WHERE d.NgayGuiNCC IS NULL OR i.NgayGiao < d.NgayGuiNCC
    )
        BEGIN
            THROW 50012, N'Đợt giao chỉ được ghi nhận sau khi đơn đặt mua đã được gửi cho nhà cung cấp.', 1;
        END;
END;
GO

IF XACT_STATE() <> 1 OR OBJECT_ID(N'dbo.TR_DOTGIAOHANG_KiemTra', N'TR') IS NULL
BEGIN
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    RAISERROR(N'Không tạo được trigger TR_DOTGIAOHANG_KiemTra. Đã dừng cài đặt.', 16, 1);
    SET NOEXEC ON;
END;
GO


-- TR_CHITIETGIAOHANG_KiemTra
CREATE TRIGGER dbo.TR_CHITIETGIAOHANG_KiemTra
ON dbo.CHITIETGIAOHANG
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1
        FROM inserted i
        JOIN DOTGIAOHANG g ON g.MaDotGiao = i.MaDotGiao
        WHERE NOT EXISTS (
            SELECT 1
            FROM CHITIETDONDATMUA d
            WHERE d.MaDonDatMua = g.MaDonDatMua
              AND d.MaNVL = i.MaNVL
        )
    )
        BEGIN
            THROW 50013, N'Nguyên vật liệu giao không có trong đơn đặt mua tương ứng.', 1;
        END;
END;
GO

IF XACT_STATE() <> 1 OR OBJECT_ID(N'dbo.TR_CHITIETGIAOHANG_KiemTra', N'TR') IS NULL
BEGIN
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    RAISERROR(N'Không tạo được trigger TR_CHITIETGIAOHANG_KiemTra. Đã dừng cài đặt.', 16, 1);
    SET NOEXEC ON;
END;
GO


-- TR_CHITIETKIEMTRACHATLUONG_KiemTra
CREATE TRIGGER dbo.TR_CHITIETKIEMTRACHATLUONG_KiemTra
ON dbo.CHITIETKIEMTRACHATLUONG
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1
        FROM inserted i
        JOIN KIEMTRACHATLUONG k ON k.MaKiemTra = i.MaKiemTra
        WHERE NOT EXISTS (
            SELECT 1
            FROM CHITIETGIAOHANG g
            WHERE g.MaDotGiao = k.MaDotGiao
              AND g.MaNVL = i.MaNVL
        )
    )
        BEGIN
            THROW 50014, N'QC chỉ được ghi kết quả cho nguyên vật liệu thuộc đợt giao đang kiểm tra.', 1;
        END;

    IF EXISTS (
        SELECT k.MaDotGiao, c.MaNVL
        FROM CHITIETKIEMTRACHATLUONG c
        JOIN KIEMTRACHATLUONG k ON k.MaKiemTra = c.MaKiemTra
        JOIN CHITIETGIAOHANG g ON g.MaDotGiao = k.MaDotGiao AND g.MaNVL = c.MaNVL
        GROUP BY k.MaDotGiao, c.MaNVL, g.SoLuongGiao
        HAVING SUM(c.SoLuongDat + c.SoLuongKhongDat) > g.SoLuongGiao
    )
        BEGIN
            THROW 50015, N'Tổng số lượng QC vượt số lượng nguyên vật liệu đã giao.', 1;
        END;
END;
GO

IF XACT_STATE() <> 1 OR OBJECT_ID(N'dbo.TR_CHITIETKIEMTRACHATLUONG_KiemTra', N'TR') IS NULL
BEGIN
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    RAISERROR(N'Không tạo được trigger TR_CHITIETKIEMTRACHATLUONG_KiemTra. Đã dừng cài đặt.', 16, 1);
    SET NOEXEC ON;
END;
GO


-- TR_CHITIETPHIEUNHAPKHO_KiemTra
CREATE TRIGGER dbo.TR_CHITIETPHIEUNHAPKHO_KiemTra
ON dbo.CHITIETPHIEUNHAPKHO
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT c.MaKiemTra, c.MaNVL
        FROM CHITIETPHIEUNHAPKHO c
        JOIN CHITIETKIEMTRACHATLUONG k ON k.MaKiemTra = c.MaKiemTra AND k.MaNVL = c.MaNVL
        GROUP BY c.MaKiemTra, c.MaNVL, k.SoLuongDat
        HAVING SUM(c.SoLuongNhap) > k.SoLuongDat
    )
        BEGIN
            THROW 50016, N'Tổng số lượng nhập kho vượt số lượng QC xác nhận đạt.', 1;
        END;

    IF EXISTS (
        SELECT 1
        FROM inserted i
        JOIN PHIEUNHAPKHO p ON p.MaPhieuNhap = i.MaPhieuNhap
        JOIN KIEMTRACHATLUONG k ON k.MaKiemTra = i.MaKiemTra
        WHERE p.NgayNhap < k.NgayKiemTra
    )
        BEGIN
            THROW 50017, N'Ngày nhập kho không được trước ngày kiểm tra chất lượng.', 1;
        END;
END;
GO

IF XACT_STATE() <> 1 OR OBJECT_ID(N'dbo.TR_CHITIETPHIEUNHAPKHO_KiemTra', N'TR') IS NULL
BEGIN
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    RAISERROR(N'Không tạo được trigger TR_CHITIETPHIEUNHAPKHO_KiemTra. Đã dừng cài đặt.', 16, 1);
    SET NOEXEC ON;
END;
GO


-- TR_CHITIETPHIEUTRAHANG_KiemTra
CREATE TRIGGER dbo.TR_CHITIETPHIEUTRAHANG_KiemTra
ON dbo.CHITIETPHIEUTRAHANG
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT c.MaKiemTra, c.MaNVL
        FROM CHITIETPHIEUTRAHANG c
        JOIN CHITIETKIEMTRACHATLUONG k ON k.MaKiemTra = c.MaKiemTra AND k.MaNVL = c.MaNVL
        GROUP BY c.MaKiemTra, c.MaNVL, k.SoLuongKhongDat
        HAVING SUM(c.SoLuongTra) > k.SoLuongKhongDat
    )
        BEGIN
            THROW 50018, N'Tổng số lượng trả vượt số lượng QC xác nhận không đạt.', 1;
        END;

    IF EXISTS (
        SELECT 1
        FROM inserted i
        JOIN PHIEUTRAHANG p ON p.MaPhieuTra = i.MaPhieuTra
        JOIN KIEMTRACHATLUONG k ON k.MaKiemTra = i.MaKiemTra
        WHERE p.NgayTra < k.NgayKiemTra
    )
        BEGIN
            THROW 50019, N'Ngày trả hàng không được trước ngày kiểm tra chất lượng.', 1;
        END;
END;
GO

IF XACT_STATE() <> 1 OR OBJECT_ID(N'dbo.TR_CHITIETPHIEUTRAHANG_KiemTra', N'TR') IS NULL
BEGIN
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    RAISERROR(N'Không tạo được trigger TR_CHITIETPHIEUTRAHANG_KiemTra. Đã dừng cài đặt.', 16, 1);
    SET NOEXEC ON;
END;
GO


-- TR_CHITIETGIAOHANG_GiaoBu
CREATE TRIGGER dbo.TR_CHITIETGIAOHANG_GiaoBu
ON dbo.CHITIETGIAOHANG
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT g.MaPhieuTra, g.MaKiemTra, g.MaNVL
        FROM VW_GIAOBUTHEOPHIEUTRA g
        JOIN CHITIETPHIEUTRAHANG t
            ON t.MaPhieuTra = g.MaPhieuTra AND t.MaKiemTra = g.MaKiemTra AND t.MaNVL = g.MaNVL
        GROUP BY g.MaPhieuTra, g.MaKiemTra, g.MaNVL, t.SoLuongTra
        HAVING SUM(g.SoLuongBu) > t.SoLuongTra
    )
        BEGIN
            THROW 50020, N'Tổng số lượng giao bù vượt số lượng đã trả nhà cung cấp.', 1;
        END;

    IF EXISTS (
        SELECT g.MaDotGiao, g.MaNVL
        FROM VW_GIAOBUTHEOPHIEUTRA g
        JOIN CHITIETGIAOHANG c ON c.MaDotGiao = g.MaDotGiao AND c.MaNVL = g.MaNVL
        GROUP BY g.MaDotGiao, g.MaNVL, c.SoLuongGiao
        HAVING SUM(g.SoLuongBu) > c.SoLuongGiao
    )
        BEGIN
            THROW 50021, N'Số lượng phân bổ giao bù vượt số lượng của dòng giao hàng.', 1;
        END;

    IF EXISTS (
        SELECT 1
        FROM inserted i
        JOIN DOTGIAOHANG dgBu ON dgBu.MaDotGiao = i.MaDotGiao
        JOIN PHIEUTRAHANG pt ON pt.MaPhieuTra = i.MaPhieuTra
        JOIN KIEMTRACHATLUONG ktGoc ON ktGoc.MaKiemTra = i.MaKiemTra
        JOIN DOTGIAOHANG dgGoc ON dgGoc.MaDotGiao = ktGoc.MaDotGiao
        WHERE dgBu.MaDonDatMua <> dgGoc.MaDonDatMua
           OR dgBu.NgayGiao < pt.NgayTra
    )
        BEGIN
            THROW 50022, N'Hàng giao bù phải thuộc cùng đơn đặt mua và được giao sau ngày trả hàng.', 1;
        END;
END;
GO

IF XACT_STATE() <> 1 OR OBJECT_ID(N'dbo.TR_CHITIETGIAOHANG_GiaoBu', N'TR') IS NULL
BEGIN
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    RAISERROR(N'Không tạo được trigger TR_CHITIETGIAOHANG_GiaoBu. Đã dừng cài đặt.', 16, 1);
    SET NOEXEC ON;
END;
GO


-- TR_DOICHIEUCONGNO_KiemTraKy
CREATE TRIGGER dbo.TR_DOICHIEUCONGNO_KiemTraKy
ON dbo.DOICHIEUCONGNO
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1
        FROM inserted i
        JOIN DOICHIEUCONGNO d
          ON d.MaNCC = i.MaNCC
         AND d.MaDoiChieu <> i.MaDoiChieu
         AND d.TrangThai <> N'Hủy'
         AND i.TrangThai <> N'Hủy'
         AND i.TuNgay <= d.DenNgay
         AND i.DenNgay >= d.TuNgay
    )
        BEGIN
            THROW 50023, N'Kỳ đối chiếu công nợ của cùng nhà cung cấp không được chồng lấn.', 1;
        END;
END;
GO

IF XACT_STATE() <> 1 OR OBJECT_ID(N'dbo.TR_DOICHIEUCONGNO_KiemTraKy', N'TR') IS NULL
BEGIN
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    RAISERROR(N'Không tạo được trigger TR_DOICHIEUCONGNO_KiemTraKy. Đã dừng cài đặt.', 16, 1);
    SET NOEXEC ON;
END;
GO


-- TR_CHITIETPHIEUNHAPKHO_DoiChieu
CREATE TRIGGER dbo.TR_CHITIETPHIEUNHAPKHO_DoiChieu
ON dbo.CHITIETPHIEUNHAPKHO
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT d.MaPhieuNhap, d.MaKiemTra, d.MaNVL
        FROM VW_PHIEUNHAPDOICHIEU d
        JOIN CHITIETPHIEUNHAPKHO p
          ON p.MaPhieuNhap = d.MaPhieuNhap
         AND p.MaKiemTra = d.MaKiemTra
         AND p.MaNVL = d.MaNVL
        GROUP BY d.MaPhieuNhap, d.MaKiemTra, d.MaNVL, p.SoLuongNhap
        HAVING SUM(d.SoLuongDoiChieu) > p.SoLuongNhap
    )
        BEGIN
            THROW 50024, N'Tổng số lượng phân bổ đối chiếu vượt số lượng thực nhập.', 1;
        END;

    IF EXISTS (
        SELECT 1
        FROM inserted i
        JOIN CHITIETDOICHIEUCONGNO ct ON ct.MaDongDoiChieu = i.MaDongDoiChieu
        JOIN DOICHIEUCONGNO dc ON dc.MaDoiChieu = ct.MaDoiChieu
        JOIN PHIEUNHAPKHO pn ON pn.MaPhieuNhap = i.MaPhieuNhap
        JOIN KIEMTRACHATLUONG kt ON kt.MaKiemTra = i.MaKiemTra
        JOIN DOTGIAOHANG dg ON dg.MaDotGiao = kt.MaDotGiao
        JOIN DONDATMUA dd ON dd.MaDonDatMua = dg.MaDonDatMua
        JOIN HOPDONGMUA hd ON hd.MaHopDong = dd.MaHopDong
        WHERE hd.MaNCC <> dc.MaNCC
           OR pn.NgayNhap < dc.TuNgay
           OR pn.NgayNhap > dc.DenNgay
    )
        BEGIN
            THROW 50025, N'Dòng nhập đối chiếu không đúng nhà cung cấp hoặc không thuộc kỳ đối chiếu.', 1;
        END;
END;
GO

IF XACT_STATE() <> 1 OR OBJECT_ID(N'dbo.TR_CHITIETPHIEUNHAPKHO_DoiChieu', N'TR') IS NULL
BEGIN
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    RAISERROR(N'Không tạo được trigger TR_CHITIETPHIEUNHAPKHO_DoiChieu. Đã dừng cài đặt.', 16, 1);
    SET NOEXEC ON;
END;
GO


-- TR_DOICHIEUCONGNO_KiemTraChot
-- hồ sơ có chi tiết và chênh lệch đã được xử lý.
CREATE TRIGGER dbo.TR_DOICHIEUCONGNO_KiemTraChot
ON dbo.DOICHIEUCONGNO
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1
        FROM inserted i
        WHERE i.NgayHoanTatChot IS NOT NULL
          AND (
              i.NgayThuMuaXacNhan IS NULL
              OR i.MaNVRaSoat IS NULL
              OR NOT EXISTS (
                  SELECT 1
                  FROM CHITIETDOICHIEUCONGNO c
                  WHERE c.MaDoiChieu = i.MaDoiChieu
              )
              OR EXISTS (
                  SELECT 1
                  FROM CHITIETDOICHIEUCONGNO c
                  WHERE c.MaDoiChieu = i.MaDoiChieu
                    AND c.KetQuaDoiChieu <> N'Khớp'
                    AND (c.NoiDungXuLy IS NULL OR LTRIM(RTRIM(c.NoiDungXuLy)) = N'')
              )
          )
    )
        BEGIN
            THROW 50026, N'Chưa đủ điều kiện hoàn tất chốt công nợ.', 1;
        END;
END;
GO

IF XACT_STATE() <> 1 OR OBJECT_ID(N'dbo.TR_DOICHIEUCONGNO_KiemTraChot', N'TR') IS NULL
BEGIN
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    RAISERROR(N'Không tạo được trigger TR_DOICHIEUCONGNO_KiemTraChot. Đã dừng cài đặt.', 16, 1);
    SET NOEXEC ON;
END;
GO


-- TR_HOADONNHACUNGCAP_KiemTraNghiepVu
CREATE TRIGGER dbo.TR_HOADONNHACUNGCAP_KiemTraNghiepVu
ON dbo.HOADONNHACUNGCAP
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM inserted i WHERE CAST(i.NgayHoaDon AS date) > CAST(GETDATE() AS date))
        THROW 50105, N'Ngày hóa đơn không được lớn hơn ngày hiện tại.', 1;

    IF EXISTS (
        SELECT 1 FROM inserted i
        JOIN DOICHIEUCONGNO d ON d.MaDoiChieu=i.MaDoiChieu
        WHERE d.NgayHoanTatChot IS NULL OR d.TrangThai NOT IN (N'Đã chốt',N'Đã hoàn tất chốt') OR i.NgayHoaDon < d.NgayHoanTatChot
    ) THROW 50100, N'Chỉ được ghi nhận hóa đơn sau ngày kỳ đối chiếu công nợ đã hoàn tất chốt.', 1;

    IF EXISTS (
        SELECT 1 FROM inserted i
        OUTER APPLY (SELECT SUM(ISNULL(c.ThanhTienNCC,0)) TongDoiChieu FROM CHITIETDOICHIEUCONGNO c WHERE c.MaDoiChieu=i.MaDoiChieu) x
        WHERE ABS(i.TienTruocThue-ISNULL(x.TongDoiChieu,0)) > 1
    ) THROW 50103, N'Tiền trước thuế của hóa đơn phải khớp tổng giá trị nhà cung cấp đã chốt trong kỳ đối chiếu.', 1;

    IF EXISTS (
        SELECT 1 FROM inserted i JOIN DOICHIEUCONGNO d ON d.MaDoiChieu=i.MaDoiChieu
        WHERE i.SoNgayThanhToan IS NOT NULL AND i.HanThanhToan IS NOT NULL
          AND i.HanThanhToan<>DATEADD(day,i.SoNgayThanhToan,ISNULL(d.NgayHoanTatChot,i.NgayHoaDon))
    ) THROW 50104, N'Hạn thanh toán phải đúng theo điều khoản đã chụp tại thời điểm ghi nhận hóa đơn.', 1;
END;
GO

IF XACT_STATE() <> 1 OR OBJECT_ID(N'dbo.TR_HOADONNHACUNGCAP_KiemTraNghiepVu', N'TR') IS NULL
BEGIN
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    RAISERROR(N'Không tạo được trigger TR_HOADONNHACUNGCAP_KiemTraNghiepVu. Đã dừng cài đặt.', 16, 1);
    SET NOEXEC ON;
END;
GO


-- TR_THANHTOANHOADON_KiemTra
CREATE TRIGGER dbo.TR_THANHTOANHOADON_KiemTra
ON dbo.THANHTOANHOADON
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM inserted i WHERE CAST(i.NgayThanhToan AS date) > CAST(GETDATE() AS date))
        THROW 50106, N'Ngày thanh toán không được lớn hơn ngày hiện tại.', 1;


    IF EXISTS (
        SELECT 1
        FROM inserted i
        JOIN HOADONNHACUNGCAP h ON h.MaHoaDon=i.MaHoaDon
        WHERE i.NgayThanhToan < h.NgayHoaDon
    )
        THROW 50101, N'Ngày thanh toán không được trước ngày hóa đơn.', 1;

    IF EXISTS (
        SELECT 1
        FROM HOADONNHACUNGCAP h
        JOIN (SELECT MaHoaDon, SUM(SoTien) TongDaTra FROM THANHTOANHOADON GROUP BY MaHoaDon) t ON t.MaHoaDon=h.MaHoaDon
        WHERE t.TongDaTra > h.TongThanhToan
    )
        THROW 50102, N'Tổng số tiền thanh toán không được vượt quá giá trị hóa đơn.', 1;
END;
GO

IF XACT_STATE() <> 1 OR OBJECT_ID(N'dbo.TR_THANHTOANHOADON_KiemTra', N'TR') IS NULL
BEGIN
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    RAISERROR(N'Không tạo được trigger TR_THANHTOANHOADON_KiemTra. Đã dừng cài đặt.', 16, 1);
    SET NOEXEC ON;
END;
GO


-- TR_DINHMUCNGUYENVATLIEU_KiemTraTrangThai
CREATE TRIGGER dbo.TR_DINHMUCNGUYENVATLIEU_KiemTraTrangThai
ON dbo.DINHMUCNGUYENVATLIEU
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (
        SELECT MaSP
        FROM DINHMUCNGUYENVATLIEU
        WHERE TrangThai=N'Đang áp dụng'
        GROUP BY MaSP
        HAVING COUNT(*) > 1
    )
        THROW 50103, N'Mỗi sản phẩm chỉ được có một phiên bản BOM đang áp dụng.', 1;
END;
GO

IF XACT_STATE() <> 1 OR OBJECT_ID(N'dbo.TR_DINHMUCNGUYENVATLIEU_KiemTraTrangThai', N'TR') IS NULL
BEGIN
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    RAISERROR(N'Không tạo được trigger TR_DINHMUCNGUYENVATLIEU_KiemTraTrangThai. Đã dừng cài đặt.', 16, 1);
    SET NOEXEC ON;
END;
GO


-- TR_CHITIETDOICHIEUCONGNO_Khoa
CREATE TRIGGER dbo.TR_CHITIETDOICHIEUCONGNO_Khoa ON dbo.CHITIETDOICHIEUCONGNO AFTER INSERT, UPDATE, DELETE AS
BEGIN
 SET NOCOUNT ON;
 IF EXISTS(SELECT 1 FROM (SELECT MaDoiChieu FROM inserted UNION SELECT MaDoiChieu FROM deleted) x
 JOIN dbo.DOICHIEUCONGNO d ON d.MaDoiChieu=x.MaDoiChieu
 WHERE d.NgayThuMuaXacNhan IS NOT NULL OR d.NgayHoanTatChot IS NOT NULL)
 THROW 50110,N'Kỳ đã xác nhận/chốt; không được sửa dòng đối chiếu.',1;
END;
GO

IF XACT_STATE() <> 1 OR OBJECT_ID(N'dbo.TR_CHITIETDOICHIEUCONGNO_Khoa', N'TR') IS NULL
BEGIN
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    RAISERROR(N'Không tạo được trigger TR_CHITIETDOICHIEUCONGNO_Khoa. Đã dừng cài đặt.', 16, 1);
    SET NOEXEC ON;
END;
GO


-- TR_CHITIETPHIEUNHAPKHO_KhoaDoiChieu
CREATE TRIGGER dbo.TR_CHITIETPHIEUNHAPKHO_KhoaDoiChieu ON dbo.CHITIETPHIEUNHAPKHO AFTER INSERT, UPDATE, DELETE AS
BEGIN
 SET NOCOUNT ON;
 IF EXISTS(SELECT 1 FROM (SELECT MaDongDoiChieu FROM inserted UNION SELECT MaDongDoiChieu FROM deleted) x
 JOIN dbo.CHITIETDOICHIEUCONGNO c ON c.MaDongDoiChieu=x.MaDongDoiChieu JOIN dbo.DOICHIEUCONGNO d ON d.MaDoiChieu=c.MaDoiChieu
 WHERE d.NgayThuMuaXacNhan IS NOT NULL OR d.NgayHoanTatChot IS NOT NULL)
 THROW 50111,N'Kỳ đã xác nhận/chốt; không được sửa phân bổ phiếu nhập.',1;
END;
GO

IF XACT_STATE() <> 1 OR OBJECT_ID(N'dbo.TR_CHITIETPHIEUNHAPKHO_KhoaDoiChieu', N'TR') IS NULL
BEGIN
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    RAISERROR(N'Không tạo được trigger TR_CHITIETPHIEUNHAPKHO_KhoaDoiChieu. Đã dừng cài đặt.', 16, 1);
    SET NOEXEC ON;
END;
GO


-- TR_DOICHIEUCONGNO_Khoa
CREATE TRIGGER dbo.TR_DOICHIEUCONGNO_Khoa ON dbo.DOICHIEUCONGNO AFTER UPDATE, DELETE AS
BEGIN
 SET NOCOUNT ON;
 IF EXISTS(SELECT 1 FROM deleted WHERE NgayHoanTatChot IS NOT NULL)
 THROW 50112,N'Kỳ đã chốt; cần quy trình điều chỉnh riêng.',1;
 IF EXISTS(SELECT 1 FROM inserted i WHERE i.NgayThuMuaXacNhan IS NOT NULL AND (
 NOT EXISTS(SELECT 1 FROM dbo.CHITIETDOICHIEUCONGNO c WHERE c.MaDoiChieu=i.MaDoiChieu)
 OR EXISTS(SELECT 1 FROM dbo.CHITIETDOICHIEUCONGNO c WHERE c.MaDoiChieu=i.MaDoiChieu AND
 (c.KetQuaDoiChieu=N'Chờ đối chiếu' OR (c.KetQuaDoiChieu<>N'Khớp' AND NULLIF(LTRIM(RTRIM(c.NoiDungXuLy)),N'') IS NULL)))))
 THROW 50113,N'Cần kiểm tra từng dòng NCC và xử lý chênh lệch trước khi xác nhận.',1;
END;
GO

IF XACT_STATE() <> 1 OR OBJECT_ID(N'dbo.TR_DOICHIEUCONGNO_Khoa', N'TR') IS NULL
BEGIN
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    RAISERROR(N'Không tạo được trigger TR_DOICHIEUCONGNO_Khoa. Đã dừng cài đặt.', 16, 1);
    SET NOEXEC ON;
END;
GO


BEGIN TRY
-- FIX5: RÀNG BUỘC SỐ LƯỢNG THEO ĐƠN VỊ TÍNH
EXEC(N'CREATE TRIGGER dbo.TR_FIX5_Nguyen_CHITIETNHUCAUMUA
ON dbo.CHITIETNHUCAUMUA
AFTER INSERT, UPDATE AS
BEGIN
    SET NOCOUNT ON;
    -- Nhu cầu lý thuyết được phép có phần lẻ; cần mua luôn nguyên.
    IF EXISTS (SELECT 1 FROM inserted i
               WHERE i.SoLuongCanMua <> FLOOR(i.SoLuongCanMua))
        THROW 51051, N''Số lượng cần mua phải là số nguyên.'', 1;
    -- Lượng dư thực tế của vật tư đếm nguyên không được có phần lẻ.
    IF EXISTS (SELECT 1 FROM inserted i
               JOIN dbo.NGUYENVATLIEU v ON v.MaNVL=i.MaNVL
               WHERE v.DonViTinh IN (N''Bộ'',N''Can'',N''Chai'',N''Chiếc'',N''Cuộn'',N''Cái'',N''Cặp'',N''Gói'',N''Hộp'',N''PCS'',N''Thanh'',N''Túi'',N''Tấm'',N''Tờ'')
                 AND i.SoLuongDuSuDung <> FLOOR(i.SoLuongDuSuDung))
        THROW 51051, N''Lượng dư sử dụng của đơn vị đếm phải là số nguyên.'', 1;
END;');
EXEC(N'CREATE TRIGGER dbo.TR_FIX5_Nguyen_CHITIETDONDATMUA ON dbo.CHITIETDONDATMUA
AFTER INSERT, UPDATE AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM inserted i JOIN dbo.NGUYENVATLIEU v ON v.MaNVL=i.MaNVL
               WHERE v.DonViTinh IN (N''Bộ'',N''Can'',N''Chai'',N''Chiếc'',N''Cuộn'',N''Cái'',N''Cặp'',N''Gói'',N''Hộp'',N''PCS'',N''Thanh'',N''Túi'',N''Tấm'',N''Tờ'') AND (i.SoLuongDatMua<>FLOOR(i.SoLuongDatMua)))
        THROW 51051, N''Đơn vị đếm phải có số lượng nguyên (tấm, cái, bộ, cuộn, gói, hộp, tờ...).'', 1;
END;');
EXEC(N'CREATE TRIGGER dbo.TR_FIX5_Nguyen_CHITIETGIAOHANG ON dbo.CHITIETGIAOHANG
AFTER INSERT, UPDATE AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM inserted i JOIN dbo.NGUYENVATLIEU v ON v.MaNVL=i.MaNVL
               WHERE v.DonViTinh IN (N''Bộ'',N''Can'',N''Chai'',N''Chiếc'',N''Cuộn'',N''Cái'',N''Cặp'',N''Gói'',N''Hộp'',N''PCS'',N''Thanh'',N''Túi'',N''Tấm'',N''Tờ'') AND (i.SoLuongGiao<>FLOOR(i.SoLuongGiao)))
        THROW 51051, N''Đơn vị đếm phải có số lượng nguyên (tấm, cái, bộ, cuộn, gói, hộp, tờ...).'', 1;
END;');
EXEC(N'CREATE TRIGGER dbo.TR_FIX5_Nguyen_CHITIETKIEMTRACHATLUONG ON dbo.CHITIETKIEMTRACHATLUONG
AFTER INSERT, UPDATE AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM inserted i JOIN dbo.NGUYENVATLIEU v ON v.MaNVL=i.MaNVL
               WHERE v.DonViTinh IN (N''Bộ'',N''Can'',N''Chai'',N''Chiếc'',N''Cuộn'',N''Cái'',N''Cặp'',N''Gói'',N''Hộp'',N''PCS'',N''Thanh'',N''Túi'',N''Tấm'',N''Tờ'') AND (i.SoLuongDat<>FLOOR(i.SoLuongDat) OR i.SoLuongKhongDat<>FLOOR(i.SoLuongKhongDat)))
        THROW 51051, N''Đơn vị đếm phải có số lượng nguyên (tấm, cái, bộ, cuộn, gói, hộp, tờ...).'', 1;
END;');
EXEC(N'CREATE TRIGGER dbo.TR_FIX5_Nguyen_CHITIETPHIEUNHAPKHO ON dbo.CHITIETPHIEUNHAPKHO
AFTER INSERT, UPDATE AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM inserted i JOIN dbo.NGUYENVATLIEU v ON v.MaNVL=i.MaNVL
               WHERE v.DonViTinh IN (N''Bộ'',N''Can'',N''Chai'',N''Chiếc'',N''Cuộn'',N''Cái'',N''Cặp'',N''Gói'',N''Hộp'',N''PCS'',N''Thanh'',N''Túi'',N''Tấm'',N''Tờ'') AND (i.SoLuongNhap<>FLOOR(i.SoLuongNhap)))
        THROW 51051, N''Đơn vị đếm phải có số lượng nguyên (tấm, cái, bộ, cuộn, gói, hộp, tờ...).'', 1;
END;');
EXEC(N'CREATE TRIGGER dbo.TR_FIX5_Nguyen_CHITIETPHIEUTRAHANG ON dbo.CHITIETPHIEUTRAHANG
AFTER INSERT, UPDATE AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM inserted i JOIN dbo.NGUYENVATLIEU v ON v.MaNVL=i.MaNVL
               WHERE v.DonViTinh IN (N''Bộ'',N''Can'',N''Chai'',N''Chiếc'',N''Cuộn'',N''Cái'',N''Cặp'',N''Gói'',N''Hộp'',N''PCS'',N''Thanh'',N''Túi'',N''Tấm'',N''Tờ'') AND (i.SoLuongTra<>FLOOR(i.SoLuongTra)))
        THROW 51051, N''Đơn vị đếm phải có số lượng nguyên (tấm, cái, bộ, cuộn, gói, hộp, tờ...).'', 1;
END;');
EXEC(N'CREATE TRIGGER dbo.TR_FIX5_Nguyen_GiaoBu ON dbo.CHITIETGIAOHANG
AFTER INSERT, UPDATE AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM inserted i JOIN dbo.NGUYENVATLIEU v ON v.MaNVL=i.MaNVL
               WHERE v.DonViTinh IN (N''Bộ'',N''Can'',N''Chai'',N''Chiếc'',N''Cuộn'',N''Cái'',N''Cặp'',N''Gói'',N''Hộp'',N''PCS'',N''Thanh'',N''Túi'',N''Tấm'',N''Tờ'') AND (i.SoLuongBu<>FLOOR(i.SoLuongBu)))
        THROW 51051, N''Đơn vị đếm phải có số lượng nguyên (tấm, cái, bộ, cuộn, gói, hộp, tờ...).'', 1;
END;');
EXEC(N'CREATE TRIGGER dbo.TR_FIX5_Nguyen_LienKetDoiChieu ON dbo.CHITIETPHIEUNHAPKHO
AFTER INSERT, UPDATE AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM inserted i JOIN dbo.NGUYENVATLIEU v ON v.MaNVL=i.MaNVL
               WHERE v.DonViTinh IN (N''Bộ'',N''Can'',N''Chai'',N''Chiếc'',N''Cuộn'',N''Cái'',N''Cặp'',N''Gói'',N''Hộp'',N''PCS'',N''Thanh'',N''Túi'',N''Tấm'',N''Tờ'') AND (i.SoLuongNhap<>FLOOR(i.SoLuongNhap)))
        THROW 51051, N''Đơn vị đếm phải có số lượng nguyên (tấm, cái, bộ, cuộn, gói, hộp, tờ...).'', 1;
    IF EXISTS (SELECT 1 FROM inserted i JOIN dbo.CHITIETDOICHIEUCONGNO c ON c.MaDongDoiChieu=i.MaDongDoiChieu JOIN dbo.NGUYENVATLIEU v ON v.MaNVL=i.MaNVL
        WHERE v.DonViTinh IN (N''Bộ'',N''Can'',N''Chai'',N''Chiếc'',N''Cuộn'',N''Cái'',N''Cặp'',N''Gói'',N''Hộp'',N''PCS'',N''Thanh'',N''Túi'',N''Tấm'',N''Tờ'') AND c.SoLuongNCC<>FLOOR(c.SoLuongNCC))
        THROW 51052, N''Số lượng nhà cung cấp theo đơn vị đếm phải là số nguyên.'', 1;
END;');
EXEC(N'CREATE TRIGGER dbo.TR_FIX5_Nguyen_CHITIETDOICHIEUCONGNO ON dbo.CHITIETDOICHIEUCONGNO
AFTER INSERT, UPDATE AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM inserted i JOIN dbo.VW_PHIEUNHAPDOICHIEU p ON p.MaDongDoiChieu=i.MaDongDoiChieu JOIN dbo.NGUYENVATLIEU v ON v.MaNVL=p.MaNVL
        WHERE v.DonViTinh IN (N''Bộ'',N''Can'',N''Chai'',N''Chiếc'',N''Cuộn'',N''Cái'',N''Cặp'',N''Gói'',N''Hộp'',N''PCS'',N''Thanh'',N''Túi'',N''Tấm'',N''Tờ'') AND i.SoLuongNCC<>FLOOR(i.SoLuongNCC))
        THROW 51052, N''Số lượng nhà cung cấp theo đơn vị đếm phải là số nguyên.'', 1;
END;');

-- ============================================================
-- V (tiếp). TRIGGER VÀ KIỂM TRA TÍNH TOÀN VẸN KHI CÀI ĐẶT
-- ============================================================

EXEC(N'CREATE TRIGGER dbo.TR_BAOGIANHACUNGCAP_KiemTraHieuLuc
ON dbo.BAOGIANHACUNGCAP
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS
    (
        SELECT 1
        FROM inserted i
        JOIN dbo.BAOGIANHACUNGCAP g WITH (UPDLOCK, HOLDLOCK)
            ON g.MaNCC = i.MaNCC
            AND g.MaNVL = i.MaNVL
            AND g.MaGiaMua <> i.MaGiaMua
        WHERE
            (g.NgayKetThuc IS NULL
                OR i.NgayApDung <= g.NgayKetThuc)
            AND
            (i.NgayKetThuc IS NULL
                OR g.NgayApDung <= i.NgayKetThuc)
    )
    BEGIN
        THROW 51061,
            N''Nhà cung cấp đã có báo giá cho nguyên vật liệu này trong khoảng thời gian hiệu lực được chọn.'',
            1;
    END;
END;');

EXEC(N'CREATE TRIGGER dbo.TR_BAOGIANHACUNGCAP_DanhMucHoatDong ON dbo.BAOGIANHACUNGCAP AFTER INSERT, UPDATE AS
BEGIN
 SET NOCOUNT ON;
 IF EXISTS (SELECT 1 FROM inserted i JOIN dbo.NHACUNGCAP r ON r.MaNCC=i.MaNCC LEFT JOIN deleted d ON d.MaGiaMua=i.MaGiaMua WHERE (d.MaGiaMua IS NULL OR d.MaNCC<>i.MaNCC) AND r.TrangThai<>N''Đang hợp tác'')
 THROW 51070, N''Không thể tạo giao dịch mới với danh mục đã ngừng hoạt động.'', 1;
END;');

EXEC(N'CREATE TRIGGER dbo.TR_HOPDONGMUA_DanhMucHoatDong ON dbo.HOPDONGMUA AFTER INSERT, UPDATE AS
BEGIN
 SET NOCOUNT ON;
 IF EXISTS (SELECT 1 FROM inserted i JOIN dbo.NHACUNGCAP r ON r.MaNCC=i.MaNCC LEFT JOIN deleted d ON d.MaHopDong=i.MaHopDong WHERE (d.MaHopDong IS NULL OR d.MaNCC<>i.MaNCC) AND r.TrangThai<>N''Đang hợp tác'')
 THROW 51070, N''Không thể tạo giao dịch mới với danh mục đã ngừng hoạt động.'', 1;
END;');

EXEC(N'CREATE TRIGGER dbo.TR_YEUCAUMAU_DanhMucHoatDong ON dbo.YEUCAUMAU AFTER INSERT, UPDATE AS
BEGIN
 SET NOCOUNT ON;
 IF EXISTS (SELECT 1 FROM inserted i JOIN dbo.NHACUNGCAP r ON r.MaNCC=i.MaNCC LEFT JOIN deleted d ON d.MaYeuCauMau=i.MaYeuCauMau WHERE (d.MaYeuCauMau IS NULL OR d.MaNCC<>i.MaNCC) AND r.TrangThai<>N''Đang hợp tác'')
 THROW 51070, N''Không thể tạo giao dịch mới với danh mục đã ngừng hoạt động.'', 1;
END;');

EXEC(N'CREATE TRIGGER dbo.TR_DONHANGKHACH_DanhMucHoatDong ON dbo.DONHANGKHACH AFTER INSERT, UPDATE AS
BEGIN
 SET NOCOUNT ON;
 IF EXISTS (SELECT 1 FROM inserted i JOIN dbo.KHACHHANG r ON r.MaKH=i.MaKH LEFT JOIN deleted d ON d.MaDHK=i.MaDHK WHERE (d.MaDHK IS NULL OR d.MaKH<>i.MaKH) AND r.TrangThai<>N''Đang hoạt động'')
 THROW 51070, N''Không thể tạo giao dịch mới với danh mục đã ngừng hoạt động.'', 1;
END;');

EXEC(N'CREATE TRIGGER dbo.TR_DONDATMUA_DanhMucHoatDong ON dbo.DONDATMUA AFTER INSERT, UPDATE AS
BEGIN
 SET NOCOUNT ON;
 IF EXISTS (SELECT 1 FROM inserted i JOIN dbo.HOPDONGMUA h ON h.MaHopDong=i.MaHopDong JOIN dbo.NHACUNGCAP n ON n.MaNCC=h.MaNCC LEFT JOIN deleted d ON d.MaDonDatMua=i.MaDonDatMua WHERE (d.MaDonDatMua IS NULL OR d.MaHopDong<>i.MaHopDong OR i.LanTrinh>d.LanTrinh) AND n.TrangThai<>N''Đang hợp tác'')
 THROW 51070, N''Không thể tạo giao dịch mới với danh mục đã ngừng hoạt động.'', 1;
END;');

EXEC(N'CREATE TRIGGER dbo.TR_CHITIETDONDATMUA_DanhMucHoatDong ON dbo.CHITIETDONDATMUA AFTER INSERT, UPDATE AS
BEGIN
 SET NOCOUNT ON;
 IF EXISTS (SELECT 1 FROM inserted i JOIN dbo.NGUYENVATLIEU v ON v.MaNVL=i.MaNVL LEFT JOIN deleted d ON d.MaDonDatMua=i.MaDonDatMua AND d.MaNVL=i.MaNVL WHERE d.MaDonDatMua IS NULL AND v.TrangThai<>N''Đang sử dụng'')
 THROW 51070, N''Không thể tạo giao dịch mới với danh mục đã ngừng hoạt động.'', 1;
END;');

EXEC(N'CREATE TRIGGER dbo.TR_BAOGIANHACUNGCAP_VatTuHoatDong ON dbo.BAOGIANHACUNGCAP AFTER INSERT, UPDATE AS
BEGIN
 SET NOCOUNT ON;
 IF EXISTS (SELECT 1 FROM inserted i JOIN dbo.NGUYENVATLIEU v ON v.MaNVL=i.MaNVL LEFT JOIN deleted d ON d.MaGiaMua=i.MaGiaMua WHERE (d.MaGiaMua IS NULL OR d.MaNVL<>i.MaNVL) AND v.TrangThai<>N''Đang sử dụng'')
 THROW 51070, N''Không thể tạo giao dịch mới với danh mục đã ngừng hoạt động.'', 1;
END;');

EXEC(N'CREATE TRIGGER dbo.TR_YEUCAUMAU_VatTuHoatDong ON dbo.YEUCAUMAU AFTER INSERT, UPDATE AS
BEGIN
 SET NOCOUNT ON;
 IF EXISTS (SELECT 1 FROM inserted i JOIN dbo.NGUYENVATLIEU v ON v.MaNVL=i.MaNVL LEFT JOIN deleted d ON d.MaYeuCauMau=i.MaYeuCauMau WHERE (d.MaYeuCauMau IS NULL OR d.MaNVL<>i.MaNVL) AND v.TrangThai<>N''Đang sử dụng'')
 THROW 51070, N''Không thể tạo giao dịch mới với danh mục đã ngừng hoạt động.'', 1;
END;');

IF (SELECT COUNT(*) FROM sys.columns c JOIN sys.tables t ON c.object_id=t.object_id WHERE t.is_ms_shipped=0) <> 210
    THROW 51099, N'Số cột không khớp thiết kế 34 bảng.', 1;

IF EXISTS (SELECT 1 FROM (VALUES
('dbo.NHACUNGCAP','MaNCC','char',10,-1,-1),
('dbo.NHACUNGCAP','TenNCC','nvarchar',200,-1,-1),
('dbo.NHACUNGCAP','MaSoThue','varchar',20,-1,-1),
('dbo.NHACUNGCAP','DiaChi','nvarchar',510,-1,-1),
('dbo.NHACUNGCAP','DienThoai','varchar',15,-1,-1),
('dbo.NHACUNGCAP','Email','varchar',254,-1,-1),
('dbo.NHACUNGCAP','SoNgayThanhToanMacDinh','int',-1,-1,-1),
('dbo.NHACUNGCAP','TrangThai','nvarchar',60,-1,-1),
('dbo.NGUYENVATLIEU','MaNVL','char',10,-1,-1),
('dbo.NGUYENVATLIEU','TenNVL','nvarchar',200,-1,-1),
('dbo.NGUYENVATLIEU','QuyCach','nvarchar',400,-1,-1),
('dbo.NGUYENVATLIEU','DonViTinh','nvarchar',40,-1,-1),
('dbo.NGUYENVATLIEU','NhomVatTu','nvarchar',100,-1,-1),
('dbo.NGUYENVATLIEU','YeuCauXacNhanMau','bit',-1,-1,-1),
('dbo.NGUYENVATLIEU','TrangThai','nvarchar',60,-1,-1),
('dbo.NGUYENVATLIEU','GhiChu','nvarchar',400,-1,-1),
('dbo.SANPHAM','MaSP','char',10,-1,-1),
('dbo.SANPHAM','TenSP','nvarchar',200,-1,-1),
('dbo.SANPHAM','QuyCach','nvarchar',400,-1,-1),
('dbo.SANPHAM','DonViTinh','nvarchar',40,-1,-1),
('dbo.NHANVIEN','MaNV','char',10,-1,-1),
('dbo.NHANVIEN','HoTen','nvarchar',200,-1,-1),
('dbo.NHANVIEN','BoPhan','nvarchar',120,-1,-1),
('dbo.NHANVIEN','ChucVu','nvarchar',120,-1,-1),
('dbo.NHANVIEN','Email','varchar',254,-1,-1),
('dbo.NHANVIEN','TrangThai','nvarchar',60,-1,-1),
('dbo.KHACHHANG','MaKH','char',10,-1,-1),
('dbo.KHACHHANG','TenKH','nvarchar',300,-1,-1),
('dbo.KHACHHANG','NguoiLienHe','nvarchar',200,-1,-1),
('dbo.KHACHHANG','DienThoai','varchar',15,-1,-1),
('dbo.KHACHHANG','Email','varchar',254,-1,-1),
('dbo.KHACHHANG','DiaChi','nvarchar',510,-1,-1),
('dbo.KHACHHANG','TrangThai','nvarchar',60,-1,-1),
('dbo.DONHANGKHACH','MaDHK','char',10,-1,-1),
('dbo.DONHANGKHACH','NgayTiepNhan','date',-1,-1,-1),
('dbo.DONHANGKHACH','NgayGiaoYeuCau','date',-1,-1,-1),
('dbo.DONHANGKHACH','GhiChu','nvarchar',400,-1,-1),
('dbo.DONHANGKHACH','MaKH','char',10,-1,-1),
('dbo.DINHMUCNGUYENVATLIEU','MaDinhMuc','char',10,-1,-1),
('dbo.DINHMUCNGUYENVATLIEU','PhienBan','int',-1,-1,-1),
('dbo.DINHMUCNGUYENVATLIEU','NgayLap','date',-1,-1,-1),
('dbo.DINHMUCNGUYENVATLIEU','TrangThai','nvarchar',60,-1,-1),
('dbo.DINHMUCNGUYENVATLIEU','GhiChu','nvarchar',400,-1,-1),
('dbo.DINHMUCNGUYENVATLIEU','MaSP','char',10,-1,-1),
('dbo.NHUCAUMUA','MaNhuCau','char',10,-1,-1),
('dbo.NHUCAUMUA','NgayLap','date',-1,-1,-1),
('dbo.NHUCAUMUA','TrangThai','nvarchar',60,-1,-1),
('dbo.NHUCAUMUA','GhiChu','nvarchar',400,-1,-1),
('dbo.NHUCAUMUA','MaDHK','char',10,-1,-1),
('dbo.NHUCAUMUA','MaNV','char',10,-1,-1),
('dbo.CHITIETDONHANGKHACH','MaDHK','char',10,-1,-1),
('dbo.CHITIETDONHANGKHACH','MaSP','char',10,-1,-1),
('dbo.CHITIETDONHANGKHACH','SoLuongDat','decimal',-1,18,2),
('dbo.CHITIETDINHMUC','MaDinhMuc','char',10,-1,-1),
('dbo.CHITIETDINHMUC','MaNVL','char',10,-1,-1),
('dbo.CHITIETDINHMUC','SoLuongSuDung','decimal',-1,18,2),
('dbo.NHUCAUDINHMUC','MaNhuCau','char',10,-1,-1),
('dbo.NHUCAUDINHMUC','MaDinhMuc','char',10,-1,-1),
('dbo.CHITIETNHUCAUMUA','MaNhuCau','char',10,-1,-1),
('dbo.CHITIETNHUCAUMUA','MaNVL','char',10,-1,-1),
('dbo.CHITIETNHUCAUMUA','SoLuongTheoNhuCau','decimal',-1,18,2),
('dbo.CHITIETNHUCAUMUA','SoLuongDuSuDung','decimal',-1,18,2),
('dbo.CHITIETNHUCAUMUA','SoLuongCanMua','decimal',-1,18,2),
('dbo.YEUCAUMAU','MaYeuCauMau','char',10,-1,-1),
('dbo.YEUCAUMAU','NgayYeuCau','date',-1,-1,-1),
('dbo.YEUCAUMAU','YeuCauMau','nvarchar',500,-1,-1),
('dbo.YEUCAUMAU','TrangThai','nvarchar',60,-1,-1),
('dbo.YEUCAUMAU','MaNCC','char',10,-1,-1),
('dbo.YEUCAUMAU','MaNVL','char',10,-1,-1),
('dbo.YEUCAUMAU','MaNV','char',10,-1,-1),
('dbo.MAUNGUYENVATLIEU','MaMau','char',10,-1,-1),
('dbo.MAUNGUYENVATLIEU','LanGuiMau','int',-1,-1,-1),
('dbo.MAUNGUYENVATLIEU','NgayNhanMau','date',-1,-1,-1),
('dbo.MAUNGUYENVATLIEU','NgayXacNhan','date',-1,-1,-1),
('dbo.MAUNGUYENVATLIEU','KetQuaXacNhan','nvarchar',60,-1,-1),
('dbo.MAUNGUYENVATLIEU','NoiDungPhanHoi','nvarchar',500,-1,-1),
('dbo.MAUNGUYENVATLIEU','MaYeuCauMau','char',10,-1,-1),
('dbo.MAUNGUYENVATLIEU','MaNV','char',10,-1,-1),
('dbo.BAOGIANHACUNGCAP','MaGiaMua','char',10,-1,-1),
('dbo.BAOGIANHACUNGCAP','DonGia','decimal',-1,18,0),
('dbo.BAOGIANHACUNGCAP','NgayApDung','date',-1,-1,-1),
('dbo.BAOGIANHACUNGCAP','NgayKetThuc','date',-1,-1,-1),
('dbo.BAOGIANHACUNGCAP','GhiChu','nvarchar',400,-1,-1),
('dbo.BAOGIANHACUNGCAP','MaNCC','char',10,-1,-1),
('dbo.BAOGIANHACUNGCAP','MaNVL','char',10,-1,-1),
('dbo.HOPDONGMUA','MaHopDong','char',10,-1,-1),
('dbo.HOPDONGMUA','SoHopDong','nvarchar',100,-1,-1),
('dbo.HOPDONGMUA','LoaiHopDong','nvarchar',100,-1,-1),
('dbo.HOPDONGMUA','NgayKy','date',-1,-1,-1),
('dbo.HOPDONGMUA','NgayHieuLuc','date',-1,-1,-1),
('dbo.HOPDONGMUA','NgayHetHan','date',-1,-1,-1),
('dbo.HOPDONGMUA','DieuKhoanGiaoHang','nvarchar',500,-1,-1),
('dbo.HOPDONGMUA','SoNgayThanhToan','int',-1,-1,-1),
('dbo.HOPDONGMUA','MaNCC','char',10,-1,-1),
('dbo.DONDATMUA','MaDonDatMua','char',10,-1,-1),
('dbo.DONDATMUA','NgayLap','date',-1,-1,-1),
('dbo.DONDATMUA','NgayGiaoYeuCau','date',-1,-1,-1),
('dbo.DONDATMUA','LanTrinh','int',-1,-1,-1),
('dbo.DONDATMUA','NgayGuiNCC','date',-1,-1,-1),
('dbo.DONDATMUA','TrangThai','nvarchar',60,-1,-1),
('dbo.DONDATMUA','GhiChu','nvarchar',400,-1,-1),
('dbo.DONDATMUA','MaHopDong','char',10,-1,-1),
('dbo.DONDATMUA','MaNV','char',10,-1,-1),
('dbo.CHITIETDONDATMUA','MaDonDatMua','char',10,-1,-1),
('dbo.CHITIETDONDATMUA','MaNVL','char',10,-1,-1),
('dbo.CHITIETDONDATMUA','SoLuongDatMua','decimal',-1,18,2),
('dbo.CHITIETDONDATMUA','DonGiaDatMua','decimal',-1,18,0),
('dbo.CHITIETDONDATMUA','MaNhuCau','char',10,-1,-1),
('dbo.LICHSUPHEDUYETDONMUA','MaLanDuyet','char',10,-1,-1),
('dbo.LICHSUPHEDUYETDONMUA','LanTrinh','int',-1,-1,-1),
('dbo.LICHSUPHEDUYETDONMUA','CapDuyet','tinyint',-1,-1,-1),
('dbo.LICHSUPHEDUYETDONMUA','ThoiDiemXuLy','datetime2',-1,-1,0),
('dbo.LICHSUPHEDUYETDONMUA','KetQua','nvarchar',60,-1,-1),
('dbo.LICHSUPHEDUYETDONMUA','LyDo','nvarchar',400,-1,-1),
('dbo.LICHSUPHEDUYETDONMUA','MaDonDatMua','char',10,-1,-1),
('dbo.LICHSUPHEDUYETDONMUA','MaNV','char',10,-1,-1),
('dbo.DOTGIAOHANG','MaDotGiao','char',10,-1,-1),
('dbo.DOTGIAOHANG','NgayGiao','date',-1,-1,-1),
('dbo.DOTGIAOHANG','SoPhieuGiaoHang','nvarchar',100,-1,-1),
('dbo.DOTGIAOHANG','GhiChu','nvarchar',400,-1,-1),
('dbo.DOTGIAOHANG','MaDonDatMua','char',10,-1,-1),
('dbo.CHITIETGIAOHANG','MaDotGiao','char',10,-1,-1),
('dbo.CHITIETGIAOHANG','MaNVL','char',10,-1,-1),
('dbo.CHITIETGIAOHANG','SoLuongGiao','decimal',-1,18,2),
('dbo.CHITIETGIAOHANG','SoLuongBu','decimal',-1,18,2),
('dbo.CHITIETGIAOHANG','MaPhieuTra','char',10,-1,-1),
('dbo.CHITIETGIAOHANG','MaKiemTra','char',10,-1,-1),
('dbo.KIEMTRACHATLUONG','MaKiemTra','char',10,-1,-1),
('dbo.KIEMTRACHATLUONG','NgayKiemTra','date',-1,-1,-1),
('dbo.KIEMTRACHATLUONG','SoPhieuKhongDat','nvarchar',100,-1,-1),
('dbo.KIEMTRACHATLUONG','GhiChu','nvarchar',400,-1,-1),
('dbo.KIEMTRACHATLUONG','MaDotGiao','char',10,-1,-1),
('dbo.KIEMTRACHATLUONG','MaNV','char',10,-1,-1),
('dbo.CHITIETKIEMTRACHATLUONG','MaKiemTra','char',10,-1,-1),
('dbo.CHITIETKIEMTRACHATLUONG','MaNVL','char',10,-1,-1),
('dbo.CHITIETKIEMTRACHATLUONG','SoLuongDat','decimal',-1,18,2),
('dbo.CHITIETKIEMTRACHATLUONG','SoLuongKhongDat','decimal',-1,18,2),
('dbo.CHITIETKIEMTRACHATLUONG','LyDoKhongDat','nvarchar',400,-1,-1),
('dbo.PHIEUNHAPKHO','MaPhieuNhap','char',10,-1,-1),
('dbo.PHIEUNHAPKHO','NgayNhap','date',-1,-1,-1),
('dbo.PHIEUNHAPKHO','GhiChu','nvarchar',400,-1,-1),
('dbo.PHIEUNHAPKHO','MaNV','char',10,-1,-1),
('dbo.CHITIETPHIEUNHAPKHO','MaPhieuNhap','char',10,-1,-1),
('dbo.CHITIETPHIEUNHAPKHO','MaKiemTra','char',10,-1,-1),
('dbo.CHITIETPHIEUNHAPKHO','MaNVL','char',10,-1,-1),
('dbo.CHITIETPHIEUNHAPKHO','SoLuongNhap','decimal',-1,18,2),
('dbo.CHITIETPHIEUNHAPKHO','MaDongDoiChieu','char',10,-1,-1),
('dbo.PHIEUTRAHANG','MaPhieuTra','char',10,-1,-1),
('dbo.PHIEUTRAHANG','NgayTra','date',-1,-1,-1),
('dbo.PHIEUTRAHANG','LyDoTra','nvarchar',400,-1,-1),
('dbo.PHIEUTRAHANG','GhiChu','nvarchar',400,-1,-1),
('dbo.PHIEUTRAHANG','MaNV','char',10,-1,-1),
('dbo.CHITIETPHIEUTRAHANG','MaPhieuTra','char',10,-1,-1),
('dbo.CHITIETPHIEUTRAHANG','MaKiemTra','char',10,-1,-1),
('dbo.CHITIETPHIEUTRAHANG','MaNVL','char',10,-1,-1),
('dbo.CHITIETPHIEUTRAHANG','SoLuongTra','decimal',-1,18,2),
('dbo.CHITIETPHIEUTRAHANG','PhuongAnKhacPhuc','nvarchar',200,-1,-1),
('dbo.DOICHIEUCONGNO','MaDoiChieu','char',10,-1,-1),
('dbo.DOICHIEUCONGNO','TuNgay','date',-1,-1,-1),
('dbo.DOICHIEUCONGNO','DenNgay','date',-1,-1,-1),
('dbo.DOICHIEUCONGNO','NgayThuMuaXacNhan','date',-1,-1,-1),
('dbo.DOICHIEUCONGNO','NgayHoanTatChot','date',-1,-1,-1),
('dbo.DOICHIEUCONGNO','TrangThai','nvarchar',60,-1,-1),
('dbo.DOICHIEUCONGNO','GhiChu','nvarchar',400,-1,-1),
('dbo.DOICHIEUCONGNO','MaNCC','char',10,-1,-1),
('dbo.DOICHIEUCONGNO','MaNVLap','char',10,-1,-1),
('dbo.DOICHIEUCONGNO','MaNVRaSoat','char',10,-1,-1),
('dbo.CHITIETDOICHIEUCONGNO','MaDongDoiChieu','char',10,-1,-1),
('dbo.CHITIETDOICHIEUCONGNO','SoDonDatMuaNCC','nvarchar',100,-1,-1),
('dbo.CHITIETDOICHIEUCONGNO','MaHangNCC','nvarchar',100,-1,-1),
('dbo.CHITIETDOICHIEUCONGNO','DienGiaiNCC','nvarchar',400,-1,-1),
('dbo.CHITIETDOICHIEUCONGNO','SoLuongNCC','decimal',-1,18,2),
('dbo.CHITIETDOICHIEUCONGNO','DonGiaNCC','decimal',-1,18,0),
('dbo.CHITIETDOICHIEUCONGNO','ThanhTienNCC','decimal',-1,18,0),
('dbo.CHITIETDOICHIEUCONGNO','KetQuaDoiChieu','nvarchar',100,-1,-1),
('dbo.CHITIETDOICHIEUCONGNO','NoiDungXuLy','nvarchar',500,-1,-1),
('dbo.CHITIETDOICHIEUCONGNO','MaDoiChieu','char',10,-1,-1),
('dbo.HOADONNHACUNGCAP','MaHoaDon','char',10,-1,-1),
('dbo.HOADONNHACUNGCAP','SoHoaDon','varchar',50,-1,-1),
('dbo.HOADONNHACUNGCAP','KyHieu','varchar',50,-1,-1),
('dbo.HOADONNHACUNGCAP','NgayHoaDon','date',-1,-1,-1),
('dbo.HOADONNHACUNGCAP','TienTruocThue','decimal',-1,18,0),
('dbo.HOADONNHACUNGCAP','TienThue','decimal',-1,18,0),
('dbo.HOADONNHACUNGCAP','TongThanhToan','decimal',-1,18,0),
('dbo.HOADONNHACUNGCAP','SoNgayThanhToan','int',-1,-1,-1),
('dbo.HOADONNHACUNGCAP','HanThanhToan','date',-1,-1,-1),
('dbo.HOADONNHACUNGCAP','MaDoiChieu','char',10,-1,-1),
('dbo.THANHTOANHOADON','MaThanhToan','char',10,-1,-1),
('dbo.THANHTOANHOADON','NgayThanhToan','date',-1,-1,-1),
('dbo.THANHTOANHOADON','SoTien','decimal',-1,18,0),
('dbo.THANHTOANHOADON','HinhThuc','nvarchar',100,-1,-1),
('dbo.THANHTOANHOADON','SoChungTu','nvarchar',200,-1,-1),
('dbo.THANHTOANHOADON','GhiChu','nvarchar',400,-1,-1),
('dbo.THANHTOANHOADON','MaHoaDon','char',10,-1,-1),
('dbo.THANHTOANHOADON','MaNV','char',10,-1,-1),
('dbo.VAITRO','MaVaiTro','char',5,-1,-1),
('dbo.VAITRO','TenVaiTro','nvarchar',200,-1,-1),
('dbo.VAITRO','MoTa','nvarchar',400,-1,-1),
('dbo.TAIKHOAN','TenDangNhap','varchar',50,-1,-1),
('dbo.TAIKHOAN','MatKhau','varchar',255,-1,-1),
('dbo.TAIKHOAN','BatBuocDoiMatKhau','bit',-1,-1,-1),
('dbo.TAIKHOAN','TrangThai','nvarchar',60,-1,-1),
('dbo.TAIKHOAN','MaNV','char',10,-1,-1),
('dbo.TAIKHOAN','MaVaiTro','char',5,-1,-1),
('dbo.NHATKYHETHONG','MaNhatKy','bigint',-1,-1,-1),
('dbo.NHATKYHETHONG','ThoiGian','datetime2',-1,-1,0),
('dbo.NHATKYHETHONG','NguoiDung','nvarchar',100,-1,-1),
('dbo.NHATKYHETHONG','ThaoTac','nvarchar',200,-1,-1),
('dbo.NHATKYHETHONG','DoiTuong','nvarchar',200,-1,-1),
('dbo.NHATKYHETHONG','ChiTiet','nvarchar',2000,-1,-1)
) e(tbl,col,typ,maxlen,prec,sc)
LEFT JOIN sys.columns c ON c.object_id=OBJECT_ID(e.tbl) AND c.name=e.col
LEFT JOIN sys.types t ON t.user_type_id=c.user_type_id
WHERE c.column_id IS NULL OR t.name<>e.typ
   OR (e.maxlen>=0 AND c.max_length<>e.maxlen)
   OR (e.prec>=0 AND c.precision<>e.prec)
   OR (e.sc>=0 AND c.scale<>e.sc))
    THROW 51099, N'Cấu trúc cột không khớp thiết kế 34 bảng.', 1;

IF EXISTS(SELECT 1 FROM (VALUES
('dbo.NHACUNGCAP','MaNCC'),
('dbo.NHACUNGCAP','TenNCC'),
('dbo.NHACUNGCAP','MaSoThue'),
('dbo.NHACUNGCAP','DiaChi'),
('dbo.NHACUNGCAP','DienThoai'),
('dbo.NHACUNGCAP','Email'),
('dbo.NHACUNGCAP','SoNgayThanhToanMacDinh'),
('dbo.NHACUNGCAP','TrangThai'),
('dbo.NGUYENVATLIEU','MaNVL'),
('dbo.NGUYENVATLIEU','TenNVL'),
('dbo.NGUYENVATLIEU','QuyCach'),
('dbo.NGUYENVATLIEU','DonViTinh'),
('dbo.NGUYENVATLIEU','NhomVatTu'),
('dbo.NGUYENVATLIEU','YeuCauXacNhanMau'),
('dbo.NGUYENVATLIEU','TrangThai'),
('dbo.NGUYENVATLIEU','GhiChu'),
('dbo.SANPHAM','MaSP'),
('dbo.SANPHAM','TenSP'),
('dbo.SANPHAM','QuyCach'),
('dbo.SANPHAM','DonViTinh'),
('dbo.NHANVIEN','MaNV'),
('dbo.NHANVIEN','HoTen'),
('dbo.NHANVIEN','BoPhan'),
('dbo.NHANVIEN','ChucVu'),
('dbo.NHANVIEN','Email'),
('dbo.NHANVIEN','TrangThai'),
('dbo.KHACHHANG','MaKH'),
('dbo.KHACHHANG','TenKH'),
('dbo.KHACHHANG','NguoiLienHe'),
('dbo.KHACHHANG','DienThoai'),
('dbo.KHACHHANG','Email'),
('dbo.KHACHHANG','DiaChi'),
('dbo.KHACHHANG','TrangThai'),
('dbo.DONHANGKHACH','MaDHK'),
('dbo.DONHANGKHACH','NgayTiepNhan'),
('dbo.DONHANGKHACH','NgayGiaoYeuCau'),
('dbo.DONHANGKHACH','GhiChu'),
('dbo.DONHANGKHACH','MaKH'),
('dbo.DINHMUCNGUYENVATLIEU','MaDinhMuc'),
('dbo.DINHMUCNGUYENVATLIEU','PhienBan'),
('dbo.DINHMUCNGUYENVATLIEU','NgayLap'),
('dbo.DINHMUCNGUYENVATLIEU','TrangThai'),
('dbo.DINHMUCNGUYENVATLIEU','GhiChu'),
('dbo.DINHMUCNGUYENVATLIEU','MaSP'),
('dbo.NHUCAUMUA','MaNhuCau'),
('dbo.NHUCAUMUA','NgayLap'),
('dbo.NHUCAUMUA','TrangThai'),
('dbo.NHUCAUMUA','GhiChu'),
('dbo.NHUCAUMUA','MaDHK'),
('dbo.NHUCAUMUA','MaNV'),
('dbo.CHITIETDONHANGKHACH','MaDHK'),
('dbo.CHITIETDONHANGKHACH','MaSP'),
('dbo.CHITIETDONHANGKHACH','SoLuongDat'),
('dbo.CHITIETDINHMUC','MaDinhMuc'),
('dbo.CHITIETDINHMUC','MaNVL'),
('dbo.CHITIETDINHMUC','SoLuongSuDung'),
('dbo.NHUCAUDINHMUC','MaNhuCau'),
('dbo.NHUCAUDINHMUC','MaDinhMuc'),
('dbo.CHITIETNHUCAUMUA','MaNhuCau'),
('dbo.CHITIETNHUCAUMUA','MaNVL'),
('dbo.CHITIETNHUCAUMUA','SoLuongTheoNhuCau'),
('dbo.CHITIETNHUCAUMUA','SoLuongDuSuDung'),
('dbo.CHITIETNHUCAUMUA','SoLuongCanMua'),
('dbo.YEUCAUMAU','MaYeuCauMau'),
('dbo.YEUCAUMAU','NgayYeuCau'),
('dbo.YEUCAUMAU','YeuCauMau'),
('dbo.YEUCAUMAU','TrangThai'),
('dbo.YEUCAUMAU','MaNCC'),
('dbo.YEUCAUMAU','MaNVL'),
('dbo.YEUCAUMAU','MaNV'),
('dbo.MAUNGUYENVATLIEU','MaMau'),
('dbo.MAUNGUYENVATLIEU','LanGuiMau'),
('dbo.MAUNGUYENVATLIEU','NgayNhanMau'),
('dbo.MAUNGUYENVATLIEU','NgayXacNhan'),
('dbo.MAUNGUYENVATLIEU','KetQuaXacNhan'),
('dbo.MAUNGUYENVATLIEU','NoiDungPhanHoi'),
('dbo.MAUNGUYENVATLIEU','MaYeuCauMau'),
('dbo.MAUNGUYENVATLIEU','MaNV'),
('dbo.BAOGIANHACUNGCAP','MaGiaMua'),
('dbo.BAOGIANHACUNGCAP','DonGia'),
('dbo.BAOGIANHACUNGCAP','NgayApDung'),
('dbo.BAOGIANHACUNGCAP','NgayKetThuc'),
('dbo.BAOGIANHACUNGCAP','GhiChu'),
('dbo.BAOGIANHACUNGCAP','MaNCC'),
('dbo.BAOGIANHACUNGCAP','MaNVL'),
('dbo.HOPDONGMUA','MaHopDong'),
('dbo.HOPDONGMUA','SoHopDong'),
('dbo.HOPDONGMUA','LoaiHopDong'),
('dbo.HOPDONGMUA','NgayKy'),
('dbo.HOPDONGMUA','NgayHieuLuc'),
('dbo.HOPDONGMUA','NgayHetHan'),
('dbo.HOPDONGMUA','DieuKhoanGiaoHang'),
('dbo.HOPDONGMUA','SoNgayThanhToan'),
('dbo.HOPDONGMUA','MaNCC'),
('dbo.DONDATMUA','MaDonDatMua'),
('dbo.DONDATMUA','NgayLap'),
('dbo.DONDATMUA','NgayGiaoYeuCau'),
('dbo.DONDATMUA','LanTrinh'),
('dbo.DONDATMUA','NgayGuiNCC'),
('dbo.DONDATMUA','TrangThai'),
('dbo.DONDATMUA','GhiChu'),
('dbo.DONDATMUA','MaHopDong'),
('dbo.DONDATMUA','MaNV'),
('dbo.CHITIETDONDATMUA','MaDonDatMua'),
('dbo.CHITIETDONDATMUA','MaNVL'),
('dbo.CHITIETDONDATMUA','SoLuongDatMua'),
('dbo.CHITIETDONDATMUA','DonGiaDatMua'),
('dbo.CHITIETDONDATMUA','MaNhuCau'),
('dbo.VW_NHUCAUDATMUA','MaDonDatMua'),
('dbo.VW_NHUCAUDATMUA','MaNhuCau'),
('dbo.VW_NHUCAUDATMUA','MaNVL'),
('dbo.VW_NHUCAUDATMUA','SoLuongPhanBo'),
('dbo.LICHSUPHEDUYETDONMUA','MaLanDuyet'),
('dbo.LICHSUPHEDUYETDONMUA','LanTrinh'),
('dbo.LICHSUPHEDUYETDONMUA','CapDuyet'),
('dbo.LICHSUPHEDUYETDONMUA','ThoiDiemXuLy'),
('dbo.LICHSUPHEDUYETDONMUA','KetQua'),
('dbo.LICHSUPHEDUYETDONMUA','LyDo'),
('dbo.LICHSUPHEDUYETDONMUA','MaDonDatMua'),
('dbo.LICHSUPHEDUYETDONMUA','MaNV'),
('dbo.DOTGIAOHANG','MaDotGiao'),
('dbo.DOTGIAOHANG','NgayGiao'),
('dbo.DOTGIAOHANG','SoPhieuGiaoHang'),
('dbo.DOTGIAOHANG','GhiChu'),
('dbo.DOTGIAOHANG','MaDonDatMua'),
('dbo.CHITIETGIAOHANG','MaDotGiao'),
('dbo.CHITIETGIAOHANG','MaNVL'),
('dbo.CHITIETGIAOHANG','SoLuongGiao'),
('dbo.CHITIETGIAOHANG','MaPhieuTra'),
('dbo.CHITIETGIAOHANG','MaKiemTra'),
('dbo.CHITIETGIAOHANG','SoLuongBu'),
('dbo.KIEMTRACHATLUONG','MaKiemTra'),
('dbo.KIEMTRACHATLUONG','NgayKiemTra'),
('dbo.KIEMTRACHATLUONG','SoPhieuKhongDat'),
('dbo.KIEMTRACHATLUONG','GhiChu'),
('dbo.KIEMTRACHATLUONG','MaDotGiao'),
('dbo.KIEMTRACHATLUONG','MaNV'),
('dbo.CHITIETKIEMTRACHATLUONG','MaKiemTra'),
('dbo.CHITIETKIEMTRACHATLUONG','MaNVL'),
('dbo.CHITIETKIEMTRACHATLUONG','SoLuongDat'),
('dbo.CHITIETKIEMTRACHATLUONG','SoLuongKhongDat'),
('dbo.CHITIETKIEMTRACHATLUONG','LyDoKhongDat'),
('dbo.PHIEUNHAPKHO','MaPhieuNhap'),
('dbo.PHIEUNHAPKHO','NgayNhap'),
('dbo.PHIEUNHAPKHO','GhiChu'),
('dbo.PHIEUNHAPKHO','MaNV'),
('dbo.CHITIETPHIEUNHAPKHO','MaPhieuNhap'),
('dbo.CHITIETPHIEUNHAPKHO','MaKiemTra'),
('dbo.CHITIETPHIEUNHAPKHO','MaNVL'),
('dbo.CHITIETPHIEUNHAPKHO','SoLuongNhap'),
('dbo.CHITIETPHIEUNHAPKHO','MaDongDoiChieu'),
('dbo.PHIEUTRAHANG','MaPhieuTra'),
('dbo.PHIEUTRAHANG','NgayTra'),
('dbo.PHIEUTRAHANG','LyDoTra'),
('dbo.PHIEUTRAHANG','GhiChu'),
('dbo.PHIEUTRAHANG','MaNV'),
('dbo.CHITIETPHIEUTRAHANG','MaPhieuTra'),
('dbo.CHITIETPHIEUTRAHANG','MaKiemTra'),
('dbo.CHITIETPHIEUTRAHANG','MaNVL'),
('dbo.CHITIETPHIEUTRAHANG','SoLuongTra'),
('dbo.CHITIETPHIEUTRAHANG','PhuongAnKhacPhuc'),
('dbo.VW_GIAOBUTHEOPHIEUTRA','MaDotGiao'),
('dbo.VW_GIAOBUTHEOPHIEUTRA','MaNVL'),
('dbo.VW_GIAOBUTHEOPHIEUTRA','MaPhieuTra'),
('dbo.VW_GIAOBUTHEOPHIEUTRA','MaKiemTra'),
('dbo.VW_GIAOBUTHEOPHIEUTRA','SoLuongBu'),
('dbo.DOICHIEUCONGNO','MaDoiChieu'),
('dbo.DOICHIEUCONGNO','TuNgay'),
('dbo.DOICHIEUCONGNO','DenNgay'),
('dbo.DOICHIEUCONGNO','NgayThuMuaXacNhan'),
('dbo.DOICHIEUCONGNO','NgayHoanTatChot'),
('dbo.DOICHIEUCONGNO','TrangThai'),
('dbo.DOICHIEUCONGNO','GhiChu'),
('dbo.DOICHIEUCONGNO','MaNCC'),
('dbo.DOICHIEUCONGNO','MaNVLap'),
('dbo.DOICHIEUCONGNO','MaNVRaSoat'),
('dbo.CHITIETDOICHIEUCONGNO','MaDongDoiChieu'),
('dbo.CHITIETDOICHIEUCONGNO','SoDonDatMuaNCC'),
('dbo.CHITIETDOICHIEUCONGNO','MaHangNCC'),
('dbo.CHITIETDOICHIEUCONGNO','DienGiaiNCC'),
('dbo.CHITIETDOICHIEUCONGNO','SoLuongNCC'),
('dbo.CHITIETDOICHIEUCONGNO','DonGiaNCC'),
('dbo.CHITIETDOICHIEUCONGNO','ThanhTienNCC'),
('dbo.CHITIETDOICHIEUCONGNO','KetQuaDoiChieu'),
('dbo.CHITIETDOICHIEUCONGNO','NoiDungXuLy'),
('dbo.CHITIETDOICHIEUCONGNO','MaDoiChieu'),
('dbo.VW_PHIEUNHAPDOICHIEU','MaDongDoiChieu'),
('dbo.VW_PHIEUNHAPDOICHIEU','MaPhieuNhap'),
('dbo.VW_PHIEUNHAPDOICHIEU','MaKiemTra'),
('dbo.VW_PHIEUNHAPDOICHIEU','MaNVL'),
('dbo.VW_PHIEUNHAPDOICHIEU','SoLuongDoiChieu'),
('dbo.HOADONNHACUNGCAP','MaHoaDon'),
('dbo.HOADONNHACUNGCAP','SoHoaDon'),
('dbo.HOADONNHACUNGCAP','KyHieu'),
('dbo.HOADONNHACUNGCAP','NgayHoaDon'),
('dbo.HOADONNHACUNGCAP','TienTruocThue'),
('dbo.HOADONNHACUNGCAP','TienThue'),
('dbo.HOADONNHACUNGCAP','TongThanhToan'),
('dbo.HOADONNHACUNGCAP','SoNgayThanhToan'),
('dbo.HOADONNHACUNGCAP','HanThanhToan'),
('dbo.HOADONNHACUNGCAP','MaDoiChieu'),
('dbo.THANHTOANHOADON','MaThanhToan'),
('dbo.THANHTOANHOADON','MaHoaDon'),
('dbo.THANHTOANHOADON','NgayThanhToan'),
('dbo.THANHTOANHOADON','SoTien'),
('dbo.THANHTOANHOADON','HinhThuc'),
('dbo.THANHTOANHOADON','SoChungTu'),
('dbo.THANHTOANHOADON','GhiChu'),
('dbo.THANHTOANHOADON','MaNV'),
('dbo.VAITRO','MaVaiTro'),
('dbo.VAITRO','TenVaiTro'),
('dbo.VAITRO','MoTa'),
('dbo.TAIKHOAN','TenDangNhap'),
('dbo.TAIKHOAN','MatKhau'),
('dbo.TAIKHOAN','TrangThai'),
('dbo.TAIKHOAN','MaNV'),
('dbo.TAIKHOAN','MaVaiTro'),
('dbo.NHATKYHETHONG','MaNhatKy'),
('dbo.NHATKYHETHONG','ThoiGian'),
('dbo.NHATKYHETHONG','NguoiDung'),
('dbo.NHATKYHETHONG','ThaoTac'),
('dbo.NHATKYHETHONG','DoiTuong'),
('dbo.NHATKYHETHONG','ChiTiet')
) AS x(TenBang,TenCot) WHERE NOT EXISTS(SELECT 1 FROM sys.columns c WHERE c.object_id=OBJECT_ID(x.TenBang) AND c.name=x.TenCot)) THROW 50994,N'Cấu trúc CSDL chưa đủ cột bắt buộc.',1;

DECLARE @KiemTra TABLE (NoiDungKiemTra NVARCHAR(200), SoLoi INT);
INSERT INTO @KiemTra (NoiDungKiemTra, SoLoi)
SELECT N'Phân bổ nhu cầu vượt số lượng cần mua' AS NoiDungKiemTra, COUNT(*) AS SoLoi
FROM (
    SELECT p.MaNhuCau, p.MaNVL
    FROM VW_NHUCAUDATMUA p
    JOIN CHITIETNHUCAUMUA n ON n.MaNhuCau = p.MaNhuCau AND n.MaNVL = p.MaNVL
    GROUP BY p.MaNhuCau, p.MaNVL, n.SoLuongCanMua
    HAVING SUM(p.SoLuongPhanBo) > n.SoLuongCanMua
) a

UNION ALL
SELECT N'Phân bổ đơn mua vượt số lượng đặt mua', COUNT(*)
FROM (
    SELECT p.MaDonDatMua, p.MaNVL
    FROM VW_NHUCAUDATMUA p
    JOIN CHITIETDONDATMUA d ON d.MaDonDatMua = p.MaDonDatMua AND d.MaNVL = p.MaNVL
    GROUP BY p.MaDonDatMua, p.MaNVL, d.SoLuongDatMua
    HAVING SUM(p.SoLuongPhanBo) > d.SoLuongDatMua
) b

UNION ALL
SELECT N'Kết quả QC vượt số lượng giao', COUNT(*)
FROM (
    SELECT k.MaDotGiao, c.MaNVL
    FROM CHITIETKIEMTRACHATLUONG c
    JOIN KIEMTRACHATLUONG k ON k.MaKiemTra = c.MaKiemTra
    JOIN CHITIETGIAOHANG g ON g.MaDotGiao = k.MaDotGiao AND g.MaNVL = c.MaNVL
    GROUP BY k.MaDotGiao, c.MaNVL, g.SoLuongGiao
    HAVING SUM(c.SoLuongDat + c.SoLuongKhongDat) > g.SoLuongGiao
) c

UNION ALL
SELECT N'Nhập kho vượt số lượng QC đạt', COUNT(*)
FROM (
    SELECT p.MaKiemTra, p.MaNVL
    FROM CHITIETPHIEUNHAPKHO p
    JOIN CHITIETKIEMTRACHATLUONG k ON k.MaKiemTra = p.MaKiemTra AND k.MaNVL = p.MaNVL
    GROUP BY p.MaKiemTra, p.MaNVL, k.SoLuongDat
    HAVING SUM(p.SoLuongNhap) > k.SoLuongDat
) d

UNION ALL
SELECT N'Trả hàng vượt số lượng QC không đạt', COUNT(*)
FROM (
    SELECT p.MaKiemTra, p.MaNVL
    FROM CHITIETPHIEUTRAHANG p
    JOIN CHITIETKIEMTRACHATLUONG k ON k.MaKiemTra = p.MaKiemTra AND k.MaNVL = p.MaNVL
    GROUP BY p.MaKiemTra, p.MaNVL, k.SoLuongKhongDat
    HAVING SUM(p.SoLuongTra) > k.SoLuongKhongDat
) e

UNION ALL
SELECT N'Giao bù vượt số lượng đã trả', COUNT(*)
FROM (
    SELECT g.MaPhieuTra, g.MaKiemTra, g.MaNVL
    FROM VW_GIAOBUTHEOPHIEUTRA g
    JOIN CHITIETPHIEUTRAHANG t
      ON t.MaPhieuTra = g.MaPhieuTra
     AND t.MaKiemTra = g.MaKiemTra
     AND t.MaNVL = g.MaNVL
    GROUP BY g.MaPhieuTra, g.MaKiemTra, g.MaNVL, t.SoLuongTra
    HAVING SUM(g.SoLuongBu) > t.SoLuongTra
) f

UNION ALL
SELECT N'Phân bổ đối chiếu vượt số lượng nhập', COUNT(*)
FROM (
    SELECT d.MaPhieuNhap, d.MaKiemTra, d.MaNVL
    FROM VW_PHIEUNHAPDOICHIEU d
    JOIN CHITIETPHIEUNHAPKHO p
      ON p.MaPhieuNhap = d.MaPhieuNhap
     AND p.MaKiemTra = d.MaKiemTra
     AND p.MaNVL = d.MaNVL
    GROUP BY d.MaPhieuNhap, d.MaKiemTra, d.MaNVL, p.SoLuongNhap
    HAVING SUM(d.SoLuongDoiChieu) > p.SoLuongNhap
) g

UNION ALL
SELECT N'Hóa đơn sai tổng tiền', COUNT(*)
FROM HOADONNHACUNGCAP
WHERE TongThanhToan <> TienTruocThue + TienThue;

INSERT INTO @KiemTra (NoiDungKiemTra, SoLoi)
SELECT N'Thanh toán vượt giá trị hóa đơn', COUNT(*)
FROM (SELECT h.MaHoaDon FROM HOADONNHACUNGCAP h JOIN THANHTOANHOADON t ON t.MaHoaDon=h.MaHoaDon
      GROUP BY h.MaHoaDon,h.TongThanhToan HAVING SUM(t.SoTien)>h.TongThanhToan) x
UNION ALL
SELECT N'Hóa đơn trước ngày chốt', COUNT(*) FROM HOADONNHACUNGCAP h JOIN DOICHIEUCONGNO d ON d.MaDoiChieu=h.MaDoiChieu
WHERE d.NgayHoanTatChot IS NULL OR h.NgayHoaDon<d.NgayHoanTatChot
UNION ALL
SELECT N'Thanh toán trước ngày hóa đơn', COUNT(*) FROM THANHTOANHOADON t JOIN HOADONNHACUNGCAP h ON h.MaHoaDon=t.MaHoaDon
WHERE t.NgayThanhToan<h.NgayHoaDon
UNION ALL
SELECT N'Hạn thanh toán không đúng điều khoản', COUNT(*) FROM HOADONNHACUNGCAP h JOIN DOICHIEUCONGNO d ON d.MaDoiChieu=h.MaDoiChieu
WHERE h.HanThanhToan<>DATEADD(day,h.SoNgayThanhToan,d.NgayHoanTatChot);

INSERT INTO @KiemTra (NoiDungKiemTra, SoLoi)
SELECT N'Giá trị hóa đơn không bằng tổng dòng đối chiếu', COUNT(*)
FROM dbo.HOADONNHACUNGCAP h
OUTER APPLY (SELECT SUM(c.ThanhTienNCC) AS Tien FROM dbo.CHITIETDOICHIEUCONGNO c WHERE c.MaDoiChieu=h.MaDoiChieu) x
WHERE h.TienTruocThue<>ISNULL(x.Tien,0)
UNION ALL
SELECT N'Số lượng NCC không bằng số lượng phiếu nhập đã phân bổ',COUNT(*)
FROM dbo.CHITIETDOICHIEUCONGNO c
OUTER APPLY (SELECT SUM(d.SoLuongDoiChieu) AS SL FROM dbo.VW_PHIEUNHAPDOICHIEU d WHERE d.MaDongDoiChieu=c.MaDongDoiChieu) x
WHERE c.KetQuaDoiChieu=N'Khớp' AND c.SoLuongNCC<>ISNULL(x.SL,0)
UNION ALL
SELECT N'Lượng cần mua không đúng quy tắc làm tròn lên',COUNT(*)
FROM dbo.CHITIETNHUCAUMUA c
WHERE c.SoLuongCanMua <> CEILING(c.SoLuongTheoNhuCau - c.SoLuongDuSuDung)
UNION ALL
SELECT N'Lượng dư sử dụng của vật tư đếm nguyên có phần lẻ',COUNT(*)
FROM dbo.CHITIETNHUCAUMUA c JOIN dbo.NGUYENVATLIEU v ON v.MaNVL=c.MaNVL
WHERE v.DonViTinh IN (N'Bộ',N'Can',N'Chai',N'Chiếc',N'Cuộn',N'Cái',N'Cặp',N'Gói',N'Hộp',N'PCS',N'Thanh',N'Túi',N'Tấm',N'Tờ')
AND c.SoLuongDuSuDung <> FLOOR(c.SoLuongDuSuDung);

INSERT INTO @KiemTra (NoiDungKiemTra, SoLoi)
SELECT N'Ràng buộc danh mục bị tắt hoặc chưa được kiểm chứng', COUNT(*)
FROM sys.check_constraints
WHERE parent_object_id IN (OBJECT_ID('dbo.NHACUNGCAP'), OBJECT_ID('dbo.KHACHHANG'),
                           OBJECT_ID('dbo.NGUYENVATLIEU'), OBJECT_ID('dbo.NHANVIEN'))
AND (is_disabled = 1 OR is_not_trusted = 1);

-- Không xuất danh sách kiểm thử; chỉ dừng cài đặt nếu dữ liệu không hợp lệ.
IF EXISTS (SELECT 1 FROM @KiemTra WHERE SoLoi<>0)
    THROW 50995, N'Dữ liệu mẫu vi phạm ràng buộc, hủy cài đặt.', 1;

IF (SELECT COUNT(*) FROM sys.tables WHERE is_ms_shipped=0) <> 34
    THROW 50996, N'Số bảng không đúng thiết kế FIX6.', 1;
IF (SELECT COUNT(*) FROM sys.views WHERE is_ms_shipped=0) <> 3
    THROW 50996, N'Số view không đúng thiết kế.', 1;
IF (SELECT COUNT(*) FROM sys.triggers WHERE parent_class=1 AND is_ms_shipped=0 AND is_disabled=0) <> 38
    THROW 50997, N'Số trigger nghiệp vụ không đúng thiết kế FIX6.', 1;

-- Kiểm tra danh mục khách hàng mẫu trước khi xác nhận cài đặt.
IF (SELECT COUNT(*) FROM dbo.KHACHHANG) <> 20
    OR EXISTS (
        SELECT 1 FROM dbo.KHACHHANG
        WHERE NULLIF(LTRIM(RTRIM(NguoiLienHe)), N'') IS NULL
           OR NULLIF(LTRIM(RTRIM(DienThoai)), '') IS NULL
           OR NULLIF(LTRIM(RTRIM(Email)), '') IS NULL
           OR NULLIF(LTRIM(RTRIM(DiaChi)), N'') IS NULL
    )
    THROW 50998, N'Danh mục khách hàng mẫu phải có đủ 20 khách hàng và thông tin liên hệ.', 1;

    COMMIT TRANSACTION;

    SELECT DB_NAME() AS TenCSDL, 34 AS SoBang, 3 AS SoView, 38 AS SoTrigger,
           (SELECT COUNT(*) FROM dbo.KHACHHANG) AS SoKhachHang, N'Cài đặt thành công' AS KetQua;
    PRINT N'HOLLY WOOD FIX6: CAI DAT THANH CONG.';
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO

-- Khôi phục chế độ thực thi của cửa sổ SSMS nếu đã dừng ở bước kiểm tra.
SET NOEXEC OFF;
GO
