using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace QLDiemHocSinh
{
    public partial class FrmChinh : Form
    {
        private DataTable mucHocTap;

        public FrmChinh()
        {
            InitializeComponent();
            GiaoDien.BieuTuong(this);
            GiaoDien.Luoi(dgvLop, false);
        }

        private void FrmChinh_Load(object sender, EventArgs e)
        {
            NapTongQuan();
        }

        private void NapTongQuan()
        {
            try
            {
                lblSoHS.Text = Db.GiaTri("SELECT COUNT(*) FROM HOCSINH").ToString();
                lblSoLop.Text = Db.GiaTri("SELECT COUNT(*) FROM LOP").ToString();
                lblSoMon.Text = Db.GiaTri("SELECT COUNT(*) FROM MONHOC").ToString();
                lblLenLop.Text = Db.GiaTri("SELECT COUNT(*) FROM vw_XetLenLop WHERE KetQua IN (N'Được lên lớp', N'Hoàn thành chương trình')").ToString();

                dgvLop.DataSource = Db.Bang(@"
                    SELECT l.MaLop, l.GVCN,
                           COUNT(x.MaHS) AS SiSo,
                           (SELECT COUNT(*) FROM LOP_MONHOC m WHERE m.MaLop = l.MaLop) AS SoMon,
                           CAST(ROUND(AVG(x.DiemTK), 1) AS DECIMAL(4,1)) AS DiemTB,
                           SUM(CASE WHEN x.KetQua IN (N'Được lên lớp', N'Hoàn thành chương trình') THEN 1 ELSE 0 END) AS SoDat
                    FROM LOP l LEFT JOIN vw_XetLenLop x ON x.MaLop = l.MaLop
                    GROUP BY l.MaLop, l.GVCN, l.Khoi
                    ORDER BY l.Khoi, l.MaLop");
                GiaoDien.Cot(dgvLop, "MaLop", "Lớp", 70);
                GiaoDien.Cot(dgvLop, "GVCN", "Giáo viên chủ nhiệm", 170);
                GiaoDien.Cot(dgvLop, "SiSo", "Sĩ số", 70, true);
                GiaoDien.Cot(dgvLop, "SoMon", "Số môn", 75, true);
                GiaoDien.Cot(dgvLop, "DiemTB", "Điểm TB", 85, true, "0.0");
                GiaoDien.Cot(dgvLop, "SoDat", "Đủ điều kiện", 110, true);
                GiaoDien.CotGian(dgvLop, "GVCN");

                mucHocTap = Db.Bang("SELECT HocTap, COUNT(*) AS SoHS FROM vw_HocTap WHERE Ky = 3 GROUP BY HocTap");
                pnlBieuDo.Invalidate();
                lblTrangThai.Text = "Đã kết nối cơ sở dữ liệu QLDiemHocSinh";
            }
            catch (Exception ex)
            {
                lblTrangThai.Text = "Chưa kết nối được cơ sở dữ liệu";
                HopThoai.Loi(ex);
            }
        }

        // Biểu đồ thanh ngang: số học sinh theo mức kết quả học tập cả năm
        private void pnlBieuDo_Paint(object sender, PaintEventArgs e)
        {
            if (mucHocTap == null) return;
            string[] muc = { "Tốt", "Khá", "Đạt", "Chưa đạt", "" };
            int lon = 1;
            foreach (DataRow r in mucHocTap.Rows) lon = Math.Max(lon, Convert.ToInt32(r["SoHS"]));
            int y = 6;
            using (Brush chu = new SolidBrush(GiaoDien.Chu))
            {
                foreach (string m in muc)
                {
                    int so = 0;
                    foreach (DataRow r in mucHocTap.Rows)
                        if (KiemTra.Chuoi(r["HocTap"]) == m) so = Convert.ToInt32(r["SoHS"]);
                    int rong = (pnlBieuDo.Width - 160) * so / lon;
                    e.Graphics.DrawString(m == "" ? "Chưa đủ điểm" : m, Font, chu, 0, y + 3);
                    using (Brush b = new SolidBrush(GiaoDien.MauMuc(m)))
                        e.Graphics.FillRectangle(b, 104, y, Math.Max(rong, 2), 24);
                    e.Graphics.DrawString(so.ToString(), Font, chu, 104 + Math.Max(rong, 2) + 6, y + 3);
                    y += 38;
                }
            }
        }

        // Mở một form con; đóng form con thì cập nhật lại số liệu tổng quan
        private void Mo(Form f)
        {
            using (f) f.ShowDialog(this);
            NapTongQuan();
        }

        private void mnuHocSinh_Click(object sender, EventArgs e) { Mo(new FrmHocSinh()); }
        private void mnuLop_Click(object sender, EventArgs e) { Mo(new FrmLop()); }
        private void mnuMonHoc_Click(object sender, EventArgs e) { Mo(new FrmMonHoc()); }
        private void mnuNhapDiem_Click(object sender, EventArgs e) { Mo(new FrmNhapDiem()); }
        private void mnuRenLuyen_Click(object sender, EventArgs e) { Mo(new FrmRenLuyen()); }
        private void mnuTrongSo_Click(object sender, EventArgs e) { Mo(new FrmTrongSo()); }
        private void mnuTongKet_Click(object sender, EventArgs e) { Mo(new FrmTongKet()); }
        private void mnuXetLenLop_Click(object sender, EventArgs e) { Mo(new FrmXetLenLop()); }
        private void mnuLamMoi_Click(object sender, EventArgs e) { NapTongQuan(); }
        private void mnuThoat_Click(object sender, EventArgs e) { Close(); }

        private void mnuGioiThieu_Click(object sender, EventArgs e)
        {
            HopThoai.Bao("Phần mềm quản lý điểm học sinh trường THPT Tùng Thiện\n\n"
                + "Đồ án học phần 2 - Đề số 03\n"
                + "Sinh viên thực hiện: Trần Tùng Lâm - 2300250\n"
                + "Trường Đại học Công nghiệp Việt - Hung\n\n"
                + "Dữ liệu trong chương trình là dữ liệu giả định.");
        }
    }
}
