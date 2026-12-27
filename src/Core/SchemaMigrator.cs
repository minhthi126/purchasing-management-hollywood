using System;
using System.Data.SqlClient;
using System.IO;
using System.Reflection;
using System.Text.RegularExpressions;

namespace QuanLyMuaHangHollyWoodFurniture.Core
{
    /// <summary>
    /// Kiểm tra cấu trúc database hiện có với phiên bản ứng dụng.
    /// Không tự thay đổi cơ sở dữ liệu.
    /// </summary>
    public static class SchemaMigrator
    {

        public static bool IsCurrent()
        {
            using (var c = new SqlConnection(Db.ConnectionString))
            {
                c.Open();
                return IsCurrent(c);
            }
        }



        private static bool IsCurrent(SqlConnection c, SqlTransaction tx = null)
        {
            const string sql = @"
SELECT CASE WHEN
    (SELECT COUNT(*) FROM sys.tables WHERE is_ms_shipped=0 AND name<>'sysdiagrams')=34
AND (SELECT COUNT(*) FROM sys.columns c JOIN sys.tables t ON c.object_id=t.object_id WHERE t.is_ms_shipped=0 AND t.name<>'sysdiagrams')=210
AND NOT EXISTS (SELECT 1 FROM (VALUES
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
AND OBJECT_ID('KHACHHANG','U') IS NOT NULL
AND COL_LENGTH('dbo.CHITIETDONDATMUA','MaNhuCau') IS NOT NULL
AND COL_LENGTH('dbo.CHITIETGIAOHANG','MaPhieuTra') IS NOT NULL
AND COL_LENGTH('dbo.CHITIETGIAOHANG','MaKiemTra') IS NOT NULL
AND COL_LENGTH('dbo.CHITIETGIAOHANG','SoLuongBu') IS NOT NULL
AND COL_LENGTH('dbo.CHITIETPHIEUNHAPKHO','MaDongDoiChieu') IS NOT NULL
AND OBJECT_ID('dbo.VW_NHUCAUDATMUA','V') IS NOT NULL
AND OBJECT_ID('dbo.VW_GIAOBUTHEOPHIEUTRA','V') IS NOT NULL
AND OBJECT_ID('dbo.VW_PHIEUNHAPDOICHIEU','V') IS NOT NULL
AND OBJECT_ID('THANHTOANHOADON','U') IS NOT NULL
AND OBJECT_ID('NHATKYHETHONG','U') IS NOT NULL
AND COL_LENGTH('dbo.TAIKHOAN','BatBuocDoiMatKhau') IS NOT NULL
AND OBJECT_ID('dbo.TR_BAOGIANHACUNGCAP_KiemTraHieuLuc','TR') IS NOT NULL
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('NHACUNGCAP') AND name='SoNgayThanhToanMacDinh')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('NGUYENVATLIEU') AND name='NhomVatTu')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('NGUYENVATLIEU') AND name='YeuCauXacNhanMau')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('DONHANGKHACH') AND name='MaKH')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('HOADONNHACUNGCAP') AND name='SoNgayThanhToan')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('HOADONNHACUNGCAP') AND name='HanThanhToan')
AND OBJECT_ID('TR_NHUCAUDINHMUC_KiemTra','TR') IS NOT NULL
AND OBJECT_ID('TR_CHITIETDONDATMUA_PhanBo','TR') IS NOT NULL
AND OBJECT_ID('TR_DONDATMUA_KiemTraTrinh','TR') IS NOT NULL
AND OBJECT_ID('TR_LICHSUPHEDUYETDONMUA_KiemTra','TR') IS NOT NULL
AND OBJECT_ID('TR_DONDATMUA_KiemTraGuiNCC','TR') IS NOT NULL
AND OBJECT_ID('TR_DOTGIAOHANG_KiemTra','TR') IS NOT NULL
AND OBJECT_ID('TR_CHITIETGIAOHANG_KiemTra','TR') IS NOT NULL
AND OBJECT_ID('TR_CHITIETKIEMTRACHATLUONG_KiemTra','TR') IS NOT NULL
AND OBJECT_ID('TR_CHITIETPHIEUNHAPKHO_KiemTra','TR') IS NOT NULL
AND OBJECT_ID('TR_CHITIETPHIEUTRAHANG_KiemTra','TR') IS NOT NULL
AND OBJECT_ID('TR_CHITIETGIAOHANG_GiaoBu','TR') IS NOT NULL
AND OBJECT_ID('TR_DOICHIEUCONGNO_KiemTraKy','TR') IS NOT NULL
AND OBJECT_ID('TR_CHITIETPHIEUNHAPKHO_DoiChieu','TR') IS NOT NULL
AND OBJECT_ID('TR_DOICHIEUCONGNO_KiemTraChot','TR') IS NOT NULL
AND OBJECT_ID('TR_HOADONNHACUNGCAP_KiemTraNghiepVu','TR') IS NOT NULL
AND OBJECT_ID('TR_THANHTOANHOADON_KiemTra','TR') IS NOT NULL
AND OBJECT_ID('TR_DINHMUCNGUYENVATLIEU_KiemTraTrangThai','TR') IS NOT NULL
AND EXISTS(SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID('DINHMUCNGUYENVATLIEU') AND name='UX_DINHMUCNGUYENVATLIEU_DangApDung')
AND EXISTS(SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID('HOADONNHACUNGCAP') AND name='UX_HOADONNHACUNGCAP_DoiChieu')
AND EXISTS(SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID('DONHANGKHACH') AND name='IX_DONHANGKHACH_MaKH')
AND EXISTS(SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID('THANHTOANHOADON') AND name='IX_THANHTOANHOADON_MaHoaDon')
AND EXISTS(SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID('NHATKYHETHONG') AND name='IX_NHATKYHETHONG_ThoiGian')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.NHACUNGCAP') AND name='MaNCC')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.NHACUNGCAP') AND name='TenNCC')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.NHACUNGCAP') AND name='MaSoThue')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.NHACUNGCAP') AND name='DiaChi')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.NHACUNGCAP') AND name='DienThoai')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.NHACUNGCAP') AND name='Email')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.NHACUNGCAP') AND name='SoNgayThanhToanMacDinh')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.NHACUNGCAP') AND name='TrangThai')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.NGUYENVATLIEU') AND name='MaNVL')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.NGUYENVATLIEU') AND name='TenNVL')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.NGUYENVATLIEU') AND name='QuyCach')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.NGUYENVATLIEU') AND name='DonViTinh')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.NGUYENVATLIEU') AND name='NhomVatTu')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.NGUYENVATLIEU') AND name='YeuCauXacNhanMau')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.NGUYENVATLIEU') AND name='TrangThai')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.NGUYENVATLIEU') AND name='GhiChu')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.SANPHAM') AND name='MaSP')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.SANPHAM') AND name='TenSP')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.SANPHAM') AND name='QuyCach')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.SANPHAM') AND name='DonViTinh')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.NHANVIEN') AND name='MaNV')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.NHANVIEN') AND name='HoTen')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.NHANVIEN') AND name='BoPhan')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.NHANVIEN') AND name='ChucVu')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.NHANVIEN') AND name='Email')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.NHANVIEN') AND name='TrangThai')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.KHACHHANG') AND name='MaKH')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.KHACHHANG') AND name='TenKH')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.KHACHHANG') AND name='NguoiLienHe')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.KHACHHANG') AND name='DienThoai')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.KHACHHANG') AND name='Email')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.KHACHHANG') AND name='DiaChi')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.KHACHHANG') AND name='TrangThai')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.DONHANGKHACH') AND name='MaDHK')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.DONHANGKHACH') AND name='NgayTiepNhan')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.DONHANGKHACH') AND name='NgayGiaoYeuCau')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.DONHANGKHACH') AND name='GhiChu')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.DONHANGKHACH') AND name='MaKH')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.DINHMUCNGUYENVATLIEU') AND name='MaDinhMuc')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.DINHMUCNGUYENVATLIEU') AND name='PhienBan')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.DINHMUCNGUYENVATLIEU') AND name='NgayLap')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.DINHMUCNGUYENVATLIEU') AND name='TrangThai')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.DINHMUCNGUYENVATLIEU') AND name='GhiChu')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.DINHMUCNGUYENVATLIEU') AND name='MaSP')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.NHUCAUMUA') AND name='MaNhuCau')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.NHUCAUMUA') AND name='NgayLap')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.NHUCAUMUA') AND name='TrangThai')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.NHUCAUMUA') AND name='GhiChu')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.NHUCAUMUA') AND name='MaDHK')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.NHUCAUMUA') AND name='MaNV')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.CHITIETDONHANGKHACH') AND name='MaDHK')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.CHITIETDONHANGKHACH') AND name='MaSP')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.CHITIETDONHANGKHACH') AND name='SoLuongDat')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.CHITIETDINHMUC') AND name='MaDinhMuc')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.CHITIETDINHMUC') AND name='MaNVL')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.CHITIETDINHMUC') AND name='SoLuongSuDung')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.NHUCAUDINHMUC') AND name='MaNhuCau')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.NHUCAUDINHMUC') AND name='MaDinhMuc')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.CHITIETNHUCAUMUA') AND name='MaNhuCau')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.CHITIETNHUCAUMUA') AND name='MaNVL')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.CHITIETNHUCAUMUA') AND name='SoLuongTheoNhuCau')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.CHITIETNHUCAUMUA') AND name='SoLuongDuSuDung')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.CHITIETNHUCAUMUA') AND name='SoLuongCanMua')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.YEUCAUMAU') AND name='MaYeuCauMau')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.YEUCAUMAU') AND name='NgayYeuCau')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.YEUCAUMAU') AND name='YeuCauMau')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.YEUCAUMAU') AND name='TrangThai')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.YEUCAUMAU') AND name='MaNCC')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.YEUCAUMAU') AND name='MaNVL')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.YEUCAUMAU') AND name='MaNV')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.MAUNGUYENVATLIEU') AND name='MaMau')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.MAUNGUYENVATLIEU') AND name='LanGuiMau')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.MAUNGUYENVATLIEU') AND name='NgayNhanMau')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.MAUNGUYENVATLIEU') AND name='NgayXacNhan')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.MAUNGUYENVATLIEU') AND name='KetQuaXacNhan')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.MAUNGUYENVATLIEU') AND name='NoiDungPhanHoi')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.MAUNGUYENVATLIEU') AND name='MaYeuCauMau')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.MAUNGUYENVATLIEU') AND name='MaNV')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.BAOGIANHACUNGCAP') AND name='MaGiaMua')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.BAOGIANHACUNGCAP') AND name='DonGia')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.BAOGIANHACUNGCAP') AND name='NgayApDung')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.BAOGIANHACUNGCAP') AND name='NgayKetThuc')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.BAOGIANHACUNGCAP') AND name='GhiChu')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.BAOGIANHACUNGCAP') AND name='MaNCC')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.BAOGIANHACUNGCAP') AND name='MaNVL')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.HOPDONGMUA') AND name='MaHopDong')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.HOPDONGMUA') AND name='SoHopDong')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.HOPDONGMUA') AND name='LoaiHopDong')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.HOPDONGMUA') AND name='NgayKy')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.HOPDONGMUA') AND name='NgayHieuLuc')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.HOPDONGMUA') AND name='NgayHetHan')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.HOPDONGMUA') AND name='DieuKhoanGiaoHang')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.HOPDONGMUA') AND name='SoNgayThanhToan')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.HOPDONGMUA') AND name='MaNCC')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.DONDATMUA') AND name='MaDonDatMua')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.DONDATMUA') AND name='NgayLap')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.DONDATMUA') AND name='NgayGiaoYeuCau')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.DONDATMUA') AND name='LanTrinh')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.DONDATMUA') AND name='NgayGuiNCC')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.DONDATMUA') AND name='TrangThai')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.DONDATMUA') AND name='GhiChu')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.DONDATMUA') AND name='MaHopDong')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.DONDATMUA') AND name='MaNV')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.CHITIETDONDATMUA') AND name='MaDonDatMua')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.CHITIETDONDATMUA') AND name='MaNVL')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.CHITIETDONDATMUA') AND name='SoLuongDatMua')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.CHITIETDONDATMUA') AND name='DonGiaDatMua')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.VW_NHUCAUDATMUA') AND name='MaDonDatMua')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.VW_NHUCAUDATMUA') AND name='MaNhuCau')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.VW_NHUCAUDATMUA') AND name='MaNVL')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.VW_NHUCAUDATMUA') AND name='SoLuongPhanBo')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.LICHSUPHEDUYETDONMUA') AND name='MaLanDuyet')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.LICHSUPHEDUYETDONMUA') AND name='LanTrinh')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.LICHSUPHEDUYETDONMUA') AND name='CapDuyet')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.LICHSUPHEDUYETDONMUA') AND name='ThoiDiemXuLy')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.LICHSUPHEDUYETDONMUA') AND name='KetQua')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.LICHSUPHEDUYETDONMUA') AND name='LyDo')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.LICHSUPHEDUYETDONMUA') AND name='MaDonDatMua')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.LICHSUPHEDUYETDONMUA') AND name='MaNV')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.DOTGIAOHANG') AND name='MaDotGiao')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.DOTGIAOHANG') AND name='NgayGiao')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.DOTGIAOHANG') AND name='SoPhieuGiaoHang')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.DOTGIAOHANG') AND name='GhiChu')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.DOTGIAOHANG') AND name='MaDonDatMua')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.CHITIETGIAOHANG') AND name='MaDotGiao')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.CHITIETGIAOHANG') AND name='MaNVL')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.CHITIETGIAOHANG') AND name='SoLuongGiao')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.KIEMTRACHATLUONG') AND name='MaKiemTra')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.KIEMTRACHATLUONG') AND name='NgayKiemTra')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.KIEMTRACHATLUONG') AND name='SoPhieuKhongDat')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.KIEMTRACHATLUONG') AND name='GhiChu')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.KIEMTRACHATLUONG') AND name='MaDotGiao')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.KIEMTRACHATLUONG') AND name='MaNV')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.CHITIETKIEMTRACHATLUONG') AND name='MaKiemTra')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.CHITIETKIEMTRACHATLUONG') AND name='MaNVL')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.CHITIETKIEMTRACHATLUONG') AND name='SoLuongDat')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.CHITIETKIEMTRACHATLUONG') AND name='SoLuongKhongDat')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.CHITIETKIEMTRACHATLUONG') AND name='LyDoKhongDat')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.PHIEUNHAPKHO') AND name='MaPhieuNhap')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.PHIEUNHAPKHO') AND name='NgayNhap')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.PHIEUNHAPKHO') AND name='GhiChu')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.PHIEUNHAPKHO') AND name='MaNV')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.CHITIETPHIEUNHAPKHO') AND name='MaPhieuNhap')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.CHITIETPHIEUNHAPKHO') AND name='MaKiemTra')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.CHITIETPHIEUNHAPKHO') AND name='MaNVL')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.CHITIETPHIEUNHAPKHO') AND name='SoLuongNhap')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.PHIEUTRAHANG') AND name='MaPhieuTra')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.PHIEUTRAHANG') AND name='NgayTra')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.PHIEUTRAHANG') AND name='LyDoTra')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.PHIEUTRAHANG') AND name='GhiChu')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.PHIEUTRAHANG') AND name='MaNV')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.CHITIETPHIEUTRAHANG') AND name='MaPhieuTra')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.CHITIETPHIEUTRAHANG') AND name='MaKiemTra')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.CHITIETPHIEUTRAHANG') AND name='MaNVL')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.CHITIETPHIEUTRAHANG') AND name='SoLuongTra')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.CHITIETPHIEUTRAHANG') AND name='PhuongAnKhacPhuc')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.VW_GIAOBUTHEOPHIEUTRA') AND name='MaDotGiao')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.VW_GIAOBUTHEOPHIEUTRA') AND name='MaNVL')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.VW_GIAOBUTHEOPHIEUTRA') AND name='MaPhieuTra')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.VW_GIAOBUTHEOPHIEUTRA') AND name='MaKiemTra')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.VW_GIAOBUTHEOPHIEUTRA') AND name='SoLuongBu')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.DOICHIEUCONGNO') AND name='MaDoiChieu')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.DOICHIEUCONGNO') AND name='TuNgay')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.DOICHIEUCONGNO') AND name='DenNgay')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.DOICHIEUCONGNO') AND name='NgayThuMuaXacNhan')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.DOICHIEUCONGNO') AND name='NgayHoanTatChot')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.DOICHIEUCONGNO') AND name='TrangThai')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.DOICHIEUCONGNO') AND name='GhiChu')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.DOICHIEUCONGNO') AND name='MaNCC')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.DOICHIEUCONGNO') AND name='MaNVLap')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.DOICHIEUCONGNO') AND name='MaNVRaSoat')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.CHITIETDOICHIEUCONGNO') AND name='MaDongDoiChieu')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.CHITIETDOICHIEUCONGNO') AND name='SoDonDatMuaNCC')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.CHITIETDOICHIEUCONGNO') AND name='MaHangNCC')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.CHITIETDOICHIEUCONGNO') AND name='DienGiaiNCC')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.CHITIETDOICHIEUCONGNO') AND name='SoLuongNCC')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.CHITIETDOICHIEUCONGNO') AND name='DonGiaNCC')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.CHITIETDOICHIEUCONGNO') AND name='ThanhTienNCC')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.CHITIETDOICHIEUCONGNO') AND name='KetQuaDoiChieu')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.CHITIETDOICHIEUCONGNO') AND name='NoiDungXuLy')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.CHITIETDOICHIEUCONGNO') AND name='MaDoiChieu')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.VW_PHIEUNHAPDOICHIEU') AND name='MaDongDoiChieu')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.VW_PHIEUNHAPDOICHIEU') AND name='MaPhieuNhap')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.VW_PHIEUNHAPDOICHIEU') AND name='MaKiemTra')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.VW_PHIEUNHAPDOICHIEU') AND name='MaNVL')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.VW_PHIEUNHAPDOICHIEU') AND name='SoLuongDoiChieu')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.HOADONNHACUNGCAP') AND name='MaHoaDon')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.HOADONNHACUNGCAP') AND name='SoHoaDon')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.HOADONNHACUNGCAP') AND name='KyHieu')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.HOADONNHACUNGCAP') AND name='NgayHoaDon')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.HOADONNHACUNGCAP') AND name='TienTruocThue')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.HOADONNHACUNGCAP') AND name='TienThue')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.HOADONNHACUNGCAP') AND name='TongThanhToan')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.HOADONNHACUNGCAP') AND name='SoNgayThanhToan')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.HOADONNHACUNGCAP') AND name='HanThanhToan')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.HOADONNHACUNGCAP') AND name='MaDoiChieu')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.THANHTOANHOADON') AND name='MaThanhToan')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.THANHTOANHOADON') AND name='MaHoaDon')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.THANHTOANHOADON') AND name='NgayThanhToan')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.THANHTOANHOADON') AND name='SoTien')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.THANHTOANHOADON') AND name='HinhThuc')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.THANHTOANHOADON') AND name='SoChungTu')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.THANHTOANHOADON') AND name='GhiChu')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.THANHTOANHOADON') AND name='MaNV')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.VAITRO') AND name='MaVaiTro')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.VAITRO') AND name='TenVaiTro')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.VAITRO') AND name='MoTa')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.TAIKHOAN') AND name='TenDangNhap')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.TAIKHOAN') AND name='MatKhau')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.TAIKHOAN') AND name='TrangThai')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.TAIKHOAN') AND name='MaNV')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.TAIKHOAN') AND name='MaVaiTro')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.NHATKYHETHONG') AND name='MaNhatKy')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.NHATKYHETHONG') AND name='ThoiGian')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.NHATKYHETHONG') AND name='NguoiDung')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.NHATKYHETHONG') AND name='ThaoTac')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.NHATKYHETHONG') AND name='DoiTuong')
AND EXISTS(SELECT 1 FROM sys.columns WHERE object_id=OBJECT_ID('dbo.NHATKYHETHONG') AND name='ChiTiet')
AND EXISTS(SELECT 1 FROM sys.triggers WHERE object_id=OBJECT_ID('dbo.TR_CHITIETDOICHIEUCONGNO_Khoa') AND is_disabled=0)
AND EXISTS(SELECT 1 FROM sys.triggers WHERE object_id=OBJECT_ID('dbo.TR_CHITIETPHIEUNHAPKHO_KhoaDoiChieu') AND is_disabled=0)
AND EXISTS(SELECT 1 FROM sys.triggers WHERE object_id=OBJECT_ID('dbo.TR_DOICHIEUCONGNO_Khoa') AND is_disabled=0)
THEN 1 ELSE 0 END";
            using (var cmd = new SqlCommand(sql, c, tx))
                return Convert.ToInt32(cmd.ExecuteScalar()) == 1;
        }


    }
}
