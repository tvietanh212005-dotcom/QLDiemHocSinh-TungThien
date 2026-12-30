using System;
using System.Globalization;
using System.Threading;
using System.Windows.Forms;

namespace QLDiemHocSinh
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            // Luôn hiện số thập phân bằng dấu phẩy, không phụ thuộc cài đặt vùng của Windows
            Thread.CurrentThread.CurrentCulture = new CultureInfo("vi-VN");
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FrmChinh());
        }
    }
}
