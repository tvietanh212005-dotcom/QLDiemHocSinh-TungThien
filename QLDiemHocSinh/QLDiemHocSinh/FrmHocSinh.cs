using System;
using System.Data;
using System.Windows.Forms;

namespace QLDiemHocSinh
{
    public partial class FrmHocSinh : Form
    {
        private string maDangChon = "";     // rỗng = chưa chọn học sinh nào
        private string anhDangLuu = "";     // tên tệp ảnh đang ghi trong CSDL
        private string anhMoiChon = "";     // đường dẫn ảnh vừa chọn, chưa lưu
        private bool dangNap;

        public FrmHocSinh()
        {
            InitializeComponent();
            GiaoDien.BieuTuong(this);
            GiaoDien.Luoi(dgvHocSinh, false);
        }

        private void FrmHocSinh_Load(object sender, EventArgs e)
        {
            try
            {
                dangNap = true;
                GiaoDien.NapLop(cboLop, false);
                GiaoDien.NapLop(cboLocLop, true);
                dangNap = false;
                LamMoi();
            }
            catch (Exception ex) { HopThoai.Loi(ex); }
        }

        // ---------------------------------------------------------------- đọc và tìm kiếm
        private void NapLuoi()
        {
            DataTable dt = Db.Bang(@"
                SELECT MaHS, HoTen, NgaySinh, GioiTinh, DanToc, DiaChi, DienThoai, PhuHuynh, MaLop, HinhAnh
                FROM HOCSINH
                WHERE (@lop = '' OR MaLop = @lop)
                  AND (MaHS LIKE @tu ESCAPE '\' OR HoTen LIKE @tu ESCAPE '\' OR DiaChi LIKE @tu ESCAPE '\'
                       OR DanToc LIKE @tu ESCAPE '\' OR DienThoai LIKE @tu ESCAPE '\')
                ORDER BY MaHS",
                Db.P("@lop", Convert.ToString(cboLocLop.SelectedValue)),
                Db.P("@tu", KiemTra.MauLike(txtTim.Text)));
            dgvHocSinh.DataSource = dt;
            GiaoDien.Cot(dgvHocSinh, "MaHS", "Mã HS", 75);
            GiaoDien.Cot(dgvHocSinh, "HoTen", "Họ và tên", 165);
            GiaoDien.Cot(dgvHocSinh, "NgaySinh", "Ngày sinh", 95, true, "dd/MM/yyyy");
            GiaoDien.Cot(dgvHocSinh, "GioiTinh", "Giới tính", 80, true);
            GiaoDien.Cot(dgvHocSinh, "DanToc", "Dân tộc", 80);
            GiaoDien.Cot(dgvHocSinh, "DiaChi", "Địa chỉ", 190);
            GiaoDien.Cot(dgvHocSinh, "DienThoai", "Điện thoại", 100);
            GiaoDien.Cot(dgvHocSinh, "PhuHuynh", "Phụ huynh", 140);
            GiaoDien.Cot(dgvHocSinh, "MaLop", "Lớp", 65, true);
            GiaoDien.CotGian(dgvHocSinh, "DiaChi");
            dgvHocSinh.Columns["HinhAnh"].Visible = false;
            dgvHocSinh.ClearSelection();
            lblKetQua.Text = "Tìm thấy " + dt.Rows.Count + " học sinh";
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            try { NapLuoi(); }
            catch (Exception ex) { HopThoai.Loi(ex); }
        }

        private void cboLocLop_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!dangNap) btnTim_Click(sender, e);
        }

        private void LamMoi()
        {
            maDangChon = anhDangLuu = anhMoiChon = "";
            txtMaHS.Text = MaKeTiep();
            txtMaHS.ReadOnly = false;
            txtHoTen.Clear();
            dtpNgaySinh.Value = new DateTime(DateTime.Today.Year - 15, 1, 1);
            cboGioiTinh.SelectedIndex = 0;
            cboDanToc.Text = "Kinh";
            txtDiaChi.Clear();
            txtDienThoai.Clear();
            txtPhuHuynh.Clear();
            HienAnh(null);
            NapLuoi();
            txtHoTen.Focus();
        }

        // Gợi ý mã tiếp theo dạng HS0049; người dùng vẫn sửa được
        private static string MaKeTiep()
        {
            object o = Db.GiaTri("SELECT MAX(MaHS) FROM HOCSINH WHERE MaHS LIKE 'HS[0-9][0-9][0-9][0-9]'");
            string s = KiemTra.Chuoi(o);
            return "HS" + (s == "" ? 1 : int.Parse(s.Substring(2)) + 1).ToString("0000");
        }

        private void HienAnh(string duongDan)
        {
            if (picAnh.Image != null) picAnh.Image.Dispose();
            picAnh.Image = AnhHocSinh.Nap(duongDan);
            lblChuaCoAnh.Visible = picAnh.Image == null;
        }

        private void dgvHocSinh_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataRow r = ((DataRowView)dgvHocSinh.Rows[e.RowIndex].DataBoundItem).Row;
            maDangChon = (string)r["MaHS"];
            anhDangLuu = KiemTra.Chuoi(r["HinhAnh"]);
            anhMoiChon = "";
            txtMaHS.Text = maDangChon;
            txtMaHS.ReadOnly = true;        // mã là khóa chính, không cho sửa
            txtHoTen.Text = (string)r["HoTen"];
            dtpNgaySinh.Value = (DateTime)r["NgaySinh"];
            cboGioiTinh.Text = (string)r["GioiTinh"];
            cboDanToc.Text = (string)r["DanToc"];
            txtDiaChi.Text = KiemTra.Chuoi(r["DiaChi"]);
            txtDienThoai.Text = KiemTra.Chuoi(r["DienThoai"]);
            txtPhuHuynh.Text = KiemTra.Chuoi(r["PhuHuynh"]);
            cboLop.SelectedValue = r["MaLop"];
            HienAnh(anhDangLuu);
        }

        // ---------------------------------------------------------------- thêm, sửa, xóa
        private bool DuLieuHopLe()
        {
            string loi = "";
            if (!KiemTra.MaHopLe(txtMaHS.Text.Trim())) loi = "Mã học sinh gồm 1 - 10 chữ cái không dấu hoặc chữ số.";
            else if (txtHoTen.Text.Trim() == "") loi = "Vui lòng nhập họ tên học sinh.";
            else if (cboDanToc.Text.Trim() == "") loi = "Vui lòng nhập dân tộc.";
            else if (!KiemTra.DienThoaiHopLe(txtDienThoai.Text.Trim())) loi = "Số điện thoại phải có 10 chữ số và bắt đầu bằng 0.";
            else if (cboLop.SelectedValue == null) loi = "Chưa có lớp. Hãy tạo lớp trước ở mục Danh mục, Lớp học.";
            else
            {
                int tuoi = KiemTra.Tuoi(dtpNgaySinh.Value, DateTime.Today);
                if (tuoi < 14 || tuoi > 25) loi = "Ngày sinh cho kết quả " + tuoi + " tuổi, không hợp lệ với học sinh THPT.";
            }
            if (loi != "") HopThoai.Nhac(loi);
            return loi == "";
        }

        private void Ghi(string sql, string anh)
        {
            Db.Lenh(sql,
                Db.P("@ma", txtMaHS.Text.Trim().ToUpperInvariant()),
                Db.P("@ten", txtHoTen.Text.Trim()),
                Db.P("@ns", dtpNgaySinh.Value.Date),
                Db.P("@gt", cboGioiTinh.Text),
                Db.P("@dt", cboDanToc.Text.Trim()),
                Db.P("@dc", RongThanhNull(txtDiaChi.Text)),
                Db.P("@sdt", RongThanhNull(txtDienThoai.Text)),
                Db.P("@ph", RongThanhNull(txtPhuHuynh.Text)),
                Db.P("@anh", RongThanhNull(anh)),
                Db.P("@lop", cboLop.SelectedValue));
        }

        private static string RongThanhNull(string s)
        {
            return s.Trim() == "" ? null : s.Trim();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (maDangChon != "")
            {
                HopThoai.Nhac("Đang chọn học sinh " + maDangChon + ". Bấm Làm mới trước khi thêm học sinh khác.");
                return;
            }
            if (!DuLieuHopLe()) return;
            string anh = "";
            try
            {
                if (anhMoiChon != "") anh = AnhHocSinh.Luu(anhMoiChon, txtMaHS.Text.Trim());
                Ghi(@"INSERT INTO HOCSINH (MaHS, HoTen, NgaySinh, GioiTinh, DanToc, DiaChi, DienThoai, PhuHuynh, HinhAnh, MaLop)
                      VALUES (@ma, @ten, @ns, @gt, @dt, @dc, @sdt, @ph, @anh, @lop)", anh);
                HopThoai.Bao("Đã thêm học sinh " + txtHoTen.Text.Trim() + ".");
                LamMoi();
            }
            catch (Exception ex)
            {
                AnhHocSinh.Xoa(anh);        // ghi CSDL lỗi thì bỏ ảnh vừa chép
                HopThoai.Loi(ex);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!DaChon() || !DuLieuHopLe()) return;
            string anhMoi = "";
            try
            {
                if (anhMoiChon != "") anhMoi = AnhHocSinh.Luu(anhMoiChon, maDangChon);
                Ghi(@"UPDATE HOCSINH SET HoTen = @ten, NgaySinh = @ns, GioiTinh = @gt, DanToc = @dt, DiaChi = @dc,
                             DienThoai = @sdt, PhuHuynh = @ph, HinhAnh = @anh, MaLop = @lop
                      WHERE MaHS = @ma", anhMoi != "" ? anhMoi : anhDangLuu);
                if (anhMoi != "") AnhHocSinh.Xoa(anhDangLuu);
                HopThoai.Bao("Đã cập nhật học sinh " + maDangChon + ".");
                LamMoi();
            }
            catch (Exception ex)
            {
                AnhHocSinh.Xoa(anhMoi);
                HopThoai.Loi(ex);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (!DaChon()) return;
            try
            {
                int soDiem = Convert.ToInt32(Db.GiaTri("SELECT COUNT(*) FROM DIEM WHERE MaHS = @ma", Db.P("@ma", maDangChon)));
                string hoi = "Xóa học sinh " + txtHoTen.Text + " (" + maDangChon + ")?";
                if (soDiem > 0) hoi += "\n\nEm này có " + soDiem + " con điểm. Toàn bộ điểm và kết quả rèn luyện cũng bị xóa, không khôi phục được.";
                if (!HopThoai.Hoi(hoi)) return;
                string ma = maDangChon;
                Db.GiaoDich(gd =>
                {
                    gd.Lenh("DELETE FROM DIEM WHERE MaHS = @ma", Db.P("@ma", ma));
                    gd.Lenh("DELETE FROM RENLUYEN WHERE MaHS = @ma", Db.P("@ma", ma));
                    gd.Lenh("DELETE FROM HOCSINH WHERE MaHS = @ma", Db.P("@ma", ma));
                });
                AnhHocSinh.Xoa(anhDangLuu);
                HopThoai.Bao("Đã xóa học sinh " + ma + ".");
                LamMoi();
            }
            catch (Exception ex) { HopThoai.Loi(ex); }
        }

        private bool DaChon()
        {
            if (maDangChon == "") HopThoai.Nhac("Hãy bấm chọn một học sinh trong danh sách trước.");
            return maDangChon != "";
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            try { LamMoi(); }
            catch (Exception ex) { HopThoai.Loi(ex); }
        }

        private void btnChonAnh_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog hop = new OpenFileDialog())
            {
                hop.Filter = "Ảnh|*.jpg;*.jpeg;*.png;*.bmp";
                if (hop.ShowDialog() != DialogResult.OK) return;
                anhMoiChon = hop.FileName;
                HienAnh(anhMoiChon);
            }
        }
    }
}
