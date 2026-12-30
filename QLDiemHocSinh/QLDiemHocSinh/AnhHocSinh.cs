using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace QLDiemHocSinh
{
    /// <summary>
    /// Ảnh học sinh nằm trong thư mục HinhAnh cạnh tệp chạy; CSDL chỉ lưu tên tệp.
    /// </summary>
    public static class AnhHocSinh
    {
        private static string ThuMuc
        {
            get { return Path.Combine(Application.StartupPath, "HinhAnh"); }
        }

        /// <summary>Đọc ảnh vào bộ nhớ để không khóa tệp. Không có tệp thì trả về null.</summary>
        public static Image Nap(string duongDan)
        {
            if (string.IsNullOrEmpty(duongDan)) return null;
            if (!Path.IsPathRooted(duongDan)) duongDan = Path.Combine(ThuMuc, duongDan);
            if (!File.Exists(duongDan)) return null;
            try
            {
                using (FileStream f = File.OpenRead(duongDan))
                using (Image goc = Image.FromStream(f))
                    return new Bitmap(goc);
            }
            catch (ArgumentException)
            {
                return null;    // tệp hỏng hoặc không phải ảnh
            }
        }

        /// <summary>Chép ảnh vào thư mục HinhAnh với tên mới, thu nhỏ còn tối đa 600 điểm ảnh.</summary>
        public static string Luu(string nguon, string maHS)
        {
            Directory.CreateDirectory(ThuMuc);
            string ten = "hs_" + maHS + "_" + DateTime.Now.ToString("yyyyMMddHHmmssfff") + ".png";
            using (Image goc = Nap(nguon))
            {
                if (goc == null) throw new InvalidOperationException("Tệp được chọn không phải là ảnh.");
                double k = Math.Min(1.0, 600.0 / Math.Max(goc.Width, goc.Height));
                using (Bitmap nho = new Bitmap(goc, Math.Max(1, (int)(goc.Width * k)), Math.Max(1, (int)(goc.Height * k))))
                    nho.Save(Path.Combine(ThuMuc, ten), System.Drawing.Imaging.ImageFormat.Png);
            }
            return ten;
        }

        /// <summary>Chỉ xóa ảnh do chương trình chép vào (tên bắt đầu bằng "hs_"), không đụng ảnh mẫu.</summary>
        public static void Xoa(string ten)
        {
            if (string.IsNullOrEmpty(ten) || !ten.StartsWith("hs_")) return;
            try { File.Delete(Path.Combine(ThuMuc, ten)); }
            catch (IOException) { }    // còn sót một tệp ảnh không ảnh hưởng dữ liệu
        }
    }
}
