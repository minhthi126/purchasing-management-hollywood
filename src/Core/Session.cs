namespace QuanLyMuaHangHollyWoodFurniture.Core
{
    public static class Session
    {
        public static string TenDangNhap {get;set;}
        public static string MaNV {get;set;}
        public static string HoTen {get;set;}
        public static string MaVaiTro {get;set;}
        public static string TenVaiTro {get;set;}
        public static string ChucVu {get;set;}
        public static bool BatBuocDoiMatKhau {get;set;}
        public static void Clear(){ BatBuocDoiMatKhau=false; TenDangNhap=MaNV=HoTen=MaVaiTro=TenVaiTro=ChucVu=null; }
    }
}
