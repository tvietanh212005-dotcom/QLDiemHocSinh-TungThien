using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace QLDiemHocSinh
{
    public partial class FrmTrongSo : Form
    {
        public FrmTrongSo()
        {
            InitializeComponent();
            GiaoDien.BieuTuong(this);
            GiaoDien.Luoi(dgvHeSo, true);
            GiaoDien.ThemCot(dgvHeSo, "MaLoai", "Mã", 70, true, true);
            GiaoDien.ThemCot(dgvHeSo, "TenLoai", "Loại điểm", 300, true, false);
            GiaoDien.ThemCot(dgvHeSo, "HeSo", "Trọng số", 110, false, true);
            GiaoDien.CotGian(dgvHeSo, "TenLoai");
            GiaoDien.Luoi(dgvThamSo, true);
            GiaoDien.ThemCot(dgvThamSo, "TenThamSo", "Mã", 130, true, false);
            GiaoDien.ThemCot(dgvThamSo, "MoTa", "Ý nghĩa", 300, true, false);
            GiaoDien.ThemCot(dgvThamSo, "GiaTri", "Giá trị", 110, false, true);
            GiaoDien.CotGian(dgvThamSo, "MoTa");
        }

        private void FrmTrongSo_Load(object sender, EventArgs e)
        {
            try
            {
                foreach (DataRow r in Db.Bang("SELECT MaLoai, TenLoai, HeSo FROM LOAIDIEM ORDER BY HeSo").Rows)
                    dgvHeSo.Rows.Add(r["MaLoai"], r["TenLoai"], r["HeSo"].ToString());
                foreach (DataRow r in Db.Bang("SELECT TenThamSo, MoTa, GiaTri FROM THAMSO ORDER BY TenThamSo").Rows)
                    dgvThamSo.Rows.Add(r["TenThamSo"], r["MoTa"], r["GiaTri"].ToString());
            }
            catch (Exception ex) { HopThoai.Loi(ex); }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            dgvHeSo.EndEdit();
            dgvThamSo.EndEdit();
            Dictionary<string, int> hs = new Dictionary<string, int>(), ts = new Dictionary<string, int>();
            foreach (DataGridViewRow r in dgvHeSo.Rows)
            {
                int? so;
                if (!KiemTra.DocSoNguyen(r.Cells["HeSo"].Value, 1, 10, out so) || so == null)
                {
                    HopThoai.Nhac("Trọng số phải là số nguyên từ 1 đến 10.");
                    return;
                }
                hs[(string)r.Cells["MaLoai"].Value] = so.Value;
            }
            foreach (DataGridViewRow r in dgvThamSo.Rows)
            {
                int? so;
                if (!KiemTra.DocSoNguyen(r.Cells["GiaTri"].Value, 0, 200, out so) || so == null)
                {
                    HopThoai.Nhac("Giá trị quy định phải là số nguyên từ 0 đến 200.");
                    return;
                }
                ts[(string)r.Cells["TenThamSo"].Value] = so.Value;
            }
            if (!(ts["RL_TOT"] > ts["RL_KHA"] && ts["RL_KHA"] > ts["RL_DAT"] && ts["RL_TOT"] <= 100))
            {
                HopThoai.Nhac("Ngưỡng rèn luyện phải theo thứ tự Tốt > Khá > Đạt và không quá 100.");
                return;
            }
            if (!HopThoai.Hoi("Điểm trung bình và kết quả xét của TẤT CẢ học sinh sẽ được tính lại theo giá trị mới. Tiếp tục?")) return;
            try
            {
                Db.GiaoDich(gd =>
                {
                    foreach (KeyValuePair<string, int> x in hs)
                        gd.Lenh("UPDATE LOAIDIEM SET HeSo = @so WHERE MaLoai = @ma", Db.P("@so", x.Value), Db.P("@ma", x.Key));
                    foreach (KeyValuePair<string, int> x in ts)
                        gd.Lenh("UPDATE THAMSO SET GiaTri = @so WHERE TenThamSo = @ma", Db.P("@so", x.Value), Db.P("@ma", x.Key));
                });
                HopThoai.Bao("Đã lưu. Kết quả được tính lại từ bây giờ.");
                Close();
            }
            catch (Exception ex) { HopThoai.Loi(ex); }
        }

        private void btnDong_Click(object sender, EventArgs e) { Close(); }
    }
}
