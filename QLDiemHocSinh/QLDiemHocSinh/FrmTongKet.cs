using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace QLDiemHocSinh
{
    public partial class FrmTongKet : Form
    {
        private bool dangNap;

        public FrmTongKet()
        {
            InitializeComponent();
            GiaoDien.BieuTuong(this);
            GiaoDien.Luoi(dgvTongKet, false);
        }

        private void FrmTongKet_Load(object sender, EventArgs e)
        {
            try
            {
                dangNap = true;
                cboKy.SelectedIndex = 0;
                GiaoDien.NapLop(cboLop, false);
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

        // View trả mỗi môn một dòng; ở đây xoay thành mỗi học sinh một dòng, mỗi môn một cột
        private void NapBang()
        {
            string lop = Convert.ToString(cboLop.SelectedValue);
            int ky = cboKy.SelectedIndex + 1;
            DataTable mon = Db.Bang(@"SELECT m.MaMH, m.TenMH FROM MONHOC m INNER JOIN LOP_MONHOC l ON l.MaMH = m.MaMH
                                      WHERE l.MaLop = @lop ORDER BY m.TenMH", Db.P("@lop", lop));
            DataTable kq = new DataTable();
            kq.Columns.Add("MaHS");
            kq.Columns.Add("HoTen");
            foreach (DataRow m in mon.Rows) kq.Columns.Add((string)m["MaMH"], typeof(decimal));
            kq.Columns.Add("DiemTK", typeof(decimal));
            kq.Columns.Add("HocTap");

            Dictionary<string, DataRow> dong = new Dictionary<string, DataRow>();
            Dictionary<string, int> dem = new Dictionary<string, int>
                { { "Tốt", 0 }, { "Khá", 0 }, { "Đạt", 0 }, { "Chưa đạt", 0 }, { "Chưa đủ điểm", 0 } };
            foreach (DataRow r in Db.Bang(@"SELECT h.MaHS, h.HoTen, t.DiemTK, t.HocTap FROM HOCSINH h
                    LEFT JOIN vw_HocTap t ON t.MaHS = h.MaHS AND t.Ky = @ky
                    WHERE h.MaLop = @lop ORDER BY h.MaHS", Db.P("@lop", lop), Db.P("@ky", ky)).Rows)
            {
                DataRow d = kq.NewRow();
                d["MaHS"] = r["MaHS"];
                d["HoTen"] = r["HoTen"];
                d["DiemTK"] = r["DiemTK"];
                string muc = KiemTra.Chuoi(r["HocTap"]);
                if (muc == "") muc = "Chưa đủ điểm";
                d["HocTap"] = muc;
                dem[muc]++;
                kq.Rows.Add(d);
                dong[(string)r["MaHS"]] = d;
            }
            foreach (DataRow r in Db.Bang("SELECT MaHS, MaMH, DiemTB FROM vw_DiemMon WHERE MaLop = @lop AND Ky = @ky",
                    Db.P("@lop", lop), Db.P("@ky", ky)).Rows)
                dong[(string)r["MaHS"]][(string)r["MaMH"]] = r["DiemTB"];

            dgvTongKet.DataSource = null;       // đổi lớp là đổi bộ cột
            dgvTongKet.DataSource = kq;
            GiaoDien.Cot(dgvTongKet, "MaHS", "Mã HS", 75);
            GiaoDien.Cot(dgvTongKet, "HoTen", "Họ và tên", 165);
            foreach (DataRow m in mon.Rows)
            {
                GiaoDien.Cot(dgvTongKet, (string)m["MaMH"], TenNgan((string)m["TenMH"]), 74, true, "0.0");
                dgvTongKet.Columns[(string)m["MaMH"]].ToolTipText = (string)m["TenMH"];
            }
            GiaoDien.Cot(dgvTongKet, "DiemTK", "Tổng kết", 80, true, "0.0");
            GiaoDien.Cot(dgvTongKet, "HocTap", "Mức học tập", 110, true);
            GiaoDien.CotGian(dgvTongKet, "HoTen");
            dgvTongKet.ClearSelection();

            List<string> tk = new List<string>();
            foreach (KeyValuePair<string, int> x in dem) tk.Add(x.Key + ": " + x.Value);
            lblThongKe.Text = "Sĩ số " + kq.Rows.Count + "   |   " + string.Join("   ", tk.ToArray());
        }

        private static string TenNgan(string ten)
        {
            if (ten.StartsWith("Giáo dục quốc phòng")) return "GDQPAN";
            if (ten.StartsWith("Giáo dục kinh tế")) return "GDKTPL";
            if (ten == "Công nghệ") return "C.nghệ";
            return ten == "Tiếng Anh" ? "T.Anh" : ten;
        }

        private void dgvTongKet_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            string cot = dgvTongKet.Columns[e.ColumnIndex].Name;
            if (cot == "HocTap") e.CellStyle.ForeColor = GiaoDien.MauMuc(Convert.ToString(e.Value));
            else if (e.Value is decimal && (decimal)e.Value < 5) e.CellStyle.ForeColor = GiaoDien.Do;
        }

        private void btnXuat_Click(object sender, EventArgs e)
        {
            GiaoDien.XuatCsv(dgvTongKet, "TongKet_" + cboLop.SelectedValue + "_" + (cboKy.SelectedIndex == 2 ? "CaNam" : "HK" + (cboKy.SelectedIndex + 1)));
        }
    }
}
