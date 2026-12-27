using System;
using System.Data.SqlClient;

namespace QuanLyMuaHangHollyWoodFurniture.Core
{
    public static class CodeGenerator
    {
        public static string Next(SqlConnection c, SqlTransaction tx, string table, string column, string prefix, int digits)
        {
            var sql = "SELECT ISNULL(MAX(TRY_CONVERT(INT,SUBSTRING([" + column + "]," + (prefix.Length + 1) + ",20))),0)+1 FROM [" + table + "] WITH (UPDLOCK,HOLDLOCK) WHERE [" + column + "] LIKE @p";
            using (var cmd = new SqlCommand(sql, c, tx))
            {
                cmd.Parameters.AddWithValue("@p", prefix + "%");
                var n = Convert.ToInt32(cmd.ExecuteScalar());
                string code = prefix + n.ToString(new string('0', digits));
                int maxLength = table.Equals("VAITRO", StringComparison.OrdinalIgnoreCase) ? 5 : 10;
                if (code.Length > maxLength)
                    throw new InvalidOperationException("Mã tự sinh vượt độ dài thiết kế: " + table + "." + column);
                return code;
            }
        }
    }
}
