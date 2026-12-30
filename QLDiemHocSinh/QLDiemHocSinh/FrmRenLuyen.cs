using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace QLDiemHocSinh
{
    public partial class FrmRenLuyen : Form
    {
        private int tot, kha, dat;          // ngưỡng điểm của từng mức, đọc từ bảng THAMSO
        private string lopDangMo = "";
        private int kyDangMo = 1;
        private bool daSua, dangNap;

        public FrmRenLuyen()
        {
            InitializeComponent();
            GiaoDien.BieuTuong(this);
            GiaoDien.Luoi(dgvRL, true);
            GiaoDien.ThemCot(dgvRL, "MaHS", "Mã HS", 80, true, false);
            GiaoDien.ThemCot(dgvRL, "HoTen", "Họ và tên", 190, true, false);
            GiaoDien.ThemCot(dgvRL, "DiemRL", "Điểm rèn luyện", 130, false, true);
            GiaoDien.ThemCot(dgvRL, "MucRL", "Mức", 90, true, true);
            GiaoDien.ThemCot(dgvRL, "SoBuoiNghi", "Số buổi nghỉ", 110, false, true);
            GiaoDien.ThemCot(dgvRL, "NhanXet", "Nhận xét của giáo viên chủ nhiệm", 260, false, false);
            GiaoDien.CotGian(dgvRL, "NhanXet");
        }

        private void FrmRenLuyen_Load(object sender, EventArgs e)
        {
            try
            {
                Dictionary<string, int> ts = new Dictionary<string, int>();
                foreach (DataRow r in Db.Bang("SELECT TenThamSo, GiaTri FROM THAMSO").Rows)
                    ts[(string)r["TenThamSo"]] = (int)r["GiaTri"];
                tot = ts["RL_TOT"]; kha = ts["RL_KHA"]; dat = ts["RL_DAT"];
                lblNguong.Text = "Mức: Tốt từ " + tot + ", Khá từ " + kha + ", Đạt từ " + dat + ", còn lại Chưa đạt (thang 100).";
                dangNap = true;
                cboHocKy.SelectedIndex = 0;
                GiaoDien.NapLop(cboLop, false);
                dangNap = false;
                MoBang();
            }
            catch (Exception ex) { HopThoai.Loi(ex); }
        }

        private void MoBang()
        {
            dgvRL.Rows.Clear();
            daSua = false;
            lopDangMo = Convert.ToString(cboLop.SelectedValue);
            kyDangMo = cboHocKy.SelectedIndex + 1;
            foreach (DataRow r in Db.Bang(@"SELECT h.MaHS, h.HoTen, r.DiemRL, r.MucRL, r.SoBuoiNghi, r.NhanXet
                    FROM HOCSINH h LEFT JOIN vw_RenLuyen r ON r.MaHS = h.MaHS AND r.HocKy = @ky
                    WHERE h.MaLop = @lop ORDER BY h.MaHS", Db.P("@lop", lopDangMo), Db.P("@ky", kyDangMo)).Rows)
            {
                int i = dgvRL.Rows.Add(r["MaHS"], r["HoTen"], KiemTra.Chuoi(r["DiemRL"]), "",
                    KiemTra.Chuoi(r["SoBuoiNghi"]), KiemTra.Chuoi(r["NhanXet"]));
                HienMuc(dgvRL.Rows[i]);
            }
            HienTinhTrang();
        }

        private void HienMuc(DataGridViewRow r)
        {
            int? d;
            string muc = "";
            if (KiemTra.DocSoNguyen(r.Cells["DiemRL"].Value, 0, 100, out d) && d != null)
                muc = d >= tot ? "Tốt" : d >= kha ? "Khá" : d >= dat ? "Đạt" : "Chưa đạt";
            r.Cells["MucRL"].Value = muc;
            r.Cells["MucRL"].Style.ForeColor = GiaoDien.MauMuc(muc);
        }

        private void HienTinhTrang()
        {
            lblTinhTrang.Text = dgvRL.Rows.Count + " học sinh" + (daSua ? "   (có thay đổi chưa lưu)" : "");
            lblTinhTrang.ForeColor = daSua ? GiaoDien.Cam : GiaoDien.Chu;
        }

        private void ChonLai(object sender, EventArgs e)
        {
            if (dangNap) return;
            if (daSua && !HopThoai.Hoi("Có thay đổi chưa lưu. Bỏ các thay đổi đó?"))
            {
                dangNap = true;
                cboLop.SelectedValue = lopDangMo;
                cboHocKy.SelectedIndex = kyDangMo - 1;
                dangNap = false;
                return;
            }
            try { MoBang(); }
            catch (Exception ex) { HopThoai.Loi(ex); }
        }

        private void dgvRL_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            if (!dgvRL.IsCurrentCellInEditMode) return;
            string cot = dgvRL.Columns[e.ColumnIndex].Name;
            int? so;
            string loi = "";
            if (cot == "DiemRL" && !KiemTra.DocSoNguyen(e.FormattedValue, 0, 100, out so)) loi = "Điểm rèn luyện là số nguyên từ 0 đến 100.";
            if (cot == "SoBuoiNghi" && !KiemTra.DocSoNguyen(e.FormattedValue, 0, 200, out so)) loi = "Số buổi nghỉ là số nguyên từ 0 đến 200.";
            if (cot == "NhanXet" && KiemTra.Chuoi(e.FormattedValue).Length > 200) loi = "Nhận xét dài tối đa 200 ký tự.";
            if (loi == "") return;
            e.Cancel = true;
            HopThoai.Nhac(loi);
        }

        private void dgvRL_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            daSua = true;
            HienMuc(dgvRL.Rows[e.RowIndex]);
            HienTinhTrang();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            dgvRL.EndEdit();
            if (!daSua)
            {
                HopThoai.Nhac("Chưa có thay đổi nào.");
                return;
            }
            try
            {
                Db.GiaoDich(gd =>
                {
                    foreach (DataGridViewRow r in dgvRL.Rows) LuuMotDong(gd, r);
                });
                MoBang();
                HopThoai.Bao("Đã lưu kết quả rèn luyện.");
            }
            catch (Exception ex) { HopThoai.Loi(ex); }
        }

        private void LuuMotDong(GiaoDichSql gd, DataGridViewRow r)
        {
            int? diem, nghi;
            string ten = Convert.ToString(r.Cells["HoTen"].Value), nx = KiemTra.Chuoi(r.Cells["NhanXet"].Value);
            if (!KiemTra.DocSoNguyen(r.Cells["DiemRL"].Value, 0, 100, out diem) || !KiemTra.DocSoNguyen(r.Cells["SoBuoiNghi"].Value, 0, 200, out nghi))
                throw new InvalidOperationException("số liệu không hợp lệ ở học sinh " + ten);
            if (diem == null)
            {
                if (nghi != null || nx != "")
                    throw new InvalidOperationException("học sinh " + ten + " chưa có điểm rèn luyện");
                gd.Lenh("DELETE FROM RENLUYEN WHERE MaHS = @hs AND HocKy = @ky", Db.P("@hs", r.Cells["MaHS"].Value), Db.P("@ky", kyDangMo));
                return;
            }
            string[] lenh =
            {
                "UPDATE RENLUYEN SET DiemRL = @d, SoBuoiNghi = @n, NhanXet = @nx WHERE MaHS = @hs AND HocKy = @ky",
                "INSERT INTO RENLUYEN (MaHS, HocKy, DiemRL, SoBuoiNghi, NhanXet) VALUES (@hs, @ky, @d, @n, @nx)"
            };
            foreach (string sql in lenh)
                if (gd.Lenh(sql, Db.P("@hs", r.Cells["MaHS"].Value), Db.P("@ky", kyDangMo), Db.P("@d", diem),
                        Db.P("@n", nghi ?? 0), Db.P("@nx", nx == "" ? null : nx)) > 0) break;
        }

        private void FrmRenLuyen_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (daSua && !HopThoai.Hoi("Có thay đổi chưa lưu. Đóng và bỏ các thay đổi đó?")) e.Cancel = true;
        }
    }
}
