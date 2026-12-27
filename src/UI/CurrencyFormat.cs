using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;

namespace QuanLyMuaHangHollyWoodFurniture.UI
{
    public static class CurrencyFormat
    {
        private static readonly HashSet<string> MoneyColumns = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "ThanhTienNoiBo", "ChenhLechGia", "ChenhLechTien", "GiaPO", "GiaNCC", "DonGia", "DonGiaDatMua", "DonGiaNCC", "ThanhTienNCC",
            "TienTruocThue", "TienThue", "TongThanhToan", "SoTien", "DaThanhToan", "ConPhaiTra", "DaTra", "ConNo",
            "DonGiaMua", "ThanhTien", "GiaTri", "GiaTriDaNhap", "GiaTriMua", "TongTien", "TongGiaTri"
        };

        private static readonly Dictionary<string, string> HeaderNames = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "ThanhTienNoiBo", "Thành tiền nội bộ (VNĐ)" }, { "ChenhLechGia", "Chênh lệch đơn giá (VNĐ)" }, { "ChenhLechTien", "Chênh lệch tiền (VNĐ)" }, { "GiaPO", "Giá PO (VNĐ)" }, { "GiaNCC", "Giá NCC (VNĐ)" },
            { "DonGia", "Đơn giá (VNĐ)" },
            { "DonGiaDatMua", "Đơn giá đặt mua (VNĐ)" },
            { "DonGiaNCC", "Đơn giá NCC (VNĐ)" },
            { "ThanhTienNCC", "Thành tiền NCC (VNĐ)" },
            { "TienTruocThue", "Tiền trước thuế (VNĐ)" },
            { "TienThue", "Tiền thuế (VNĐ)" },
            { "TongThanhToan", "Tổng thanh toán (VNĐ)" },
            { "SoTien", "Số tiền (VNĐ)" }, { "DaThanhToan", "Đã thanh toán (VNĐ)" }, { "ConPhaiTra", "Còn phải trả (VNĐ)" }, { "DaTra", "Đã trả (VNĐ)" }, { "ConNo", "Còn nợ (VNĐ)" },
            { "DonGiaMua", "Đơn giá mua (VNĐ)" },
            { "ThanhTien", "Thành tiền (VNĐ)" },
            { "GiaTri", "Giá trị PO (VNĐ)" }, { "GiaTriDaNhap", "Giá trị đã nhập (VNĐ)" },
            { "GiaTriMua", "Giá trị mua (VNĐ)" },
            { "TongTien", "Tổng tiền (VNĐ)" }, { "TongGiaTri", "Tổng giá trị (VNĐ)" }
        };

        public static bool IsMoneyColumn(string name)
        {
            return !string.IsNullOrWhiteSpace(name) && MoneyColumns.Contains(name);
        }

        public static string Header(string columnName)
        {
            string value;
            return HeaderNames.TryGetValue(columnName ?? string.Empty, out value) ? value : columnName;
        }

        public static void Apply(DataGridView grid)
        {
            if (grid == null) return;
            foreach (DataGridViewColumn column in grid.Columns)
            {
                if (!IsMoneyColumn(column.DataPropertyName) && !IsMoneyColumn(column.Name)) continue;
                column.HeaderText = Header(string.IsNullOrEmpty(column.DataPropertyName) ? column.Name : column.DataPropertyName);
                column.DefaultCellStyle.Format = "N0";
                column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }

        public static string Vnd(object value)
        {
            if (value == null || value == DBNull.Value) return "0 VNĐ";
            decimal amount;
            if (!decimal.TryParse(Convert.ToString(value, CultureInfo.InvariantCulture), NumberStyles.Any, CultureInfo.InvariantCulture, out amount))
                amount = Convert.ToDecimal(value);
            return amount.ToString("N0", CultureInfo.GetCultureInfo("vi-VN")) + " VNĐ";
        }
    }
}
