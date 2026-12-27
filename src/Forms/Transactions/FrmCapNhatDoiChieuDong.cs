using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using QuanLyMuaHangHollyWoodFurniture.Core;
using QuanLyMuaHangHollyWoodFurniture.UI;
namespace QuanLyMuaHangHollyWoodFurniture.Forms.Transactions
{
    public class FrmCapNhatDoiChieuDong : Form
    {
        private readonly string id; private decimal slNoiBo, giaPo; private TextBox txtSl, txtGia, txtNote; private Label lblInfo;
        public FrmCapNhatDoiChieuDong(string line)
        {
            id = line;
            var root = DoiChieuUi.Khung(this, "Cập nhật số liệu nhà cung cấp", 760, 490);
            lblInfo = DoiChieuUi.Nhan("");
            lblInfo.Dock = DockStyle.Top;
            lblInfo.BackColor = Color.White;
            lblInfo.Padding = new Padding(14);
            root.Controls.Add(lblInfo, 0, 1);
            var fields = DoiChieuUi.Fields(3);
            txtSl = new TextBox();
            txtGia = new TextBox();
            txtNote = new TextBox { Multiline = true, Height = 75, ScrollBars = ScrollBars.Vertical };
            DoiChieuUi.Field(fields, "SL NCC", txtSl, 0);
            DoiChieuUi.Field(fields, "Đơn giá NCC (VNĐ)", txtGia, 1);
            DoiChieuUi.Field(fields, "Nội dung xử lý", txtNote, 2);
            root.Controls.Add(fields, 0, 2);
            var save = DoiChieuUi.Nut("LƯU ĐỐI CHIẾU", true);
            save.Click += delegate { Save(); };
            var close = DoiChieuUi.Nut("Đóng", false);
            close.Click += delegate { Close(); };
            close.DialogResult = DialogResult.Cancel;
            CancelButton = close;
            root.Controls.Add(DoiChieuUi.NhomNut(save, close), 0, 3);
            Shown += delegate { LoadData(); };
        }
        private void LoadData() { try { DataTable dt = Db.Query(@"SELECT c.*,ISNULL(SUM(dp.SoLuongDoiChieu),0) SLNoiBo,MAX(dd.DonGiaDatMua) GiaPO,MAX(v.TenNVL) TenNVL,MAX(dg.MaDonDatMua) MaDonDatMua FROM CHITIETDOICHIEUCONGNO c LEFT JOIN VW_PHIEUNHAPDOICHIEU dp ON dp.MaDongDoiChieu=c.MaDongDoiChieu LEFT JOIN KIEMTRACHATLUONG kt ON kt.MaKiemTra=dp.MaKiemTra LEFT JOIN DOTGIAOHANG dg ON dg.MaDotGiao=kt.MaDotGiao LEFT JOIN CHITIETDONDATMUA dd ON dd.MaDonDatMua=dg.MaDonDatMua AND dd.MaNVL=dp.MaNVL LEFT JOIN NGUYENVATLIEU v ON v.MaNVL=dp.MaNVL WHERE c.MaDongDoiChieu=@m GROUP BY c.MaDongDoiChieu,c.SoDonDatMuaNCC,c.MaHangNCC,c.DienGiaiNCC,c.SoLuongNCC,c.DonGiaNCC,c.ThanhTienNCC,c.KetQuaDoiChieu,c.NoiDungXuLy,c.MaDoiChieu", new SqlParameter("@m", id)); if (dt.Rows.Count == 0) { Close(); return; } DataRow r = dt.Rows[0]; slNoiBo = Convert.ToDecimal(r["SLNoiBo"]); giaPo = r["GiaPO"] == DBNull.Value ? 0 : Convert.ToDecimal(r["GiaPO"]); lblInfo.Text = "Nguyên vật liệu: " + Convert.ToString(r["TenNVL"]).Trim() + Environment.NewLine + "Mã đơn đặt mua: " + Convert.ToString(r["MaDonDatMua"]).Trim() + Environment.NewLine + "SL nội bộ: " + slNoiBo.ToString("#,##0.##", System.Globalization.CultureInfo.GetCultureInfo("vi-VN")) + "   |   Đơn giá nội bộ: " + CurrencyFormat.Vnd(giaPo); txtSl.Text = Convert.ToDecimal(r["SoLuongNCC"]).ToString("0.##"); txtGia.Text = Convert.ToDecimal(r["DonGiaNCC"]).ToString("0"); txtNote.Text = Convert.ToString(r["NoiDungXuLy"]); } catch (Exception ex) { QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(QuanLyMuaHangHollyWoodFurniture.Core.ErrorHandler.UserMessage(ex)); } }
        private void Save() { try { if (!Security.HasRole("VT001", "VT002", "VT008")) throw new Exception("Chỉ Thu mua được cập nhật số liệu NCC."); decimal sl, gia; if (!decimal.TryParse(txtSl.Text, out sl) || sl <= 0 || sl != Math.Round(sl, 2)) throw new Exception("Số lượng NCC không hợp lệ."); if (!decimal.TryParse(txtGia.Text, out gia) || gia <= 0 || gia != decimal.Truncate(gia)) throw new Exception("Đơn giá NCC không hợp lệ."); string result = (sl == slNoiBo && gia == giaPo) ? "Khớp" : "Chênh lệch"; Db.Execute("UPDATE CHITIETDOICHIEUCONGNO SET SoLuongNCC=@sl,DonGiaNCC=@g,ThanhTienNCC=@tt,KetQuaDoiChieu=@k,NoiDungXuLy=@n WHERE MaDongDoiChieu=@m", new SqlParameter("@sl", sl), new SqlParameter("@g", gia), new SqlParameter("@tt", Math.Round(sl * gia, 0, MidpointRounding.AwayFromZero)), new SqlParameter("@k", result), new SqlParameter("@n", string.IsNullOrWhiteSpace(txtNote.Text) ? (object)DBNull.Value : txtNote.Text.Trim()), new SqlParameter("@m", id)); Db.Log("Cập nhật dòng đối chiếu", id, "Kết quả: " + result); DialogResult = DialogResult.OK; Close(); } catch (Exception ex) { QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(QuanLyMuaHangHollyWoodFurniture.Core.ErrorHandler.UserMessage(ex), "Không thể lưu", MessageBoxButtons.OK, MessageBoxIcon.Warning); } }
    }
}
