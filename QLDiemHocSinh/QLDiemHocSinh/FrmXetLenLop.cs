using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace QLDiemHocSinh
{
    public partial class FrmXetLenLop : Form
    {
        private bool dangNap;
        private int nghiToiDa;

        public FrmXetLenLop()
        {
            InitializeComponent();
            GiaoDien.BieuTuong(this);
            GiaoDien.Luoi(dgvXet, false);
            GiaoDien.Luoi(dgvMon, false);
        }

        private void FrmXetLenLop_Load(object sender, EventArgs e)
        {
            try
            {
                dangNap = true;
                nghiToiDa = Convert.ToInt32(Db.GiaTri("SELECT GiaTri FROM THAMSO WHERE TenThamSo = 'NGHI_TOI_DA'"));
                cboKetQua.SelectedIndex = 0;
                GiaoDien.NapLop(cboLop, true);
                dangNap = false;
                NapBang();
            }
            catch (Exception ex) { HopThoai.Loi(ex); }
        }

        private void ChonLai(object sender, EventArgs e)
        {
            if (dangNap) return;
            try { NapBang(); }
            catch (Exception ex) { HopThoai.Loi(ex); }
        }

        private void NapBang()
        {
            string kq = cboKetQua.SelectedIndex == 0 ? "" : cboKetQua.Text;
            DataTable dt = Db.Bang(@"
                SELECT MaHS, HoTen, MaLop, DiemTK, HocTap, RLCaNam, TongNghi, KetQua
                FROM vw_XetLenLop
                WHERE (@lop = '' OR MaLop = @lop) AND (@kq = N'' OR KetQua = @kq)
                  AND (HoTen LIKE @tu ESCAPE '\' OR MaHS LIKE @tu ESCAPE '\')
                ORDER BY MaHS",
                Db.P("@lop", Convert.ToString(cboLop.SelectedValue)), Db.P("@kq", kq), Db.P("@tu", KiemTra.MauLike(txtTim.Text)));
            dgvXet.DataSource = dt;
            GiaoDien.Cot(dgvXet, "MaHS", "Mã HS", 75);
            GiaoDien.Cot(dgvXet, "HoTen", "Họ và tên", 150);
            GiaoDien.Cot(dgvXet, "MaLop", "Lớp", 60, true);
            GiaoDien.Cot(dgvXet, "DiemTK", "Tổng kết", 80, true, "0.0");
            GiaoDien.Cot(dgvXet, "HocTap", "Học tập", 90, true);
            GiaoDien.Cot(dgvXet, "RLCaNam", "Rèn luyện", 90, true);
            GiaoDien.Cot(dgvXet, "TongNghi", "Buổi nghỉ", 85, true);
            GiaoDien.Cot(dgvXet, "KetQua", "Kết quả xét", 170);
            GiaoDien.CotGian(dgvXet, "HoTen");
            dgvXet.ClearSelection();
            dgvMon.DataSource = null;
            lblCanCu.Text = "Bấm vào một học sinh để xem điểm từng môn và căn cứ xét.";

            Dictionary<string, int> dem = new Dictionary<string, int>();
            foreach (DataRow r in dt.Rows)
            {
                string k = (string)r["KetQua"];
                dem[k] = dem.ContainsKey(k) ? dem[k] + 1 : 1;
            }
            List<string> tk = new List<string>();
            foreach (KeyValuePair<string, int> x in dem) tk.Add(x.Key + ": " + x.Value);
            lblThongKe.Text = "Tổng " + dt.Rows.Count + " học sinh" + (tk.Count > 0 ? "   |   " + string.Join("   ", tk.ToArray()) : "");
        }

        private void dgvXet_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            try
            {
                DataRow r = ((DataRowView)dgvXet.Rows[e.RowIndex].DataBoundItem).Row;
                DataTable mon = Db.Bang(@"
                    SELECT m.TenMH, a.DiemTB AS HK1, b.DiemTB AS HK2, c.DiemTB AS CaNam
                    FROM vw_DiemMon c
                    INNER JOIN MONHOC m ON m.MaMH = c.MaMH
                    INNER JOIN vw_DiemMon a ON a.MaHS = c.MaHS AND a.MaMH = c.MaMH AND a.Ky = 1
                    INNER JOIN vw_DiemMon b ON b.MaHS = c.MaHS AND b.MaMH = c.MaMH AND b.Ky = 2
                    WHERE c.MaHS = @ma AND c.Ky = 3 ORDER BY m.TenMH", Db.P("@ma", r["MaHS"]));
                dgvMon.DataSource = mon;
                GiaoDien.Cot(dgvMon, "TenMH", "Môn học", 130);
                GiaoDien.Cot(dgvMon, "HK1", "HK I", 58, true, "0.0");
                GiaoDien.Cot(dgvMon, "HK2", "HK II", 58, true, "0.0");
                GiaoDien.Cot(dgvMon, "CaNam", "Cả năm", 70, true, "0.0");
                GiaoDien.CotGian(dgvMon, "TenMH");
                dgvMon.ClearSelection();
                lblCanCu.Text = CanCu(r, mon);
            }
            catch (Exception ex) { HopThoai.Loi(ex); }
        }

        // Diễn giải vì sao ra kết quả đó
        private string CanCu(DataRow r, DataTable mon)
        {
            List<string> duoi5 = new List<string>(), thieu = new List<string>();
            int tu8 = 0, tu65 = 0;
            foreach (DataRow m in mon.Rows)
            {
                if (m["CaNam"] == DBNull.Value) { thieu.Add((string)m["TenMH"]); continue; }
                decimal d = (decimal)m["CaNam"];
                if (d >= 8) tu8++;
                if (d >= 6.5m) tu65++;
                if (d < 5) duoi5.Add(m["TenMH"] + " " + d.ToString("0.0"));
            }
            string s = r["HoTen"] + " - " + r["KetQua"] + "\n";
            s += "- Học tập: " + (thieu.Count > 0 ? "thiếu điểm môn " + string.Join(", ", thieu.ToArray())
                : r["HocTap"] + " (" + tu8 + " môn từ 8,0; " + tu65 + " môn từ 6,5)") + "\n";
            if (duoi5.Count > 0) s += "- Môn dưới 5,0: " + string.Join(", ", duoi5.ToArray()) + "\n";
            string rl = KiemTra.Chuoi(r["RLCaNam"]), nghi = KiemTra.Chuoi(r["TongNghi"]);
            s += "- Rèn luyện cả năm: " + (rl == "" ? "chưa nhập đủ hai học kỳ" : rl) + "\n";
            s += "- Nghỉ học: " + (nghi == "" ? "chưa nhập" : nghi + " buổi") + " (tối đa " + nghiToiDa + ")";
            return s;
        }

        private void dgvXet_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            string cot = dgvXet.Columns[e.ColumnIndex].Name;
            if (cot == "HocTap" || cot == "RLCaNam" || cot == "KetQua")
                e.CellStyle.ForeColor = GiaoDien.MauMuc(Convert.ToString(e.Value));
        }

        private void btnXuat_Click(object sender, EventArgs e)
        {
            string lop = Convert.ToString(cboLop.SelectedValue);
            GiaoDien.XuatCsv(dgvXet, "XetLenLop_" + (lop == "" ? "TatCa" : lop));
        }
    }
}
