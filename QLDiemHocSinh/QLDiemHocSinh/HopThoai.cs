using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QLDiemHocSinh
{
    /// <summary>Hộp thông báo dùng chung và phần đổi mã lỗi SQL Server sang tiếng Việt.</summary>
    public static class HopThoai
    {
        private const string TieuDe = "Quản lý điểm - THPT Tùng Thiện";

        public static void Bao(string noiDung)
        {
            MessageBox.Show(noiDung, TieuDe, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void Nhac(string noiDung)
        {
            MessageBox.Show(noiDung, TieuDe, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static bool Hoi(string noiDung)
        {
            return MessageBox.Show(noiDung, TieuDe, MessageBoxButtons.YesNo,
                MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes;
        }

        public static void Loi(Exception ex)
        {
            MessageBox.Show(DichLoi(ex), TieuDe, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public static string DichLoi(Exception ex)
        {
            SqlException loi = ex as SqlException;
            if (loi == null) return "Có lỗi xảy ra: " + ex.Message;

            // Lỗi do trigger của CSDL đưa ra đã viết sẵn bằng tiếng Việt
            if (loi.Number >= 50001 && loi.Number <= 50004) return loi.Message;

            switch (loi.Number)
            {
                case 2627:
                case 2601:
                    return "Mã hoặc tên này đã tồn tại, hãy nhập giá trị khác.";
                case 547:
                    if (loi.Message.Contains("CK_"))
                        return "Giá trị nhập nằm ngoài khoảng cho phép.";
                    return "Dữ liệu này đang được sử dụng ở nơi khác nên không thể thực hiện.";
                case -1:
                case 2:
                case 53:
                case 4060:
                case 18456:
                    return "Không kết nối được cơ sở dữ liệu QLDiemHocSinh.\n\n"
                         + "Kiểm tra SQL Server đã chạy, đã chạy tệp QLDiemHocSinh.sql và tên máy chủ "
                         + "trong tệp App.config đúng với máy này.\n\nChi tiết: " + loi.Message;
                default:
                    return "Lỗi cơ sở dữ liệu (" + loi.Number + "): " + loi.Message;
            }
        }
    }
}
