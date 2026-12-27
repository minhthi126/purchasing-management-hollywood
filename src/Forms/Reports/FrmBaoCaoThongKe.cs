using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using QuanLyMuaHangHollyWoodFurniture.UI;

namespace QuanLyMuaHangHollyWoodFurniture.Forms.Reports
{
    public class FrmBaoCaoThongKe : Form
    {
        private readonly Panel content = new Panel();
        private readonly List<Button> buttons = new List<Button>();
        private Button active;

        public FrmBaoCaoThongKe()
        {
            Theme.Apply(this);
            Text="Báo cáo thống kê";
            ClientSize=new Size(1180,760);

            var head=new Panel{Dock=DockStyle.Top,Height=90,BackColor=Theme.Canvas,Padding=new Padding(28,16,28,4)};
            // Tiêu đề đã có trên menu; dành diện tích cho báo cáo.
            head.Visible=false;
            var title=new Label{Text="Báo cáo thống kê",Font=Theme.PageTitle,ForeColor=Theme.Ink,AutoSize=true,UseMnemonic=false}; head.Controls.Add(title);
            var subtitle=new Label{Text="Sáu báo cáo trọng tâm phục vụ điều hành mua hàng, chất lượng và công nợ.",ForeColor=Theme.Muted,AutoSize=true,UseMnemonic=false}; head.Controls.Add(subtitle); Theme.LayoutPageHeading(head,title,subtitle);

            var selectorHost=new Panel{Dock=DockStyle.Top,Height=92,BackColor=Theme.Canvas,Padding=new Padding(12,0,12,6)};
            Controls.Add(selectorHost);selectorHost.BringToFront();
            var selector=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=3,RowCount=2,BackColor=Theme.Canvas};
            selector.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,33.33F));selector.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,33.33F));selector.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,33.34F));
            selector.RowStyles.Add(new RowStyle(SizeType.Percent,50F));selector.RowStyles.Add(new RowStyle(SizeType.Percent,50F));selectorHost.Controls.Add(selector);

            AddTile(selector,0,0,"01  Tiến độ đáp ứng đơn khách",delegate{return new FrmTienDoDapUngDonKhach();});
            AddTile(selector,1,0,"02  Theo dõi xác nhận mẫu",delegate{return new FrmTheoDoiXacNhanMau();});
            AddTile(selector,2,0,"03  Giao hàng – kiểm tra chất lượng – hàng bù",delegate{return new FrmGiaoHangQcHangBu();});
            AddTile(selector,0,1,"04  Tổng hợp giá trị mua",delegate{return new FrmTongHopGiaTriMua();});
            AddTile(selector,1,1,"05  Đối chiếu theo kỳ",delegate{return new FrmDoiChieuTheoKy();});
            AddTile(selector,2,1,"06  Công nợ & hạn thanh toán",delegate{return new FrmCongNoHanThanhToan();});

            content.Dock=DockStyle.Fill;content.BackColor=Theme.Canvas;Controls.Add(content);content.BringToFront();
            Shown+=delegate{if(buttons.Count>0)buttons[0].PerformClick();};
        }

        private void AddTile(TableLayoutPanel host,int col,int row,string text,Func<Form> factory)
        {
            var b=new Button{Text=text,Dock=DockStyle.Fill,Margin=new Padding(4),FlatStyle=FlatStyle.Flat,BackColor=Color.White,ForeColor=Theme.Ink,Font=new Font("Segoe UI Semibold",9.5F),TextAlign=ContentAlignment.MiddleLeft,Padding=new Padding(14,0,8,0),Cursor=Cursors.Hand,Tag=factory,UseMnemonic=false};
            b.FlatAppearance.BorderColor=Color.FromArgb(222,230,224);b.FlatAppearance.BorderSize=1;UiKit.WireRounded(b,8);
            b.Click+=delegate{OpenReport(b,(Func<Form>)b.Tag);};host.Controls.Add(b,col,row);buttons.Add(b);
        }

        private void OpenReport(Button b,Func<Form> factory)
        {
            if(active!=null){active.BackColor=Color.White;active.ForeColor=Theme.Ink;}
            active=b;active.BackColor=Theme.Mint;active.ForeColor=Theme.Forest;
            while(content.Controls.Count>0){Control c=content.Controls[0];content.Controls.Remove(c);c.Dispose();}
            Form f=factory();f.TopLevel=false;f.FormBorderStyle=FormBorderStyle.None;f.Dock=DockStyle.Fill;content.Controls.Add(f);f.Show();
        }
    }

    public class FrmTienDoDapUngDonKhach : ReportFormBase
    {
        public FrmTienDoDapUngDonKhach(){Configure("Tiến độ đáp ứng đơn khách",@"
SELECT d.MaDHK,k.TenKH AS KhachHang,d.NgayGiaoYeuCau AS HanCan,v.TenNVL AS VatTu,v.DonViTinh,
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
WHERE d.NgayTiepNhan BETWEEN @from AND @to ORDER BY d.NgayTiepNhan,d.MaDHK,v.TenNVL"); lblSubtitle.Text="Đã nhập phân bổ theo nhu cầu lập trước; không cộng chung các đơn vị tính.";}
    }

    public class FrmTheoDoiXacNhanMau : ReportFormBase
    {
        public FrmTheoDoiXacNhanMau(){Configure("Theo dõi xác nhận mẫu",@"
SELECT y.MaYeuCauMau,n.TenNCC,v.TenNVL AS VatTu,y.NgayYeuCau,y.TrangThai,
       COUNT(m.MaMau) AS LuotXuLy,MAX(m.NgayNhanMau) AS NgayNhanMauGanNhat,MAX(m.NgayXacNhan) AS NgayXacNhanGanNhat,
       latest.KetQuaXacNhan,
       DATEDIFF(day,y.NgayYeuCau,CASE WHEN y.TrangThai=N'Đã xác nhận' THEN ISNULL(MAX(m.NgayXacNhan),CAST(GETDATE() AS date)) ELSE CAST(GETDATE() AS date) END) AS SoNgayCho
FROM YEUCAUMAU y JOIN NHACUNGCAP n ON n.MaNCC=y.MaNCC JOIN NGUYENVATLIEU v ON v.MaNVL=y.MaNVL
LEFT JOIN MAUNGUYENVATLIEU m ON m.MaYeuCauMau=y.MaYeuCauMau
OUTER APPLY(SELECT TOP 1 z.KetQuaXacNhan FROM MAUNGUYENVATLIEU z WHERE z.MaYeuCauMau=y.MaYeuCauMau ORDER BY z.LanGuiMau DESC) latest
WHERE y.NgayYeuCau BETWEEN @from AND @to
GROUP BY y.MaYeuCauMau,n.TenNCC,v.TenNVL,y.NgayYeuCau,y.TrangThai,latest.KetQuaXacNhan ORDER BY y.NgayYeuCau,y.MaYeuCauMau");}
    }

    public class FrmGiaoHangQcHangBu : ReportFormBase
    {
        public FrmGiaoHangQcHangBu(){Configure("Giao hàng – kiểm tra chất lượng – hàng bù",@"
SELECT d.MaDonDatMua,n.TenNCC,v.TenNVL AS VatTu,v.DonViTinh,d.NgayGiaoYeuCau AS HanGiao,c.SoLuongDatMua AS Dat,
       ISNULL(q.QCDat,0) AS QCDat,ISNULL(i.DaNhap,0) AS DaNhap,ISNULL(q.LoiLuyKe,0) AS LoiLuyKe,ISNULL(b.DaBu,0) AS DaBu,
       CASE WHEN c.SoLuongDatMua-ISNULL(q.QCDat,0)>0 THEN c.SoLuongDatMua-ISNULL(q.QCDat,0) ELSE 0 END AS ConPhaiDat,
       CASE WHEN d.NgayGiaoYeuCau<CAST(GETDATE() AS date) AND c.SoLuongDatMua>ISNULL(q.QCDat,0) THEN N'Có nguy cơ trễ' ELSE N'Trong hạn/đủ' END AS CanhBao
FROM DONDATMUA d JOIN HOPDONGMUA h ON h.MaHopDong=d.MaHopDong JOIN NHACUNGCAP n ON n.MaNCC=h.MaNCC
JOIN CHITIETDONDATMUA c ON c.MaDonDatMua=d.MaDonDatMua JOIN NGUYENVATLIEU v ON v.MaNVL=c.MaNVL
OUTER APPLY(SELECT SUM(k.SoLuongDat) QCDat,SUM(k.SoLuongKhongDat) LoiLuyKe FROM DOTGIAOHANG dg JOIN KIEMTRACHATLUONG kt ON kt.MaDotGiao=dg.MaDotGiao JOIN CHITIETKIEMTRACHATLUONG k ON k.MaKiemTra=kt.MaKiemTra AND k.MaNVL=c.MaNVL WHERE dg.MaDonDatMua=d.MaDonDatMua) q
OUTER APPLY(SELECT SUM(pn.SoLuongNhap) DaNhap FROM DOTGIAOHANG dg JOIN KIEMTRACHATLUONG kt ON kt.MaDotGiao=dg.MaDotGiao JOIN CHITIETPHIEUNHAPKHO pn ON pn.MaKiemTra=kt.MaKiemTra AND pn.MaNVL=c.MaNVL WHERE dg.MaDonDatMua=d.MaDonDatMua) i
OUTER APPLY(SELECT SUM(gb.SoLuongBu) DaBu FROM DOTGIAOHANG dg JOIN KIEMTRACHATLUONG kt ON kt.MaDotGiao=dg.MaDotGiao JOIN CHITIETPHIEUTRAHANG pt ON pt.MaKiemTra=kt.MaKiemTra AND pt.MaNVL=c.MaNVL JOIN VW_GIAOBUTHEOPHIEUTRA gb ON gb.MaPhieuTra=pt.MaPhieuTra AND gb.MaKiemTra=pt.MaKiemTra AND gb.MaNVL=pt.MaNVL WHERE dg.MaDonDatMua=d.MaDonDatMua) b
WHERE d.NgayLap BETWEEN @from AND @to ORDER BY d.NgayLap,d.MaDonDatMua,v.TenNVL");}
    }

    public class FrmTongHopGiaTriMua : ReportFormBase
    {
        public FrmTongHopGiaTriMua(){Configure("Tổng hợp giá trị mua",@"
SELECT d.MaDonDatMua,d.NgayLap,n.TenNCC,d.TrangThai,COUNT(c.MaNVL) AS SoDongHang,
       SUM(ROUND(c.SoLuongDatMua*c.DonGiaDatMua,0)) AS GiaTri,
       SUM(ROUND(ISNULL(i.DaNhap,0)*c.DonGiaDatMua,0)) AS GiaTriDaNhap
FROM DONDATMUA d JOIN HOPDONGMUA h ON h.MaHopDong=d.MaHopDong JOIN NHACUNGCAP n ON n.MaNCC=h.MaNCC
JOIN CHITIETDONDATMUA c ON c.MaDonDatMua=d.MaDonDatMua
OUTER APPLY(SELECT SUM(pn.SoLuongNhap) DaNhap FROM DOTGIAOHANG dg JOIN KIEMTRACHATLUONG kt ON kt.MaDotGiao=dg.MaDotGiao JOIN CHITIETPHIEUNHAPKHO pn ON pn.MaKiemTra=kt.MaKiemTra AND pn.MaNVL=c.MaNVL WHERE dg.MaDonDatMua=d.MaDonDatMua) i
WHERE d.NgayLap BETWEEN @from AND @to
GROUP BY d.MaDonDatMua,d.NgayLap,n.TenNCC,d.TrangThai ORDER BY d.NgayLap,d.MaDonDatMua");}
    }

    public class FrmDoiChieuTheoKy : ReportFormBase
    {
        public FrmDoiChieuTheoKy(){Configure("Đối chiếu theo kỳ",@"
SELECT d.MaDoiChieu,n.TenNCC,d.TuNgay,d.DenNgay,d.TrangThai,
       SUM(CASE WHEN c.KetQuaDoiChieu=N'Khớp' THEN 1 ELSE 0 END) AS DongKhop,COUNT(c.MaDongDoiChieu) AS TongDong,
       d.NgayHoanTatChot AS NgayChotXong,ISNULL(SUM(c.ThanhTienNCC),0) AS TongTien
FROM DOICHIEUCONGNO d JOIN NHACUNGCAP n ON n.MaNCC=d.MaNCC LEFT JOIN CHITIETDOICHIEUCONGNO c ON c.MaDoiChieu=d.MaDoiChieu
WHERE d.DenNgay BETWEEN @from AND @to
GROUP BY d.MaDoiChieu,n.TenNCC,d.TuNgay,d.DenNgay,d.TrangThai,d.NgayHoanTatChot ORDER BY d.DenNgay,d.MaDoiChieu");}
    }

    public class FrmCongNoHanThanhToan : ReportFormBase
    {
        public FrmCongNoHanThanhToan(){Configure("Công nợ & hạn thanh toán",@"
SELECT h.SoHoaDon,n.TenNCC,h.NgayHoaDon,d.NgayHoanTatChot AS NgayChot,
       h.SoNgayThanhToan AS DieuKhoanNgay,h.HanThanhToan,
       h.TongThanhToan AS TongTien,ISNULL(t.DaTra,0) AS DaTra,h.TongThanhToan-ISNULL(t.DaTra,0) AS ConNo,
       CASE WHEN h.TongThanhToan>ISNULL(t.DaTra,0) AND h.HanThanhToan<CAST(GETDATE() AS date)
            THEN DATEDIFF(day,h.HanThanhToan,CAST(GETDATE() AS date)) ELSE 0 END AS SoNgayQuaHan
FROM HOADONNHACUNGCAP h JOIN DOICHIEUCONGNO d ON d.MaDoiChieu=h.MaDoiChieu JOIN NHACUNGCAP n ON n.MaNCC=d.MaNCC
OUTER APPLY(SELECT SUM(SoTien) DaTra FROM THANHTOANHOADON t0 WHERE t0.MaHoaDon=h.MaHoaDon) t
WHERE h.NgayHoaDon BETWEEN @from AND @to ORDER BY h.NgayHoaDon,h.MaHoaDon");}
    }
}
