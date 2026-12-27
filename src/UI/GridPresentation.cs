using System;
using System.Collections.Generic;
using System.Globalization;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyMuaHangHollyWoodFurniture.UI
{
    public static class GridPresentation
    {
        private static readonly Dictionary<string,string> Names = new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase)
        {
            {"MaNCC","Mã nhà cung cấp"},{"TenNCC","Nhà cung cấp"},{"MaSoThue","Mã số thuế"},{"DiaChi","Địa chỉ"},{"DienThoai","Điện thoại"},{"Email","Email"},{"SoNgayThanhToanMacDinh","Điều khoản (ngày)"},{"TrangThai","Trạng thái"},
            {"MaKH","Mã khách hàng"},{"TenKH","Khách hàng"},{"NguoiLienHe","Người liên hệ"},{"KhachHang","Khách hàng"},{"SoDonHang","Số đơn hàng"},
            {"MaNVL","Mã nguyên vật liệu"},{"TenNVL","Nguyên vật liệu"},{"QuyCach","Quy cách"},{"DonViTinh","Đơn vị tính"},{"NhomVatTu","Nhóm vật tư"},{"YeuCauXacNhanMau","Bắt buộc xác nhận mẫu"},{"GhiChu","Ghi chú"},
            {"MaSP","Mã sản phẩm"},{"TenSP","Sản phẩm"},{"PhienBanBOM","Phiên bản BOM"},{"TrangThaiBOM","Trạng thái BOM"},{"SoLoaiVatTu","Số loại vật tư"},{"DinhMucMoiSanPham","Định mức / sản phẩm"},{"MaNV","Mã nhân viên"},{"HoTen","Họ tên"},{"BoPhan","Bộ phận"},{"ChucVu","Chức vụ"},
            {"MaDHK","Mã đơn khách"},{"SoSanPham","Số sản phẩm"},{"NgayTiepNhan","Ngày tiếp nhận"},{"NgayGiaoYeuCau","Hạn giao"},
            {"MaDinhMuc","Mã định mức"},{"PhienBan","Phiên bản"},{"NgayLap","Ngày lập"},{"MaNhuCau","Mã nhu cầu"},{"MaNVLap","Mã người lập"},
            {"SoLuongDat","Số lượng đặt"},{"SoLuongSuDung","Số lượng sử dụng"},{"SoLuongTheoNhuCau","Theo nhu cầu"},{"SoLuongDuSuDung","Lượng dư sử dụng"},{"SoLuongCanMua","Số lượng cần mua"},
            {"MaYeuCauMau","Mã yêu cầu"},{"NgayYeuCau","Ngày yêu cầu"},{"YeuCauMau","Yêu cầu mẫu"},{"MaMau","Mã mẫu"},{"LanGuiMau","Lần gửi mẫu"},{"NgayNhanMau","Ngày nhận mẫu"},{"NgayXacNhan","Ngày xác nhận"},{"KetQuaXacNhan","Kết quả mẫu"},{"NoiDungPhanHoi","Nội dung phản hồi"},
            {"MaGiaMua","Mã báo giá"},{"DonGia","Đơn giá (VNĐ)"},{"NgayApDung","Ngày áp dụng"},{"NgayKetThuc","Ngày kết thúc"},
            {"MaHopDong","Mã hợp đồng"},{"SoHopDong","Số hợp đồng"},{"LoaiHopDong","Loại hợp đồng"},{"NgayKy","Ngày ký"},{"NgayHieuLuc","Ngày hiệu lực"},{"NgayHetHan","Ngày hết hạn"},{"DieuKhoanGiaoHang","Điều khoản giao hàng"},{"SoNgayThanhToan","Số ngày thanh toán"},
            {"MaDonDatMua","Mã đơn đặt mua"},{"LanTrinh","Lần trình"},{"NgayGuiNCC","Ngày gửi nhà cung cấp"},{"SoLuongDatMua","Số lượng đặt mua"},{"DonGiaDatMua","Đơn giá đặt mua (VNĐ)"},{"SoLuongPhanBo","Số lượng phân bổ"},
            {"MaLanDuyet","Mã lần duyệt"},{"CapDuyet","Cấp duyệt"},{"ThoiDiemXuLy","Thời điểm xử lý"},{"KetQua","Kết quả"},{"LyDo","Lý do"},{"NguoiDuyet","Người duyệt"},
            {"MaDotGiao","Mã đợt giao"},{"NgayGiao","Ngày giao"},{"SoPhieuGiaoHang","Số phiếu giao hàng"},{"SoLuongGiao","Số lượng giao"},
            {"MaKiemTra","Mã kiểm tra"},{"NgayKiemTra","Ngày kiểm tra"},{"SoPhieuKhongDat","Phiếu không đạt"},{"SoLuongKhongDat","Số lượng không đạt"},{"LyDoKhongDat","Lý do không đạt"},
            {"MaPhieuNhap","Mã phiếu nhập"},{"NgayNhap","Ngày nhập"},{"SoLuongNhap","Số lượng nhập"},{"MaPhieuTra","Mã phiếu trả"},{"NgayTra","Ngày trả"},{"LyDoTra","Lý do trả"},{"SoLuongTra","Số lượng trả"},{"PhuongAnKhacPhuc","Phương án khắc phục"},{"SoLuongBu","Số lượng bù"},{"SoLuongDaBu","Số lượng đã bù"},
            {"MaDoiChieu","Mã đối chiếu"},{"TuNgay","Từ ngày"},{"DenNgay","Đến ngày"},{"NgayThuMuaXacNhan","Ngày thu mua xác nhận"},{"NgayHoanTatChot","Ngày hoàn tất chốt"},{"MaNVRaSoat","Người rà soát"},
            {"ChenhLechSL","Chênh lệch SL"},{"ThanhTienNoiBo","Thành tiền nội bộ (VNĐ)"},{"ChenhLechGia","Chênh lệch đơn giá (VNĐ)"},{"ChenhLechTien","Chênh lệch tiền (VNĐ)"},{"MaDongDoiChieu","Mã dòng đối chiếu"},{"SoDonDatMuaNCC","Số đơn mua nhà cung cấp"},{"MaHangNCC","Mã hàng nhà cung cấp"},{"DienGiaiNCC","Diễn giải nhà cung cấp"},{"SoLuongNCC","Số lượng nhà cung cấp"},{"DonGiaNCC","Đơn giá nhà cung cấp (VNĐ)"},{"ThanhTienNCC","Thành tiền nhà cung cấp (VNĐ)"},{"KetQuaDoiChieu","Kết quả đối chiếu"},{"NoiDungXuLy","Nội dung xử lý"},{"SoLuongDoiChieu","Số lượng đối chiếu"},
            {"MaHoaDon","Mã hóa đơn"},{"SoHoaDon","Số hóa đơn"},{"KyHieu","Ký hiệu"},{"NgayHoaDon","Ngày hóa đơn"},{"TienTruocThue","Tiền trước thuế (VNĐ)"},{"TienThue","Tiền thuế (VNĐ)"},{"TongThanhToan","Tổng thanh toán (VNĐ)"},
            {"MaThanhToan","Mã thanh toán"},{"NgayThanhToan","Ngày thanh toán"},{"SoTien","Số tiền (VNĐ)"},{"HinhThuc","Hình thức"},{"SoChungTu","Chứng từ"},{"DaThanhToan","Đã thanh toán (VNĐ)"},{"ConPhaiTra","Còn phải trả (VNĐ)"},{"DaTra","Đã trả (VNĐ)"},{"ConNo","Còn nợ (VNĐ)"},{"TinhTrang","Tình trạng"},
            {"ThoiGian","Thời gian"},{"NguoiDung","Người dùng"},{"ThaoTac","Thao tác"},{"DoiTuong","Đối tượng / chứng từ"},{"ChiTiet","Chi tiết"},
            {"MaVaiTro","Mã vai trò"},{"TenVaiTro","Tên vai trò"},{"MoTa","Mô tả"},{"MaChucNang","Mã chức năng"},{"TenChucNang","Tên chức năng"},{"TenDangNhap","Tên đăng nhập"},{"MatKhau","Mật khẩu"},
            {"NguoiLap","Người lập"},{"NguoiKiemTra","Người kiểm tra"},{"TrangThaiDon","Trạng thái"},{"DaGiao","Đã giao"},{"HanThanhToan","Hạn thanh toán"},{"VatTu","Vật tư"},{"ThanhTien","Thành tiền (VNĐ)"},
            {"NhuCau","Nhu cầu"},{"DaDat","Đã đặt"},{"DaNhap","Đã nhập"},{"ConThieu","Còn thiếu"},{"TienDoPhanTram","Tiến độ (%)"},{"HanCan","Hạn cần"},{"HanGiao","Hạn giao"},
            {"LuotXuLy","Số lượt"},{"SoNgayCho","Ngày chờ"},{"QCDat","SL đạt chất lượng"},{"LoiLuyKe","Lỗi lũy kế"},{"DaBu","Đã bù"},{"ConPhaiDat","Còn phải đạt"},{"CanhBao","Cảnh báo"},
            {"PO","Đơn đặt mua"},{"SLNoiBo","SL nội bộ"},{"SLNCC","SL nhà cung cấp"},{"GiaPO","Giá PO (VNĐ)"},{"GiaNCC","Giá NCC (VNĐ)"},{"Dat","Đã đặt"},{"NgayChot","Ngày chốt"},{"NgayNhanMauGanNhat","Nhận mẫu cuối"},{"NgayXacNhanGanNhat","Xác nhận cuối"},{"ConLai","Còn lại"},{"SoLuongConCanMua","Còn cần mua"},{"SoLuongGiaoLanNay","Giao lần này"},{"SoDongHang","Số dòng hàng"},{"TongGiaTri","Tổng giá trị (VNĐ)"},{"GiaTri","Giá trị PO (VNĐ)"},{"GiaTriDaNhap","Giá trị đã nhập (VNĐ)"},{"DongKhop","Dòng khớp"},{"TongDong","Tổng dòng"},{"NgayChotXong","Ngày chốt"},{"TongTien","Tổng tiền (VNĐ)"},{"DieuKhoanNgay","Điều khoản (ngày)"},{"SoNgayQuaHan","Số ngày quá hạn"}
        };

        public static string Header(string key)
        {
            string text;
            return Names.TryGetValue(key ?? string.Empty, out text) ? text : key;
        }

        private static readonly CultureInfo Vi = CultureInfo.GetCultureInfo("vi-VN");
        public static string FormatFor(string key, Type type)
        {
            if (type == typeof(DateTime)) return key.IndexOf("Thoi", StringComparison.OrdinalIgnoreCase) >= 0 || key == "Thời gian" ? "dd/MM/yyyy HH:mm" : "dd/MM/yyyy";
            if (CurrencyFormat.IsMoneyColumn(key)) return "N0";
            if (type == typeof(decimal) || type == typeof(double) || type == typeof(float)) return "#,##0.##";
            if (type == typeof(int) || type == typeof(long) || type == typeof(short)) return "N0";
            return "";
        }
        public static string FormatValue(string key, object value)
        {
            if (value == null || value == DBNull.Value) return "";
            var formattable = value as IFormattable;
            return formattable == null ? Convert.ToString(value, Vi) : formattable.ToString(FormatFor(key, value.GetType()), Vi);
        }

        // Ký tự đặc biệt trong DataView.RowFilter là nội dung tìm kiếm, không phải toán tử.
        public static string EscapeSearchText(string text)
        {
            var result = new System.Text.StringBuilder();
            foreach (char ch in (text ?? string.Empty).Trim())
            {
                switch (ch)
                {
                    case '\'': result.Append("''"); break;
                    case '[': result.Append("[[]"); break;
                    case ']': result.Append("[]]"); break;
                    case '%': result.Append("[%]"); break;
                    case '*': result.Append("[*]"); break;
                    default: result.Append(ch); break;
                }
            }
            return result.ToString();
        }

        public static void Apply(DataGridView grid)
        {
            if (grid == null || grid.IsDisposed)
                return;

            grid.SuspendLayout();

            try
            {
                grid.ColumnHeadersDefaultCellStyle.WrapMode =
                    DataGridViewTriState.True;

                grid.ColumnHeadersDefaultCellStyle.Padding =
                    new Padding(6, 3, 6, 3);

                grid.ScrollBars = ScrollBars.Both;
                grid.AllowUserToResizeColumns = true;

                grid.ColumnHeadersHeightSizeMode =
                    DataGridViewColumnHeadersHeightSizeMode.AutoSize;

                foreach (DataGridViewColumn c in grid.Columns)
                {
                    string key = (string.IsNullOrEmpty(c.DataPropertyName)
                        ? c.Name : c.DataPropertyName) ?? string.Empty;

                    string text;

                    if (Names.TryGetValue(key, out text))
                        c.HeaderText = text;

                    if (key.Equals("MatKhau",
                        StringComparison.OrdinalIgnoreCase))
                    {
                        c.Visible = false;
                        continue;
                    }

                    Type type = c.ValueType;

                    c.DefaultCellStyle.FormatProvider = Vi;
                    c.DefaultCellStyle.Format = FormatFor(key, type);

                    string k = key.ToLowerInvariant();
                    bool centered = type == typeof(DateTime) || IsNumericType(type) || type == typeof(bool)
                        || k.StartsWith("ma", StringComparison.Ordinal) || k.StartsWith("mã ", StringComparison.Ordinal)
                        || k.Contains("trangthai") || k.Contains("tinhtrang") || k.Contains("ketqua")
                        || k == "donvitinh" || k == "đvt" || k == "đơn vị tính";
                    var alignment = CurrencyFormat.IsMoneyColumn(key)
                        ? DataGridViewContentAlignment.MiddleRight
                        : centered ? DataGridViewContentAlignment.MiddleCenter : DataGridViewContentAlignment.MiddleLeft;
                    c.DefaultCellStyle.Alignment = alignment;
                    c.HeaderCell.Style.Alignment = alignment;

                    // Bảng chỉ đọc sẽ được chỉnh độ rộng
                    // trong hàm ApplyReadableGrid.
                    // Tránh chỉnh MinimumWidth khi đang ở chế độ Fill.
                    if (grid.ReadOnly)
                    {
                        if (c.AutoSizeMode ==
                            DataGridViewAutoSizeColumnMode.Fill)
                        {
                            c.AutoSizeMode =
                                DataGridViewAutoSizeColumnMode.NotSet;
                        }

                        continue;
                    }

                    // Giữ nguyên bố cục các bảng nhập liệu.
                    if (c.AutoSizeMode ==
                            DataGridViewAutoSizeColumnMode.Fill ||
                        (c.AutoSizeMode ==
                            DataGridViewAutoSizeColumnMode.NotSet &&
                         grid.AutoSizeColumnsMode ==
                            DataGridViewAutoSizeColumnsMode.Fill))
                    {
                        bool wide =
                            key == "TenNCC" ||
                            key == "Nhà cung cấp" ||
                            key == "TenNVL" ||
                            key == "VatTu" ||
                            key == "TenSP" ||
                            key == "GhiChu" ||
                            key == "Email" ||
                            key == "DiaChi" ||
                            key == "ChiTiet";

                        int min = TextRenderer.MeasureText(
                            "00/00/0000", grid.Font).Width + 22;

                        int header = TextRenderer.MeasureText(
                            c.HeaderText,
                            grid.ColumnHeadersDefaultCellStyle.Font
                            ?? grid.Font).Width + 26;

                        bool status =
                            key.IndexOf("TrangThai",
                            StringComparison.OrdinalIgnoreCase) >= 0 ||
                            key == "TinhTrang";

                        int preferred = wide
                            ? min + 100
                            : status
                                ? min + 45
                                : Math.Max(min,
                                    Math.Min(header, min + 65));

                        c.MinimumWidth =
                            Math.Max(c.MinimumWidth, preferred);

                        c.FillWeight = wide ? 165F : 100F;
                    }
                }

                CurrencyFormat.Apply(grid);

                if (grid.ReadOnly)
                    ApplyReadableGrid(grid);
            }
            finally
            {
                grid.ResumeLayout(true);
            }
        }


        // ==========================================
        // ĐỊNH DẠNG BẢNG DÙNG CHUNG TOÀN HỆ THỐNG
        // ==========================================

        private static void ApplyReadableGrid(DataGridView grid)
        {
            if (grid == null)
                return;

            grid.SuspendLayout();

            try
            {
                grid.ScrollBars = ScrollBars.Both;
                grid.AllowUserToResizeColumns = true;
                grid.ShowCellToolTips = true;

                // Không ép các cột vừa khít màn hình.
                // Cho phép cuộn ngang để xem đầy đủ.
                bool switched =
                    grid.AutoSizeColumnsMode ==
                    DataGridViewAutoSizeColumnsMode.Fill;

                if (switched)
                {
                    grid.AutoSizeColumnsMode =
                        DataGridViewAutoSizeColumnsMode.None;
                }

                // Tiêu đề rõ ràng và tự xuống dòng.
                grid.ColumnHeadersDefaultCellStyle.WrapMode =
                    DataGridViewTriState.True;

                grid.ColumnHeadersDefaultCellStyle.ForeColor =
                    Theme.Ink;

                grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Theme.Ink;
                grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Theme.Soft;
                grid.EnableHeadersVisualStyles = false;

                grid.ColumnHeadersHeightSizeMode =
                    DataGridViewColumnHeadersHeightSizeMode.AutoSize;

                foreach (DataGridViewColumn col in grid.Columns)
                {
                    if (!col.Visible)
                        continue;

                    string key = string.IsNullOrEmpty(
                        col.DataPropertyName)
                        ? col.Name
                        : col.DataPropertyName;

                    string k = (key ?? "").ToLowerInvariant();

                    Type type = col.ValueType;

                    bool numeric = IsNumericType(type);

                    bool money = numeric &&
                        CurrencyFormat.IsMoneyColumn(key);

                    bool date = type == typeof(DateTime);

                    bool status =
                        k.Contains("trangthai") ||
                        k.Contains("tinhtrang") ||
                        k.Contains("ketqua") ||
                        k == "trạng thái" ||
                        k == "tình trạng" ||
                        k == "kết quả";

                    col.Resizable =
                        DataGridViewTriState.True;

                    // Căn chỉnh thống nhất toàn hệ thống.
                    if (money)
                    {
                        col.DefaultCellStyle.Alignment =
                            DataGridViewContentAlignment.MiddleRight;

                        col.HeaderCell.Style.Alignment =
                            DataGridViewContentAlignment.MiddleRight;
                    }
                    else if (numeric || date || status || type == typeof(bool) || k.StartsWith("ma") || k.StartsWith("mã ") || k == "donvitinh" || k == "đơn vị tính" || k == "po")
                    {
                        col.DefaultCellStyle.Alignment =
                            DataGridViewContentAlignment.MiddleCenter;

                        col.HeaderCell.Style.Alignment =
                            DataGridViewContentAlignment.MiddleCenter;
                    }

                    else
                    {
                        col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                        col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleLeft;
                    }

                    // Giữ nguyên những cột có bố cục
                    // chuyên biệt được thiết lập riêng.
                    bool standardColumn =
                        col.AutoSizeMode ==
                        DataGridViewAutoSizeColumnMode.NotSet &&
                        grid.AutoSizeColumnsMode ==
                        DataGridViewAutoSizeColumnsMode.None;

                    bool fillColumn =
                        col.AutoSizeMode ==
                        DataGridViewAutoSizeColumnMode.Fill;

                    if (!standardColumn && !fillColumn)
                        continue;

                    int preferred = 125;
                    bool wrap = false;

                    // ĐỊA CHỈ
                    if (k == "diachi" || k == "địa chỉ")
                    {
                        preferred = 220;
                        wrap = true;
                    }

                    // EMAIL
                    else if (k.Contains("email"))
                    {
                        preferred = 195;
                    }

                    // ĐIỆN THOẠI
                    else if (k.Contains("dienthoai") ||
                             k == "điện thoại" ||
                             k == "sodienthoai")
                    {
                        preferred = 150;
                    }

                    // MÃ SỐ THUẾ
                    else if (k == "masothue")
                    {
                        preferred = 100;
                    }

                    // TÊN KHÁCH HÀNG, NHÀ CUNG CẤP
                    else if (k == "tenncc" ||
                             k == "tenkh" ||
                             k == "khachhang" ||
                             k == "nhacungcap" ||
                             k == "nhà cung cấp" ||
                             k == "khách hàng")
                    {
                        preferred = 180;
                        wrap = true;
                    }

                    // TÊN SẢN PHẨM, NGUYÊN VẬT LIỆU
                    else if (k == "tensp" ||
                             k == "tennvl" ||
                             k == "vattu" ||
                             k == "sanpham" ||
                             k == "nguyenvatlieu")
                    {
                        preferred = 185;
                        wrap = true;
                    }

                    // GHI CHÚ, MÔ TẢ, NỘI DUNG
                    else if (k.Contains("ghichu") ||
                             k.Contains("mota") ||
                             k.Contains("noidung") ||
                             k.Contains("diengiai") ||
                             k.Contains("lydo") ||
                             k.Contains("quycach") ||
                             k.Contains("chitiet") ||
                             k == "dieukhoangiaohang")
                    {
                        preferred = 240;
                        wrap = true;
                    }

                    // TRẠNG THÁI
                    else if (status)
                    {
                        preferred = 125;
                        wrap = true;
                    }

                    // NGÀY THÁNG
                    else if (date)
                    {
                        preferred = k.Contains("thoi")
                            ? 150 : 100;
                    }

                    // ĐƠN GIÁ, THÀNH TIỀN, CÔNG NỢ
                    else if (money)
                    {
                        preferred = 125;
                    }

                    // SỐ LƯỢNG, ĐỊNH MỨC, SỐ NGÀY
                    else if (numeric)
                    {
                        preferred = 100;
                    }

                    // SỐ HỢP ĐỒNG, CHỨNG TỪ
                    else if (k == "sohopdong" ||
                             k == "sohoadon" ||
                             k == "sochungtu" ||
                             k == "sophieugiaohang")
                    {
                        preferred = 135;
                    }

                    // CÁC CỘT MÃ
                    else if (k.StartsWith("ma",
                                 StringComparison.Ordinal))
                    {
                        preferred = 88;
                    }

                    // ĐƠN VỊ TÍNH
                    else if (k == "donvitinh" ||
                             k == "đvt")
                    {
                        preferred = 75;
                    }

                    // CÁC CỘT VĂN BẢN KHÁC
                    else if (type == typeof(string))
                    {
                        preferred = 145;
                        wrap = true;
                    }

                    col.DefaultCellStyle.WrapMode =
                        wrap
                        ? DataGridViewTriState.True
                        : DataGridViewTriState.False;

                    // Điều chỉnh theo kích thước font.
                    int desiredWidth =
                        ScaleGridWidth(grid, preferred);

                    // Với dữ liệu không xuống dòng,
                    // tính chiều rộng theo nội dung thực tế.
                    if (!wrap)
                    {
                        DataGridViewAutoSizeColumnMode measureMode =
                            grid.Rows.Count <= 2000

                            ? DataGridViewAutoSizeColumnMode
                                .AllCellsExceptHeader

                            : DataGridViewAutoSizeColumnMode
                                .DisplayedCellsExceptHeader;

                        int contentWidth =
                            col.GetPreferredWidth(
                                measureMode, true) + 12;

                        desiredWidth = Math.Max(
                            desiredWidth, contentWidth);
                    }

                    // Tránh cột quá lớn nếu dữ liệu bất thường.
                    // Nội dung đầy đủ vẫn xem được bằng tooltip.
                    desiredWidth = Math.Min(
                        desiredWidth,
                        ScaleGridWidth(grid, wrap ? 320 : 500));

                    // Không cho thu nhỏ đến mức mất dữ liệu.
                    int minWidth = wrap
                        ? ScaleGridWidth(grid, 110)
                        : desiredWidth;

                    col.MinimumWidth = minWidth;

                    if (standardColumn)
                    {
                        int width = desiredWidth;

                        col.Width = Math.Max(
                            col.MinimumWidth, width);
                    }
                    else if (fillColumn)
                    {
                        col.MinimumWidth = Math.Max(
                            col.MinimumWidth, desiredWidth);
                    }
                }

                // Tự tăng chiều cao dòng theo nội dung.
                if (grid.AutoSizeColumnsMode ==
                    DataGridViewAutoSizeColumnsMode.None)
                {
                    grid.AutoSizeRowsMode =
                        DataGridViewAutoSizeRowsMode
                            .DisplayedCellsExceptHeaders;
                }

                // Hiển thị đầy đủ nội dung khi rê chuột.
                grid.CellToolTipTextNeeded -=
                    ReadableGridToolTip;

                grid.CellToolTipTextNeeded +=
                    ReadableGridToolTip;
            }
            finally
            {
                grid.ResumeLayout(true);
            }
        }

        private static bool IsNumericType(Type type)
        {
            return type == typeof(decimal) ||
                   type == typeof(double) ||
                   type == typeof(float) ||
                   type == typeof(int) ||
                   type == typeof(long) ||
                   type == typeof(short) ||
                   type == typeof(byte) ||
                   type == typeof(uint) ||
                   type == typeof(ulong) ||
                   type == typeof(ushort);
        }

        private static int ScaleGridWidth(
            DataGridView grid, int width)
        {
            float scale = Math.Max(1F, grid.DeviceDpi / 96F);

            return (int)Math.Ceiling(width * scale);
        }

        private static void ReadableGridToolTip(
            object sender,
            DataGridViewCellToolTipTextNeededEventArgs e)
        {
            DataGridView grid = sender as DataGridView;

            if (grid == null ||
                e.RowIndex < 0 ||
                e.ColumnIndex < 0 ||
                e.RowIndex >= grid.Rows.Count ||
                e.ColumnIndex >= grid.Columns.Count)
            {
                return;
            }

            e.ToolTipText = Convert.ToString(
                grid.Rows[e.RowIndex]
                    .Cells[e.ColumnIndex].FormattedValue);
        }
    }
}
