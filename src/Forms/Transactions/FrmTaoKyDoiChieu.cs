using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using QuanLyMuaHangHollyWoodFurniture.Core;
using QuanLyMuaHangHollyWoodFurniture.UI;

namespace QuanLyMuaHangHollyWoodFurniture.Forms.Transactions
{
    public class FrmTaoKyDoiChieu : Form
    {
        private ComboBox cboNcc;
        private DateTimePicker dtFrom, dtTo;
        private sealed class Supplier
        {
            public string Code;
            public string Name;
            public override string ToString() { return Code + " - " + Name; }
        }
        private readonly List<Supplier> suppliers = new List<Supplier>();
        private bool bindingNcc;

        public FrmTaoKyDoiChieu()
        {
            var root = DoiChieuUi.Khung(this, "Tạo kỳ đối chiếu công nợ", 820, 340);
            var fields = DoiChieuUi.Fields(2);
            root.Controls.Add(fields, 0, 1);
            DateTime today = DateTime.Today;
            DateTime periodEnd = today.Day >= 25 ? new DateTime(today.Year, today.Month, 25)
                : new DateTime(today.AddMonths(-1).Year, today.AddMonths(-1).Month, 25);
            DateTime periodStart = periodEnd.AddMonths(-1).AddDays(1);
            cboNcc = new ComboBox
            {
                Dock = DockStyle.Fill,
                DropDownStyle = ComboBoxStyle.DropDown,
                DropDownWidth = 620,
                IntegralHeight = false,
                MaxDropDownItems = 10
            };
            DoiChieuUi.Field(fields, "Nhà cung cấp", cboNcc, 0);
            var dates = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                ColumnCount = 3,
                RowCount = 1,
                Margin = new Padding(0)
            };
            dates.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            dates.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            dates.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            dtFrom = new DateTimePicker
            {
                Dock = DockStyle.Fill,
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd/MM/yyyy",
                Value = periodStart,
                MinimumSize = new Size(145, 0)
            };
            dtTo = new DateTimePicker
            {
                Dock = DockStyle.Fill,
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd/MM/yyyy",
                Value = periodEnd,
                MinimumSize = new Size(145, 0)
            };
            dates.Controls.Add(dtFrom, 0, 0);
            var labelTo = DoiChieuUi.Nhan("Đến ngày");
            labelTo.Margin = new Padding(12, 6, 12, 0);
            dates.Controls.Add(labelTo, 1, 0);
            dates.Controls.Add(dtTo, 2, 0);
            DoiChieuUi.Field(fields, "Từ ngày", dates, 1);
            var btn = DoiChieuUi.Nut("TẬP HỢP CHỨNG TỪ", true);
            btn.Click += delegate { CreatePeriod(); };
            var close = DoiChieuUi.Nut("Đóng", false);
            close.Click += delegate { Close(); };
            close.DialogResult = DialogResult.Cancel;
            CancelButton = close;
            root.Controls.Add(DoiChieuUi.NhomNut(btn, close), 0, 3);
            cboNcc.TextUpdate += delegate { LocNcc(); };
            cboNcc.DropDown += delegate
            {
                if (!bindingNcc && string.IsNullOrWhiteSpace(cboNcc.Text))
                    GanDanhSach("", false);
            };
            Shown += delegate { LoadNcc(); cboNcc.Focus(); };
        }

        private void LoadNcc()
        {
            try
            {
                var dt = Db.Query(@"SELECT MaNCC, TenNCC FROM NHACUNGCAP
                    WHERE TrangThai<>N'Ngừng hợp tác' ORDER BY TenNCC, MaNCC");
                suppliers.Clear();
                foreach (DataRow r in dt.Rows)
                    suppliers.Add(new Supplier
                    {
                        Code = Convert.ToString(r["MaNCC"]).Trim(),
                        Name = Convert.ToString(r["TenNCC"]).Trim()
                    });
                GanDanhSach("", false);
            }
            catch (Exception ex)
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(ErrorHandler.UserMessage(ex));
            }
        }

        private void LocNcc()
        {
            if (bindingNcc) return;
            GanDanhSach(cboNcc.Text, true);
        }

        private void GanDanhSach(string text, bool open)
        {
            bindingNcc = true;
            int caret = open ? cboNcc.SelectionStart : 0;
            try
            {
                string q = text.Trim();
                cboNcc.BeginUpdate();
                try
                {
                    cboNcc.Items.Clear();
                    foreach (Supplier item in suppliers)
                        if (item.ToString().IndexOf(q, StringComparison.CurrentCultureIgnoreCase) >= 0)
                            cboNcc.Items.Add(item);
                    cboNcc.SelectedIndex = -1;
                    cboNcc.Text = text;
                }
                finally { cboNcc.EndUpdate(); }
                if (open && cboNcc.Focused)
                    cboNcc.DroppedDown = cboNcc.Items.Count > 0;
                cboNcc.Text = text;
                cboNcc.SelectionStart = Math.Min(caret, text.Length);
                cboNcc.SelectionLength = 0;
            }
            finally { bindingNcc = false; }
        }

        private string MaNccDaChon()
        {
            string text = cboNcc.Text.Trim();
            var selected = cboNcc.SelectedItem as Supplier;
            if (selected != null && string.Equals(selected.ToString(), text, StringComparison.CurrentCultureIgnoreCase))
                return selected.Code;
            // Chấp nhận mã hoặc tên hiển thị đầy đủ, không tự chọn kết quả tìm kiếm gần đúng.
            foreach (Supplier item in suppliers)
                if (string.Equals(item.Code, text, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(item.ToString(), text, StringComparison.CurrentCultureIgnoreCase))
                    return item.Code;
            return string.Empty;
        }

        private void CreatePeriod()
        {
            string ncc = MaNccDaChon();
            if (string.IsNullOrWhiteSpace(ncc))
            {
                QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show("Vui lòng chọn nhà cung cấp trong danh sách.");
                cboNcc.Focus();
                return;
            }
            if (dtTo.Value.Date < dtFrom.Value.Date) { QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show("Đến ngày phải lớn hơn hoặc bằng từ ngày."); return; }
            try
            {
                using (var c = Db.Open()) using (var tx = c.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        const string q = @"SELECT pn.MaPhieuNhap,pn.NgayNhap,ct.MaKiemTra,ct.MaNVL,
                                                ct.SoLuongNhap,
                                                dg.MaDonDatMua,dd.DonGiaDatMua,v.TenNVL
                                         FROM CHITIETPHIEUNHAPKHO ct JOIN PHIEUNHAPKHO pn ON pn.MaPhieuNhap=ct.MaPhieuNhap
                                         JOIN KIEMTRACHATLUONG kt ON kt.MaKiemTra=ct.MaKiemTra JOIN DOTGIAOHANG dg ON dg.MaDotGiao=kt.MaDotGiao
                                         JOIN DONDATMUA d ON d.MaDonDatMua=dg.MaDonDatMua JOIN HOPDONGMUA h ON h.MaHopDong=d.MaHopDong
                                         JOIN CHITIETDONDATMUA dd ON dd.MaDonDatMua=d.MaDonDatMua AND dd.MaNVL=ct.MaNVL JOIN NGUYENVATLIEU v ON v.MaNVL=ct.MaNVL
                                                                                  WHERE h.MaNCC=@n AND pn.NgayNhap BETWEEN @f AND @t
                                           AND ct.MaDongDoiChieu IS NULL
                                         ORDER BY dg.MaDonDatMua,ct.MaNVL,pn.NgayNhap";
                        var raw = new DataTable(); using (var cmd = new SqlCommand(q, c, tx)) { cmd.Parameters.AddWithValue("@n", ncc); cmd.Parameters.AddWithValue("@f", dtFrom.Value.Date); cmd.Parameters.AddWithValue("@t", dtTo.Value.Date); using (var da = new SqlDataAdapter(cmd)) da.Fill(raw); Db.TrimFixedCodes(raw); }
                        if (raw.Rows.Count == 0) { tx.Rollback(); QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show("Không có phiếu nhập chưa đối chiếu trong khoảng đã chọn."); return; }
                        string dc = CodeGenerator.Next(c, tx, "DOICHIEUCONGNO", "MaDoiChieu", "DC", 3);
                        using (var cmd = new SqlCommand("INSERT INTO DOICHIEUCONGNO(MaDoiChieu,TuNgay,DenNgay,NgayThuMuaXacNhan,NgayHoanTatChot,TrangThai,GhiChu,MaNCC,MaNVLap,MaNVRaSoat) VALUES(@m,@f,@t,NULL,NULL,N'Chờ thu mua xác nhận',N'Tập hợp tự động từ phiếu nhập kho chưa đối chiếu.',@n,@nv,NULL)", c, tx)) { cmd.Parameters.AddWithValue("@m", dc); cmd.Parameters.AddWithValue("@f", dtFrom.Value.Date); cmd.Parameters.AddWithValue("@t", dtTo.Value.Date); cmd.Parameters.AddWithValue("@n", ncc); cmd.Parameters.AddWithValue("@nv", Session.MaNV); cmd.ExecuteNonQuery(); }
                        var groups = new Dictionary<string, List<DataRow>>(); foreach (DataRow r in raw.Rows) { string key = r["MaDonDatMua"] + "|" + r["MaNVL"]; if (!groups.ContainsKey(key)) groups[key] = new List<DataRow>(); groups[key].Add(r); }
                        foreach (var pair in groups)
                        {
                            DataRow first = pair.Value[0]; decimal qty = 0; foreach (DataRow r in pair.Value) qty += Convert.ToDecimal(r["SoLuongNhap"]); decimal price = Convert.ToDecimal(first["DonGiaDatMua"]); string line = CodeGenerator.Next(c, tx, "CHITIETDOICHIEUCONGNO", "MaDongDoiChieu", "DCD", 4);
                            using (var cmd = new SqlCommand("INSERT INTO CHITIETDOICHIEUCONGNO(MaDongDoiChieu,SoDonDatMuaNCC,MaHangNCC,DienGiaiNCC,SoLuongNCC,DonGiaNCC,ThanhTienNCC,KetQuaDoiChieu,NoiDungXuLy,MaDoiChieu) VALUES(@l,@po,@v,@dg,@q,@p,@tt,N'Chờ đối chiếu',NULL,@dc)", c, tx)) { cmd.Parameters.AddWithValue("@l", line); cmd.Parameters.AddWithValue("@po", first["MaDonDatMua"]); cmd.Parameters.AddWithValue("@v", first["MaNVL"]); cmd.Parameters.AddWithValue("@dg", first["TenNVL"]); cmd.Parameters.AddWithValue("@q", qty); cmd.Parameters.AddWithValue("@p", price); cmd.Parameters.AddWithValue("@tt", Math.Round(qty * price, 0, MidpointRounding.AwayFromZero)); cmd.Parameters.AddWithValue("@dc", dc); cmd.ExecuteNonQuery(); }
                            foreach (DataRow r in pair.Value) using (var cmd = new SqlCommand("UPDATE CHITIETPHIEUNHAPKHO SET MaDongDoiChieu=@l WHERE MaPhieuNhap=@pn AND MaKiemTra=@kt AND MaNVL=@v AND SoLuongNhap=@q AND MaDongDoiChieu IS NULL; SELECT @@ROWCOUNT;", c, tx)) { cmd.Parameters.AddWithValue("@l", line); cmd.Parameters.AddWithValue("@pn", r["MaPhieuNhap"]); cmd.Parameters.AddWithValue("@kt", r["MaKiemTra"]); cmd.Parameters.AddWithValue("@v", r["MaNVL"]); cmd.Parameters.AddWithValue("@q", r["SoLuongNhap"]); if (Convert.ToInt32(cmd.ExecuteScalar()) != 1) throw new InvalidOperationException("Dòng phiếu nhập đã thay đổi hoặc đã thuộc kỳ khác. Vui lòng tải lại."); }
                        }
                        tx.Commit(); Db.Log("Tạo kỳ đối chiếu", dc, "Tự tập hợp " + raw.Rows.Count + " dòng phiếu nhập của " + ncc + "."); QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show("Đã tạo kỳ " + dc + " và tập hợp " + groups.Count + " dòng đối chiếu."); DialogResult = DialogResult.OK; Close();
                    }
                    catch { try { tx.Rollback(); } catch (InvalidOperationException) { } throw; }
                }
            }
            catch (Exception ex) { QuanLyMuaHangHollyWoodFurniture.UI.AppMessage.Show(QuanLyMuaHangHollyWoodFurniture.Core.ErrorHandler.UserMessage(ex), "Không thể tạo kỳ đối chiếu", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }
    }
}
