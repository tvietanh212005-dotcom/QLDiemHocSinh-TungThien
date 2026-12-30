using System;
using System.Data;
using System.Windows.Forms;

namespace QLDiemHocSinh
{
    public partial class FrmMonHoc : Form
    {
        private string maDangChon = "";

        public FrmMonHoc()
        {
            InitializeComponent();
            GiaoDien.BieuTuong(this);
            GiaoDien.Luoi(dgvMon, false);
        }

        private void FrmMonHoc_Load(object sender, EventArgs e)
        {
            btnLamMoi_Click(sender, e);
        }

        private void NapLuoi()
        {
            dgvMon.DataSource = Db.Bang(@"
                SELECT m.MaMH, m.TenMH, m.SoTiet, m.SoCotTX,
                       (SELECT COUNT(*) FROM LOP_MONHOC l WHERE l.MaMH = m.MaMH) AS SoLop
                FROM vw_MonHoc m
                WHERE m.MaMH LIKE @tu ESCAPE '\' OR m.TenMH LIKE @tu ESCAPE '\'
                ORDER BY m.TenMH", Db.P("@tu", KiemTra.MauLike(txtTim.Text)));
            GiaoDien.Cot(dgvMon, "MaMH", "Mã môn", 90);
            GiaoDien.Cot(dgvMon, "TenMH", "Tên môn học", 240);
            GiaoDien.Cot(dgvMon, "SoTiet", "Số tiết/năm", 105, true);
            GiaoDien.Cot(dgvMon, "SoCotTX", "Số cột điểm TX", 125, true);
            GiaoDien.Cot(dgvMon, "SoLop", "Số lớp học", 100, true);
            GiaoDien.CotGian(dgvMon, "TenMH");
            dgvMon.ClearSelection();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            maDangChon = "";
            txtMaMH.Clear();
            txtMaMH.ReadOnly = false;
            txtTenMH.Clear();
            numSoTiet.Value = 70;
            btnTim_Click(sender, e);
            txtMaMH.Focus();
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            try { NapLuoi(); }
            catch (Exception ex) { HopThoai.Loi(ex); }
        }

        private void numSoTiet_ValueChanged(object sender, EventArgs e)
        {
            int so = numSoTiet.Value <= 35 ? 2 : numSoTiet.Value <= 70 ? 3 : 4;
            lblCotTX.Text = "Cần " + so + " điểm thường xuyên mỗi học kỳ";
        }

        private void dgvMon_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataRow r = ((DataRowView)dgvMon.Rows[e.RowIndex].DataBoundItem).Row;
            maDangChon = (string)r["MaMH"];
            txtMaMH.Text = maDangChon;
            txtMaMH.ReadOnly = true;
            txtTenMH.Text = (string)r["TenMH"];
            numSoTiet.Value = (int)r["SoTiet"];
        }

        private bool DuLieuHopLe()
        {
            string loi = "";
            if (!KiemTra.MaHopLe(txtMaMH.Text.Trim())) loi = "Mã môn gồm 1 - 10 chữ cái không dấu hoặc chữ số.";
            else if (txtTenMH.Text.Trim() == "") loi = "Vui lòng nhập tên môn học.";
            if (loi != "") HopThoai.Nhac(loi);
            return loi == "";
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (maDangChon != "")
            {
                HopThoai.Nhac("Đang chọn môn " + maDangChon + ". Bấm Làm mới trước khi thêm môn khác.");
                return;
            }
            if (!DuLieuHopLe()) return;
            try
            {
                Db.Lenh("INSERT INTO MONHOC (MaMH, TenMH, SoTiet) VALUES (@ma, @ten, @tiet)",
                    Db.P("@ma", txtMaMH.Text.Trim().ToUpperInvariant()), Db.P("@ten", txtTenMH.Text.Trim()), Db.P("@tiet", (int)numSoTiet.Value));
                HopThoai.Bao("Đã thêm môn " + txtTenMH.Text.Trim() + ".");
                btnLamMoi_Click(sender, e);
            }
            catch (Exception ex) { HopThoai.Loi(ex); }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!DaChon() || !DuLieuHopLe()) return;
            try
            {
                // Giảm số tiết làm giảm số cột điểm: phải không còn điểm ở cột bị bỏ
                int tiet = (int)numSoTiet.Value;
                int cot = tiet <= 35 ? 2 : tiet <= 70 ? 3 : 4;
                int du = Convert.ToInt32(Db.GiaTri("SELECT COUNT(*) FROM DIEM WHERE MaMH = @ma AND MaLoai = 'TX' AND LanThu > @cot",
                    Db.P("@ma", maDangChon), Db.P("@cot", cot)));
                if (du > 0)
                {
                    HopThoai.Nhac("Với " + tiet + " tiết, môn này chỉ còn " + cot + " cột điểm thường xuyên, "
                        + "nhưng đang có " + du + " con điểm ở các cột sau. Hãy xóa các điểm đó trước.");
                    return;
                }
                Db.Lenh("UPDATE MONHOC SET TenMH = @ten, SoTiet = @tiet WHERE MaMH = @ma",
                    Db.P("@ma", maDangChon), Db.P("@ten", txtTenMH.Text.Trim()), Db.P("@tiet", tiet));
                HopThoai.Bao("Đã cập nhật môn " + maDangChon + ".");
                btnLamMoi_Click(sender, e);
            }
            catch (Exception ex) { HopThoai.Loi(ex); }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (!DaChon() || !HopThoai.Hoi("Xóa môn " + txtTenMH.Text + "?")) return;
            try
            {
                Db.Lenh("DELETE FROM MONHOC WHERE MaMH = @ma", Db.P("@ma", maDangChon));
                HopThoai.Bao("Đã xóa môn " + maDangChon + ".");
                btnLamMoi_Click(sender, e);
            }
            catch (Exception ex) { HopThoai.Loi(ex); }
        }

        private bool DaChon()
        {
            if (maDangChon == "") HopThoai.Nhac("Hãy bấm chọn một môn trong danh sách trước.");
            return maDangChon != "";
        }
    }
}
