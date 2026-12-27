using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace QuanLyMuaHangHollyWoodFurniture.Core
{
    public static class Db
    {
        public static string ConnectionString => ConfigurationManager.ConnectionStrings["HollyWoodDb"].ConnectionString;

        public static SqlConnection Open()
        {
            var c = new SqlConnection(ConnectionString);
            c.Open();
            try
            {
                using (var cmd = new SqlCommand("EXEC sys.sp_set_session_context @key=N'UserName', @value=@u", c))
                {
                    cmd.Parameters.AddWithValue("@u", string.IsNullOrWhiteSpace(Session.TenDangNhap) ? "SYSTEM" : Session.TenDangNhap);
                    cmd.ExecuteNonQuery();
                }
            }
            catch { }
            return c;
        }

        public static DataTable Query(string sql, params SqlParameter[] ps)
        {
            using (var c = Open())
            using (var cmd = new SqlCommand(sql, c))
            using (var da = new SqlDataAdapter(cmd))
            {
                if (ps != null) cmd.Parameters.AddRange(ps);
                var dt = new DataTable();
                da.Fill(dt); TrimFixedCodes(dt);
                return dt;
            }
        }

        // SQL CHAR có khoảng trắng đệm; chuẩn hóa khi đọc để mã dùng nhất quán trên giao diện.
        public static void TrimFixedCodes(DataTable table)
        {
            foreach (DataColumn col in table.Columns)
            {
                if (col.DataType != typeof(string) || col.ReadOnly || !string.IsNullOrEmpty(col.Expression)) continue;
                if (!(col.ColumnName.StartsWith("Ma", StringComparison.OrdinalIgnoreCase) || col.ColumnName.Equals("Value", StringComparison.OrdinalIgnoreCase))) continue;
                foreach (DataRow row in table.Rows)
                {
                    if (row[col] is string value && value.EndsWith(" ", StringComparison.Ordinal))
                        row[col] = value.TrimEnd(' ');
                }
            }
            table.AcceptChanges();
        }

        public static int Execute(string sql, params SqlParameter[] ps)
        {
            using (var c = Open())
            using (var cmd = new SqlCommand(sql, c))
            {
                if (ps != null) cmd.Parameters.AddRange(ps);
                return cmd.ExecuteNonQuery();
            }
        }

        public static object Scalar(string sql, params SqlParameter[] ps)
        {
            using (var c = Open())
            using (var cmd = new SqlCommand(sql, c))
            {
                if (ps != null) cmd.Parameters.AddRange(ps);
                var result = cmd.ExecuteScalar();
                return result is string text ? text.TrimEnd(' ') : result;
            }
        }

        public static void Log(string action, string obj, string detail = null)
        {
            try
            {
                Execute(@"IF OBJECT_ID('NHATKYHETHONG','U') IS NOT NULL
                          INSERT INTO NHATKYHETHONG(NguoiDung,ThaoTac,DoiTuong,ChiTiet)
                          VALUES(@u,@a,@o,@d)",
                    new SqlParameter("@u", string.IsNullOrWhiteSpace(Session.TenDangNhap) ? "SYSTEM" : Session.TenDangNhap),
                    new SqlParameter("@a", action ?? string.Empty),
                    new SqlParameter("@o", (object)obj ?? DBNull.Value),
                    new SqlParameter("@d", (object)detail ?? DBNull.Value));
            }
            catch { }
        }

        public static string TestConnection()
        {
            try { using (var c = Open()) return "Kết nối thành công: " + c.DataSource + " / " + c.Database; }
            catch (Exception ex) { return "Không kết nối được SQL Server. " + ex.Message; }
        }
    }
}
