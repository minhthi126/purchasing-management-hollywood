using System;
using System.Globalization;
using System.Threading;
using System.Windows.Forms;
using QuanLyMuaHangHollyWoodFurniture.Forms;
using QuanLyMuaHangHollyWoodFurniture.Core;

namespace QuanLyMuaHangHollyWoodFurniture
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            bool selfTest = Array.Exists(Environment.GetCommandLineArgs(), delegate(string arg)
            {
                return string.Equals(arg, "--selftest", StringComparison.OrdinalIgnoreCase);
            });

            CultureInfo vi = CultureInfo.GetCultureInfo("vi-VN");
            Thread.CurrentThread.CurrentCulture = vi;
            Thread.CurrentThread.CurrentUICulture = vi;
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                if (!SchemaMigrator.IsCurrent())
                    throw new InvalidOperationException("CSDL chưa đúng cấu trúc. Hãy cài file SQL FIX6 34 bảng trên database QuanLyMuaHangHollyWood_34 mới/trống.");
                SystemHealthCheck.VerifyDatabaseContract();
            }
            catch (Exception ex)
            {
                if (selfTest)
                {
                    WriteSelfTestResult(false, ex.Message);
                    Environment.ExitCode = 2;
                    return;
                }

                MessageBox.Show(
                    "Không thể chuẩn bị cơ sở dữ liệu cho phiên bản hiện tại.\r\n\r\n" +
                    "Ứng dụng chưa được mở để tránh phát sinh lỗi dữ liệu ở từng màn hình.\r\n" +
                    "Hãy kiểm tra SQL Server, file SQL FIX6 34 bảng và kết nối trong App.config.\r\n\r\n" + ErrorHandler.UserMessage(ex),
                    "Không thể kết nối cơ sở dữ liệu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            if (selfTest)
            {
                WriteSelfTestResult(true, "Schema + read-only SystemHealthCheck: PASS");
                Environment.ExitCode = 0;
                return;
            }

            Application.Run(new FrmDangNhap());
        }

        private static void WriteSelfTestResult(bool success, string detail)
        {
            try
            {
                string path = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "HollyWood_FIX6_SelfTest.txt");
                string text = (success ? "PASS" : "FAIL") + Environment.NewLine
                            + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + Environment.NewLine
                            + detail;
                System.IO.File.WriteAllText(path, text, System.Text.Encoding.UTF8);
            }
            catch
            {
                // Self-test không được thất bại chỉ vì không ghi được file log tạm.
            }
        }
    }
}
