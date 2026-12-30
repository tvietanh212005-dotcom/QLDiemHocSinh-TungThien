using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace QLDiemHocSinh
{
    /// <summary>Kiểm tra và chuyển đổi dữ liệu người dùng gõ vào.</summary>
    public static class KiemTra
    {
        /// <summary>
        /// Đọc một con điểm. Chấp nhận "7,5" và "7.5"; để trống nghĩa là chưa có điểm (diem = null).
        /// Trả về false nếu không phải số, ngoài khoảng 0 - 10 hoặc quá một chữ số thập phân.
        /// </summary>
        public static bool DocDiem(object o, out decimal? diem)
        {
            diem = null;
            string s = Chuoi(o).Replace(',', '.');
            if (s == "") return true;
            decimal d;
            if (!decimal.TryParse(s, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out d)) return false;
            if (d < 0 || d > 10) return false;
            if (decimal.Round(d, 1) != d) return false;
            diem = d;
            return true;
        }

        /// <summary>Đọc số nguyên không âm trong khoảng [tu, den]; để trống trả về null.</summary>
        public static bool DocSoNguyen(object o, int tu, int den, out int? so)
        {
            so = null;
            string s = Chuoi(o);
            if (s == "") return true;
            int n;
            if (!int.TryParse(s, NumberStyles.None, CultureInfo.InvariantCulture, out n)) return false;
            if (n < tu || n > den) return false;
            so = n;
            return true;
        }

        public static string Chuoi(object o)
        {
            return o == null || o == DBNull.Value ? "" : o.ToString().Trim();
        }

        /// <summary>Mã chỉ gồm chữ không dấu và số, dài 1 - 10 ký tự.</summary>
        public static bool MaHopLe(string s)
        {
            return Regex.IsMatch(s, "^[A-Za-z0-9]{1,10}$");
        }

        /// <summary>Số điện thoại Việt Nam: 10 chữ số, bắt đầu bằng 0. Cho phép để trống.</summary>
        public static bool DienThoaiHopLe(string s)
        {
            return s == "" || Regex.IsMatch(s, "^0[0-9]{9}$");
        }

        /// <summary>Tuổi tròn năm tại ngày cho trước.</summary>
        public static int Tuoi(DateTime ngaySinh, DateTime ngay)
        {
            int t = ngay.Year - ngaySinh.Year;
            if (ngaySinh.Date > ngay.Date.AddYears(-t)) t--;
            return t;
        }

        /// <summary>Làm tròn 1 chữ số, 0,05 làm tròn lên, giống hàm ROUND của SQL Server.</summary>
        public static decimal LamTron(decimal d)
        {
            return Math.Round(d, 1, MidpointRounding.AwayFromZero);
        }

        /// <summary>Vô hiệu các ký tự đặc biệt của LIKE để tìm đúng chữ người dùng gõ.</summary>
        public static string MauLike(string s)
        {
            s = s.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_").Replace("[", "\\[");
            return "%" + s + "%";
        }
    }
}
