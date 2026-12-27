using System;
using System.Security.Cryptography;
using System.Text;
using System.Data.SqlClient;

namespace QuanLyMuaHangHollyWoodFurniture.Core
{
    public static class Security
    {
        public static string Sha256Hex(string value)
        {
            using(var sha=SHA256.Create())
            {
                var b=sha.ComputeHash(Encoding.UTF8.GetBytes(value??""));
                var sb=new StringBuilder(b.Length*2); foreach(var x in b) sb.Append(x.ToString("X2")); return sb.ToString();
            }
        }
        public static string TemporaryPassword()
        {
            var bytes=new byte[18]; using(var rng=RandomNumberGenerator.Create()) rng.GetBytes(bytes);
            return Convert.ToBase64String(bytes);
        }
        public static string HashPassword(string password)
        {
            var salt=new byte[16]; using(var rng=RandomNumberGenerator.Create()) rng.GetBytes(salt);
            const int rounds=600000;
            using(var kdf=new Rfc2898DeriveBytes(password,salt,rounds,HashAlgorithmName.SHA256))
                return "PBKDF2$"+rounds+"$"+Convert.ToBase64String(salt)+"$"+Convert.ToBase64String(kdf.GetBytes(32));
        }
        public static bool VerifyPassword(string password,string stored)
        {
            if(string.IsNullOrEmpty(stored)) return false;
            if(!stored.StartsWith("PBKDF2$",StringComparison.Ordinal)) return string.Equals(Sha256Hex(password),stored,StringComparison.OrdinalIgnoreCase);
            try {
                var parts=stored.Split('$'); int rounds=int.Parse(parts[1]);
                if(parts.Length!=4 || rounds<100000 || rounds>1000000) return false;
                var salt=Convert.FromBase64String(parts[2]); var expected=Convert.FromBase64String(parts[3]);
                if(salt.Length!=16 || expected.Length!=32) return false;
                using(var kdf=new Rfc2898DeriveBytes(password,salt,rounds,HashAlgorithmName.SHA256)) {
                    var actual=kdf.GetBytes(32); int diff=0; for(int i=0;i<32;i++) diff|=actual[i]^expected[i]; return diff==0;
                }
            } catch { return false; }
        }
        public static bool Login(string username,string password,out string error)
        {
            error=null;
            try
            {
                var dt=Db.Query(@"SELECT tk.TenDangNhap,tk.MatKhau,tk.TrangThai,tk.MaNV,tk.MaVaiTro,tk.BatBuocDoiMatKhau,
                                         nv.HoTen,nv.ChucVu,vt.TenVaiTro,nv.TrangThai AS TrangThaiNV
                                  FROM TAIKHOAN tk JOIN NHANVIEN nv ON nv.MaNV=tk.MaNV
                                  JOIN VAITRO vt ON vt.MaVaiTro=tk.MaVaiTro
                                  WHERE tk.TenDangNhap=@u", new SqlParameter("@u",username));
                if(dt.Rows.Count==0){ error="Tên đăng nhập không tồn tại."; return false; }
                var r=dt.Rows[0];
                if(!string.Equals(r["TrangThai"].ToString(),"Hoạt động",StringComparison.OrdinalIgnoreCase)){error="Tài khoản đang bị khóa.";return false;}
                if(r["TrangThaiNV"].ToString()!="Đang làm việc" || r["MaVaiTro"].ToString()=="VT009"){error="Tài khoản không còn thuộc phạm vi sử dụng.";return false;}
                if(!VerifyPassword(password,r["MatKhau"].ToString())){error="Mật khẩu không đúng.";return false;}
                Session.TenDangNhap=r["TenDangNhap"].ToString(); Session.MaNV=r["MaNV"].ToString(); Session.HoTen=r["HoTen"].ToString();
                Session.MaVaiTro=r["MaVaiTro"].ToString(); Session.TenVaiTro=r["TenVaiTro"].ToString(); Session.ChucVu=r["ChucVu"].ToString();
                Session.BatBuocDoiMatKhau=Convert.ToBoolean(r["BatBuocDoiMatKhau"]) || !r["MatKhau"].ToString().StartsWith("PBKDF2$",StringComparison.Ordinal);
                Db.Log("Đăng nhập", Session.TenDangNhap, "Đăng nhập hệ thống thành công."); return true;
            }
            catch(Exception ex){error="Không thể đăng nhập. "+ErrorHandler.UserMessage(ex);return false;}
        }

        public sealed class MenuEntry
        {
            public readonly string Code, Key, Title;
            private readonly string[] roles;
            public MenuEntry(string code, string key, string title, string[] allowed)
            { Code=code; Key=key; Title=title; roles=allowed; }
            public bool Allows(string role)
            { return Array.Exists(roles, r => string.Equals(r,role,StringComparison.OrdinalIgnoreCase)); }
        }
        // Một nguồn quy định quyền mở màn hình, dùng chung cho menu và màn tra cứu.
        // Quyền thao tác nghiệp vụ vẫn theo các kiểm tra HasRole tại từng form.
        private static readonly MenuEntry[] menuPolicy = {
            new MenuEntry("CN01", "Tổng quan", "Tổng quan", new[] { "VT001", "VT002", "VT003", "VT004", "VT005", "VT006", "VT007", "VT008" }),
            new MenuEntry("CN02", "Khách hàng", "Khách hàng", new[] { "VT001", "VT002", "VT003", "VT007", "VT008" }),
            new MenuEntry("CN03", "Đơn hàng khách", "Đơn hàng khách", new[] { "VT001", "VT002", "VT003", "VT007", "VT008" }),
            new MenuEntry("CN04", "Sản phẩm & BOM", "Sản phẩm & BOM", new[] { "VT001", "VT002", "VT003", "VT007", "VT008" }),
            new MenuEntry("CN05", "Nhu cầu mua", "Nhu cầu mua", new[] { "VT001", "VT002", "VT003", "VT007", "VT008" }),
            new MenuEntry("CN06", "Nhà cung cấp", "Nhà cung cấp", new[] { "VT001", "VT002", "VT003", "VT008" }),
            new MenuEntry("CN07", "Nguyên vật liệu", "Nguyên vật liệu", new[] { "VT001", "VT002", "VT003", "VT004", "VT005", "VT007", "VT008" }),
            new MenuEntry("CN08", "Mẫu & xác nhận", "Mẫu & xác nhận", new[] { "VT001", "VT002", "VT004", "VT008" }),
            new MenuEntry("CN09", "Báo giá NCC", "Báo giá NCC", new[] { "VT001", "VT002", "VT003", "VT008" }),
            new MenuEntry("CN10", "Hợp đồng mua", "Hợp đồng mua", new[] { "VT001", "VT002", "VT003", "VT008" }),
            new MenuEntry("CN11", "Đơn đặt mua", "Đơn đặt mua", new[] { "VT001", "VT002", "VT003", "VT008" }),
            new MenuEntry("CN12", "Phê duyệt đơn", "Phê duyệt đơn", new[] { "VT002", "VT003", "VT008" }),
            new MenuEntry("CN13", "Theo dõi tiến độ", "Theo dõi tiến độ", new[] { "VT001", "VT002", "VT003", "VT005", "VT008" }),
            new MenuEntry("CN14", "Giao hàng & QC", "Giao hàng và kiểm tra chất lượng", new[] { "VT001", "VT002", "VT004", "VT005", "VT008" }),
            new MenuEntry("CN15", "Nhập kho", "Nhập kho", new[] { "VT005", "VT002", "VT008" }),
            new MenuEntry("CN16", "Trả hàng & giao bù", "Trả hàng & giao bù", new[] { "VT001", "VT002", "VT004", "VT005", "VT008" }),
            new MenuEntry("CN17", "Đối chiếu công nợ", "Đối chiếu công nợ", new[] { "VT001", "VT002", "VT006", "VT008" }),
            new MenuEntry("CN18", "Hóa đơn & thanh toán", "Hóa đơn & thanh toán", new[] { "VT006", "VT002", "VT003", "VT008" }),
            new MenuEntry("CN19", "Báo cáo thống kê", "Báo cáo thống kê", new[] { "VT001", "VT002", "VT003", "VT004", "VT005", "VT006", "VT007", "VT008" }),
            new MenuEntry("CN20", "Nhân viên", "Nhân viên", new[] { "VT008" }),
            new MenuEntry("CN21", "Tài khoản người dùng", "Tài khoản người dùng", new[] { "VT008" }),
            new MenuEntry("CN22", "Phân quyền", "Phân quyền", new[] { "VT008" }),
            new MenuEntry("CN23", "Nhật ký hệ thống", "Nhật ký hệ thống", new[] { "VT008" }),
            new MenuEntry("CN24", "Đổi mật khẩu", "Đổi mật khẩu", new[] { "VT001", "VT002", "VT003", "VT004", "VT005", "VT006", "VT007", "VT008" })
        };
        public static System.Collections.Generic.IEnumerable<MenuEntry> MenuEntries
        { get { return Array.AsReadOnly(menuPolicy); } }
        public static bool CanOpenMenu(string role, string key)
        { return Array.Exists(menuPolicy, e => e.Key==key && e.Allows(role)); }

        public static bool HasRole(params string[] roles)
        { foreach(var x in roles) if(string.Equals(Session.MaVaiTro,x,StringComparison.OrdinalIgnoreCase)) return true; return false; }
    }
}
