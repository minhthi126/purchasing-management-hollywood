using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace QuanLyMuaHangHollyWoodFurniture.Core
{
    /// <summary>
    /// Smoke-test chỉ biên dịch truy vấn (TOP 0), không thay đổi dữ liệu.
    /// Mục tiêu: phát hiện sớm bảng/cột/join sai trước khi người dùng vào hệ thống.
    /// </summary>
    public static class SystemHealthCheck
    {
        public static void VerifyDatabaseContract()
        {
            using (var c = new SqlConnection(Db.ConnectionString))
            {
                c.Open();
                VerifyDatabaseContract(c, null);
            }
        }

        internal static void VerifyDatabaseContract(SqlConnection c, SqlTransaction tx)
        {
            using (var schema = new SqlCommand("SELECT COUNT(*) FROM sys.triggers WHERE name LIKE 'TR[_]FIX5[_]Nguyen[_]%' AND is_disabled=0 AND parent_class=1", c, tx))
            {
                if (Convert.ToInt32(schema.ExecuteScalar()) != 9)
                    throw new InvalidOperationException("Thiếu ràng buộc số lượng. Kiểm tra file Database/QuanLyMuaHangHollyWood_FIX6_34Bang.sql; không chạy cài mới trên CSDL đang có dữ liệu.");
            }
            var checks = new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>("Khách hàng / đơn hàng khách",
                    @"SELECT TOP 0 d.MaDHK,k.TenKH,d.NgayTiepNhan,d.NgayGiaoYeuCau,c.MaSP,c.SoLuongDat
                      FROM DONHANGKHACH d
                      JOIN KHACHHANG k ON k.MaKH=d.MaKH
                      LEFT JOIN CHITIETDONHANGKHACH c ON c.MaDHK=d.MaDHK"),

                new KeyValuePair<string, string>("Sản phẩm / BOM / nhu cầu",
                    @"SELECT TOP 0 s.MaSP,b.MaDinhMuc,b.PhienBan,ct.MaNVL,ct.SoLuongSuDung,n.MaNhuCau,cn.SoLuongCanMua
                      FROM SANPHAM s
                      LEFT JOIN DINHMUCNGUYENVATLIEU b ON b.MaSP=s.MaSP
                      LEFT JOIN CHITIETDINHMUC ct ON ct.MaDinhMuc=b.MaDinhMuc
                      LEFT JOIN NHUCAUMUA n ON n.MaDHK IS NOT NULL
                      LEFT JOIN CHITIETNHUCAUMUA cn ON cn.MaNhuCau=n.MaNhuCau AND cn.MaNVL=ct.MaNVL"),

                new KeyValuePair<string, string>("Nhà cung cấp / nguyên vật liệu / báo giá / hợp đồng",
                    @"SELECT TOP 0 n.MaNCC,n.SoNgayThanhToanMacDinh,v.MaNVL,v.NhomVatTu,v.YeuCauXacNhanMau,
                             g.MaGiaMua,g.DonGia,h.MaHopDong,h.SoNgayThanhToan
                      FROM NHACUNGCAP n
                      LEFT JOIN BAOGIANHACUNGCAP g ON g.MaNCC=n.MaNCC
                      LEFT JOIN NGUYENVATLIEU v ON v.MaNVL=g.MaNVL
                      LEFT JOIN HOPDONGMUA h ON h.MaNCC=n.MaNCC"),

                new KeyValuePair<string, string>("Mẫu & xác nhận",
                    @"SELECT TOP 0 y.MaYeuCauMau,y.MaNCC,y.MaNVL,m.MaMau,m.LanGuiMau,m.NgayNhanMau,m.NgayXacNhan,m.KetQuaXacNhan
                      FROM YEUCAUMAU y
                      LEFT JOIN MAUNGUYENVATLIEU m ON m.MaYeuCauMau=y.MaYeuCauMau"),

                new KeyValuePair<string, string>("Đơn đặt mua / phân bổ / phê duyệt",
                    @"SELECT TOP 0 d.MaDonDatMua,d.LanTrinh,d.NgayGuiNCC,c.MaNVL,c.SoLuongDatMua,c.DonGiaDatMua,
                             p.MaNhuCau,p.SoLuongPhanBo,x.CapDuyet,x.KetQua
                      FROM DONDATMUA d
                      LEFT JOIN CHITIETDONDATMUA c ON c.MaDonDatMua=d.MaDonDatMua
                      LEFT JOIN VW_NHUCAUDATMUA p ON p.MaDonDatMua=c.MaDonDatMua AND p.MaNVL=c.MaNVL
                      LEFT JOIN LICHSUPHEDUYETDONMUA x ON x.MaDonDatMua=d.MaDonDatMua"),

                new KeyValuePair<string, string>("Giao hàng / QC",
                    @"SELECT TOP 0 dg.MaDotGiao,dg.MaDonDatMua,cg.MaNVL,cg.SoLuongGiao,
                             kt.MaKiemTra,ck.SoLuongDat,ck.SoLuongKhongDat
                      FROM DOTGIAOHANG dg
                      LEFT JOIN CHITIETGIAOHANG cg ON cg.MaDotGiao=dg.MaDotGiao
                      LEFT JOIN KIEMTRACHATLUONG kt ON kt.MaDotGiao=dg.MaDotGiao
                      LEFT JOIN CHITIETKIEMTRACHATLUONG ck ON ck.MaKiemTra=kt.MaKiemTra AND ck.MaNVL=cg.MaNVL"),

                new KeyValuePair<string, string>("Nhập kho / trả hàng / giao bù",
                    @"SELECT TOP 0 pn.MaPhieuNhap,cn.MaKiemTra,cn.MaNVL,cn.SoLuongNhap,
                             pt.MaPhieuTra,ct.SoLuongTra,gb.MaDotGiao,gb.SoLuongBu
                      FROM PHIEUNHAPKHO pn
                      LEFT JOIN CHITIETPHIEUNHAPKHO cn ON cn.MaPhieuNhap=pn.MaPhieuNhap
                      LEFT JOIN CHITIETPHIEUTRAHANG ct ON ct.MaKiemTra=cn.MaKiemTra AND ct.MaNVL=cn.MaNVL
                      LEFT JOIN PHIEUTRAHANG pt ON pt.MaPhieuTra=ct.MaPhieuTra
                      LEFT JOIN VW_GIAOBUTHEOPHIEUTRA gb ON gb.MaPhieuTra=ct.MaPhieuTra AND gb.MaKiemTra=ct.MaKiemTra AND gb.MaNVL=ct.MaNVL"),

                new KeyValuePair<string, string>("Đối chiếu công nợ",
                    @"SELECT TOP 0 d.MaDoiChieu,d.MaNCC,c.MaDongDoiChieu,c.SoLuongNCC,c.DonGiaNCC,
                             dp.MaPhieuNhap,dp.MaKiemTra,dp.MaNVL,pn.SoLuongNhap,kt.MaDotGiao,dg.MaDonDatMua
                      FROM DOICHIEUCONGNO d
                      LEFT JOIN CHITIETDOICHIEUCONGNO c ON c.MaDoiChieu=d.MaDoiChieu
                      LEFT JOIN VW_PHIEUNHAPDOICHIEU dp ON dp.MaDongDoiChieu=c.MaDongDoiChieu
                      LEFT JOIN CHITIETPHIEUNHAPKHO pn ON pn.MaPhieuNhap=dp.MaPhieuNhap AND pn.MaKiemTra=dp.MaKiemTra AND pn.MaNVL=dp.MaNVL
                      LEFT JOIN KIEMTRACHATLUONG kt ON kt.MaKiemTra=dp.MaKiemTra
                      LEFT JOIN DOTGIAOHANG dg ON dg.MaDotGiao=kt.MaDotGiao"),

                new KeyValuePair<string, string>("Hóa đơn / thanh toán",
                    @"SELECT TOP 0 h.MaHoaDon,h.MaDoiChieu,h.SoNgayThanhToan,h.HanThanhToan,h.TongThanhToan,
                             t.MaThanhToan,t.NgayThanhToan,t.SoTien,t.HinhThuc,t.SoChungTu
                      FROM HOADONNHACUNGCAP h
                      LEFT JOIN THANHTOANHOADON t ON t.MaHoaDon=h.MaHoaDon"),

                new KeyValuePair<string, string>("Báo cáo - Tiến độ đáp ứng đơn khách", @"
SELECT TOP 0 d.MaDHK,k.TenKH AS KhachHang,d.NgayGiaoYeuCau AS HanCan,v.TenNVL AS VatTu,v.DonViTinh,
       c.SoLuongCanMua AS NhuCau,
       ISNULL(p.DaDat,0) AS DaDat,
       CASE WHEN ISNULL(r.DaNhap,0)>c.SoLuongCanMua THEN c.SoLuongCanMua ELSE ISNULL(r.DaNhap,0) END AS DaNhap,
       CASE WHEN c.SoLuongCanMua-ISNULL(r.DaNhap,0)>0 THEN c.SoLuongCanMua-ISNULL(r.DaNhap,0) ELSE 0 END AS ConThieu,
       CAST(CASE WHEN c.SoLuongCanMua=0 THEN 100 ELSE 100.0*(CASE WHEN ISNULL(r.DaNhap,0)>c.SoLuongCanMua THEN c.SoLuongCanMua ELSE ISNULL(r.DaNhap,0) END)/c.SoLuongCanMua END AS DECIMAL(6,2)) AS TienDoPhanTram
FROM NHUCAUMUA n
JOIN DONHANGKHACH d ON d.MaDHK=n.MaDHK JOIN KHACHHANG k ON k.MaKH=d.MaKH
JOIN CHITIETNHUCAUMUA c ON c.MaNhuCau=n.MaNhuCau JOIN NGUYENVATLIEU v ON v.MaNVL=c.MaNVL
OUTER APPLY(SELECT SUM(p0.SoLuongPhanBo) DaDat FROM VW_NHUCAUDATMUA p0 JOIN DONDATMUA po0 ON po0.MaDonDatMua=p0.MaDonDatMua AND po0.NgayGuiNCC IS NOT NULL WHERE p0.MaNhuCau=n.MaNhuCau AND p0.MaNVL=c.MaNVL) p
OUTER APPLY(
    SELECT SUM(CASE WHEN ISNULL(z.DaNhapPO,0)<=ISNULL(prev.DaPhanBoTruoc,0) THEN 0
                    WHEN ISNULL(z.DaNhapPO,0)-ISNULL(prev.DaPhanBoTruoc,0)>=pb.SoLuongPhanBo THEN pb.SoLuongPhanBo
                    ELSE ISNULL(z.DaNhapPO,0)-ISNULL(prev.DaPhanBoTruoc,0) END) DaNhap
    FROM VW_NHUCAUDATMUA pb
    JOIN CHITIETDONDATMUA dd ON dd.MaDonDatMua=pb.MaDonDatMua AND dd.MaNVL=pb.MaNVL
    OUTER APPLY(SELECT SUM(x.SoLuongNhap) DaNhapPO FROM DOTGIAOHANG dg JOIN KIEMTRACHATLUONG q ON q.MaDotGiao=dg.MaDotGiao JOIN CHITIETPHIEUNHAPKHO x ON x.MaKiemTra=q.MaKiemTra AND x.MaNVL=pb.MaNVL WHERE dg.MaDonDatMua=pb.MaDonDatMua) z
    OUTER APPLY(SELECT SUM(p2.SoLuongPhanBo) DaPhanBoTruoc FROM VW_NHUCAUDATMUA p2 JOIN NHUCAUMUA n2 ON n2.MaNhuCau=p2.MaNhuCau
        WHERE p2.MaDonDatMua=pb.MaDonDatMua AND p2.MaNVL=pb.MaNVL AND (n2.NgayLap<n.NgayLap OR (n2.NgayLap=n.NgayLap AND p2.MaNhuCau<pb.MaNhuCau))) prev
    WHERE pb.MaNhuCau=n.MaNhuCau AND pb.MaNVL=c.MaNVL
) r
WHERE d.NgayTiepNhan BETWEEN @from AND @to ORDER BY d.NgayGiaoYeuCau,d.MaDHK,v.TenNVL"),

                new KeyValuePair<string, string>("Báo cáo - Theo dõi xác nhận mẫu", @"
SELECT TOP 0 y.MaYeuCauMau,n.TenNCC,v.TenNVL AS VatTu,y.NgayYeuCau,y.TrangThai,
       COUNT(m.MaMau) AS LuotXuLy,MAX(m.NgayNhanMau) AS NgayNhanMauGanNhat,MAX(m.NgayXacNhan) AS NgayXacNhanGanNhat,
       latest.KetQuaXacNhan,
       DATEDIFF(day,y.NgayYeuCau,CASE WHEN y.TrangThai=N'Đã xác nhận' THEN ISNULL(MAX(m.NgayXacNhan),CAST(GETDATE() AS date)) ELSE CAST(GETDATE() AS date) END) AS SoNgayCho
FROM YEUCAUMAU y JOIN NHACUNGCAP n ON n.MaNCC=y.MaNCC JOIN NGUYENVATLIEU v ON v.MaNVL=y.MaNVL
LEFT JOIN MAUNGUYENVATLIEU m ON m.MaYeuCauMau=y.MaYeuCauMau
OUTER APPLY(SELECT TOP 1 z.KetQuaXacNhan FROM MAUNGUYENVATLIEU z WHERE z.MaYeuCauMau=y.MaYeuCauMau ORDER BY z.LanGuiMau DESC) latest
WHERE y.NgayYeuCau BETWEEN @from AND @to
GROUP BY y.MaYeuCauMau,n.TenNCC,v.TenNVL,y.NgayYeuCau,y.TrangThai,latest.KetQuaXacNhan ORDER BY y.NgayYeuCau DESC"),

                new KeyValuePair<string, string>("Báo cáo - Giao hàng – QC – hàng bù", @"
SELECT TOP 0 d.MaDonDatMua,n.TenNCC,v.TenNVL AS VatTu,v.DonViTinh,d.NgayGiaoYeuCau AS HanGiao,c.SoLuongDatMua AS Dat,
       ISNULL(q.QCDat,0) AS QCDat,ISNULL(i.DaNhap,0) AS DaNhap,ISNULL(q.LoiLuyKe,0) AS LoiLuyKe,ISNULL(b.DaBu,0) AS DaBu,
       CASE WHEN c.SoLuongDatMua-ISNULL(q.QCDat,0)>0 THEN c.SoLuongDatMua-ISNULL(q.QCDat,0) ELSE 0 END AS ConPhaiDat,
       CASE WHEN d.NgayGiaoYeuCau<CAST(GETDATE() AS date) AND c.SoLuongDatMua>ISNULL(q.QCDat,0) THEN N'Có nguy cơ trễ' ELSE N'Trong hạn/đủ' END AS CanhBao
FROM DONDATMUA d JOIN HOPDONGMUA h ON h.MaHopDong=d.MaHopDong JOIN NHACUNGCAP n ON n.MaNCC=h.MaNCC
JOIN CHITIETDONDATMUA c ON c.MaDonDatMua=d.MaDonDatMua JOIN NGUYENVATLIEU v ON v.MaNVL=c.MaNVL
OUTER APPLY(SELECT SUM(k.SoLuongDat) QCDat,SUM(k.SoLuongKhongDat) LoiLuyKe FROM DOTGIAOHANG dg JOIN KIEMTRACHATLUONG kt ON kt.MaDotGiao=dg.MaDotGiao JOIN CHITIETKIEMTRACHATLUONG k ON k.MaKiemTra=kt.MaKiemTra AND k.MaNVL=c.MaNVL WHERE dg.MaDonDatMua=d.MaDonDatMua) q
OUTER APPLY(SELECT SUM(pn.SoLuongNhap) DaNhap FROM DOTGIAOHANG dg JOIN KIEMTRACHATLUONG kt ON kt.MaDotGiao=dg.MaDotGiao JOIN CHITIETPHIEUNHAPKHO pn ON pn.MaKiemTra=kt.MaKiemTra AND pn.MaNVL=c.MaNVL WHERE dg.MaDonDatMua=d.MaDonDatMua) i
OUTER APPLY(SELECT SUM(gb.SoLuongBu) DaBu FROM DOTGIAOHANG dg JOIN KIEMTRACHATLUONG kt ON kt.MaDotGiao=dg.MaDotGiao JOIN CHITIETPHIEUTRAHANG pt ON pt.MaKiemTra=kt.MaKiemTra AND pt.MaNVL=c.MaNVL JOIN VW_GIAOBUTHEOPHIEUTRA gb ON gb.MaPhieuTra=pt.MaPhieuTra AND gb.MaKiemTra=pt.MaKiemTra AND gb.MaNVL=pt.MaNVL WHERE dg.MaDonDatMua=d.MaDonDatMua) b
WHERE d.NgayLap BETWEEN @from AND @to ORDER BY d.NgayGiaoYeuCau,d.MaDonDatMua,v.TenNVL"),

                new KeyValuePair<string, string>("Báo cáo - Tổng hợp giá trị mua", @"
SELECT TOP 0 d.MaDonDatMua,d.NgayLap,n.TenNCC,d.TrangThai,COUNT(c.MaNVL) AS SoDongHang,
       SUM(ROUND(c.SoLuongDatMua*c.DonGiaDatMua,0)) AS GiaTri,
       SUM(ROUND(ISNULL(i.DaNhap,0)*c.DonGiaDatMua,0)) AS GiaTriDaNhap
FROM DONDATMUA d JOIN HOPDONGMUA h ON h.MaHopDong=d.MaHopDong JOIN NHACUNGCAP n ON n.MaNCC=h.MaNCC
JOIN CHITIETDONDATMUA c ON c.MaDonDatMua=d.MaDonDatMua
OUTER APPLY(SELECT SUM(pn.SoLuongNhap) DaNhap FROM DOTGIAOHANG dg JOIN KIEMTRACHATLUONG kt ON kt.MaDotGiao=dg.MaDotGiao JOIN CHITIETPHIEUNHAPKHO pn ON pn.MaKiemTra=kt.MaKiemTra AND pn.MaNVL=c.MaNVL WHERE dg.MaDonDatMua=d.MaDonDatMua) i
WHERE d.NgayLap BETWEEN @from AND @to
GROUP BY d.MaDonDatMua,d.NgayLap,n.TenNCC,d.TrangThai ORDER BY d.NgayLap"),

                new KeyValuePair<string, string>("Báo cáo - Đối chiếu theo kỳ", @"
SELECT TOP 0 d.MaDoiChieu,n.TenNCC,d.TuNgay,d.DenNgay,d.TrangThai,
       SUM(CASE WHEN c.KetQuaDoiChieu=N'Khớp' THEN 1 ELSE 0 END) AS DongKhop,COUNT(c.MaDongDoiChieu) AS TongDong,
       d.NgayHoanTatChot AS NgayChotXong,ISNULL(SUM(c.ThanhTienNCC),0) AS TongTien
FROM DOICHIEUCONGNO d JOIN NHACUNGCAP n ON n.MaNCC=d.MaNCC LEFT JOIN CHITIETDOICHIEUCONGNO c ON c.MaDoiChieu=d.MaDoiChieu
WHERE d.DenNgay BETWEEN @from AND @to
GROUP BY d.MaDoiChieu,n.TenNCC,d.TuNgay,d.DenNgay,d.TrangThai,d.NgayHoanTatChot ORDER BY d.DenNgay"),

                new KeyValuePair<string, string>("Báo cáo - Công nợ & hạn thanh toán", @"
SELECT TOP 0 h.SoHoaDon,n.TenNCC,h.NgayHoaDon,d.NgayHoanTatChot AS NgayChot,
       h.SoNgayThanhToan AS DieuKhoanNgay,h.HanThanhToan,
       h.TongThanhToan AS TongTien,ISNULL(t.DaTra,0) AS DaTra,h.TongThanhToan-ISNULL(t.DaTra,0) AS ConNo,
       CASE WHEN h.TongThanhToan>ISNULL(t.DaTra,0) AND h.HanThanhToan<CAST(GETDATE() AS date)
            THEN DATEDIFF(day,h.HanThanhToan,CAST(GETDATE() AS date)) ELSE 0 END AS SoNgayQuaHan
FROM HOADONNHACUNGCAP h JOIN DOICHIEUCONGNO d ON d.MaDoiChieu=h.MaDoiChieu JOIN NHACUNGCAP n ON n.MaNCC=d.MaNCC
OUTER APPLY(SELECT SUM(SoTien) DaTra FROM THANHTOANHOADON t0 WHERE t0.MaHoaDon=h.MaHoaDon) t
WHERE h.NgayHoaDon BETWEEN @from AND @to ORDER BY HanThanhToan,h.NgayHoaDon"),

                new KeyValuePair<string, string>("Quản trị / nhật ký",
                    @"SELECT TOP 0 tk.TenDangNhap,tk.MaNV,tk.MaVaiTro,vt.TenVaiTro,nk.ThoiGian,nk.NguoiDung,nk.ThaoTac
                      FROM TAIKHOAN tk
                      JOIN VAITRO vt ON vt.MaVaiTro=tk.MaVaiTro
                      LEFT JOIN NHATKYHETHONG nk ON 1=0")
            };

            {
                foreach (var check in checks)
                {
                    try
                    {
                        using (var cmd = new SqlCommand(check.Value, c, tx))
                        {
                            cmd.CommandTimeout = 60;
                            if (check.Value.IndexOf("@from", StringComparison.OrdinalIgnoreCase) >= 0)
                                cmd.Parameters.AddWithValue("@from", new DateTime(2000, 1, 1));
                            if (check.Value.IndexOf("@to", StringComparison.OrdinalIgnoreCase) >= 0)
                                cmd.Parameters.AddWithValue("@to", new DateTime(2099, 12, 31));
                            cmd.ExecuteNonQuery();
                        }
                    }
                    catch (Exception ex)
                    {
                        throw new InvalidOperationException("Kiểm tra CSDL thất bại tại module: " + check.Key + ". " + ex.Message, ex);
                    }
                }
            }
        }
    }
}
