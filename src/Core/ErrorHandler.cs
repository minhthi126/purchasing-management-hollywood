using System;
using System.Data.SqlClient;
using System.IO;
namespace QuanLyMuaHangHollyWoodFurniture.Core
{
    public static class ErrorHandler
    {
        public static string UserMessage(Exception ex, string table = null, bool deleting = false)
        {
            var sql = ex as SqlException;
            if (sql != null)
            {
                try {
                    string dir=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"HollyWoodFurniture","Logs");
                    Directory.CreateDirectory(dir);
                    string entry=DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")+" | SQL "+sql.Number+" | state "+sql.State+" | procedure "+sql.Procedure+" | line "+sql.LineNumber;
                    File.AppendAllText(Path.Combine(dir,"errors.log"),entry+Environment.NewLine);
                } catch { }
                if(sql.Number>=50000 && sql.Number<52000) return sql.Message.Split(new[]{'\r','\n'},StringSplitOptions.RemoveEmptyEntries)[0];
                if(sql.Number==2627 || sql.Number==2601) return sql.Message.IndexOf("MaSoThue",StringComparison.OrdinalIgnoreCase)>=0 ? "Mã số thuế đã tồn tại trong hệ thống." : "Dữ liệu đã tồn tại. Vui lòng kiểm tra lại.";
                if(sql.Number==547)
                {
                    if(deleting) switch((table??"").ToUpperInvariant()) {
                        case "NHACUNGCAP": return "Không thể xóa vì đã phát sinh nghiệp vụ mua hàng.";
                        case "KHACHHANG": return "Không thể xóa vì khách hàng đã phát sinh đơn hàng.";
                        case "NGUYENVATLIEU": return "Không thể xóa vì nguyên vật liệu đang được sử dụng trong nghiệp vụ.";
                        case "SANPHAM": return "Không thể xóa vì sản phẩm đã phát sinh dữ liệu liên quan.";
                    }
                    if(sql.Message.IndexOf("SoLuong",StringComparison.OrdinalIgnoreCase)>=0) return "Số lượng không hợp lệ.";
                    return "Dữ liệu không đáp ứng ràng buộc nghiệp vụ. Vui lòng kiểm tra lại.";
                }
                if(sql.Number==229 || sql.Number==230) return "Bạn không có quyền thực hiện chức năng này.";
                if(sql.Number==-2 || sql.Number==2 || sql.Number==53 || sql.Number==18456 || sql.Number==4060 || sql.Number==10060 || sql.Number==10061) return "Không thể kết nối cơ sở dữ liệu. Vui lòng kiểm tra kết nối.";
                return "Không thể xử lý dữ liệu. Vui lòng kiểm tra lại hoặc liên hệ quản trị hệ thống.";
            }
            if(ex is UnauthorizedAccessException) return "Bạn không có quyền thực hiện chức năng này.";
            if(ex is IOException) return "Không thể đọc hoặc lưu file. Vui lòng kiểm tra vị trí lưu và quyền truy cập.";
            // Existing validation exceptions deliberately use Vietnamese messages.
            if(ex != null && (ex.GetType()==typeof(Exception) || ex is InvalidOperationException || ex is ArgumentException) && System.Text.RegularExpressions.Regex.IsMatch(ex.Message,@"[À-ỹ]")) return ex.Message;
            return "Không thể thực hiện thao tác. Vui lòng kiểm tra lại hoặc liên hệ quản trị hệ thống.";
        }
    }
}
