using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace QLDiemHocSinh
{
    public partial class FrmNhapDiem : Form
    {
        // Các cột điểm trên lưới: TX1..TX4, GK1, CK1 = mã loại + lần thứ
        private static readonly string[] CotDiem = { "TX1", "TX2", "TX3", "TX4", "GK1", "CK1" };

        private readonly Dictionary<string, int> heSo = new Dictionary<string, int>();
        private int soCotTX = 4;
        private string lopDangMo = "", monDangMo = "";
        private int kyDangMo;
        private bool daSua, dangNap;

        public FrmNhapDiem()
        {
            InitializeComponent();
            GiaoDien.BieuTuong(this);
            GiaoDien.Luoi(dgvDiem, true);
            GiaoDien.ThemCot(dgvDiem, "MaHS", "Mã HS", 80, true, false);
            GiaoDien.ThemCot(dgvDiem, "HoTen", "Họ và tên", 200, true, false);
            for (int i = 1; i <= 4; i++) GiaoDien.ThemCot(dgvDiem, "TX" + i, "TX " + i, 72, false, true);
            GiaoDien.ThemCot(dgvDiem, "GK1", "Giữa kỳ", 85, false, true);
            GiaoDien.ThemCot(dgvDiem, "CK1", "Cuối kỳ", 85, false, true);
            GiaoDien.ThemCot(dgvDiem, "TB", "TB môn", 85, true, true);
            dgvDiem.Columns["TB"].DefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            GiaoDien.CotGian(dgvDiem, "HoTen");
        }

        private void FrmNhapDiem_Load(object sender, EventArgs e)
        {
            try
            {
                foreach (DataRow r in Db.Bang("SELECT MaLoai, HeSo FROM LOAIDIEM").Rows)
                    heSo[(string)r["MaLoai"]] = (int)r["HeSo"];
                lblCongThuc.Text = "Trọng số: thường xuyên x" + heSo["TX"] + ", giữa kỳ x" + heSo["GK"] + ", cuối kỳ x" + heSo["CK"]
                    + ".  Điểm từ 0 đến 10, tối đa một chữ số thập phân.";
                dangNap = true;
                cboHocKy.SelectedIndex = 0;
                GiaoDien.NapLop(cboLop, false);
                NapMon();
                dangNap = false;
                MoBangDiem();
            }
            catch (Exception ex) { HopThoai.Loi(ex); }
        }

        // Chỉ liệt kê các môn mà lớp đang chọn có học
        private void NapMon()
        {
            cboMon.DisplayMember = "TenMH";
            cboMon.ValueMember = "MaMH";
            cboMon.DataSource = Db.Bang(@"SELECT m.MaMH, m.TenMH, m.SoCotTX FROM vw_MonHoc m
                INNER JOIN LOP_MONHOC l ON l.MaMH = m.MaMH WHERE l.MaLop = @lop ORDER BY m.TenMH",
                Db.P("@lop", Convert.ToString(cboLop.SelectedValue)));
        }

        private void ChonLai(object sender, EventArgs e)
        {
            if (dangNap) return;
            if (daSua && !HopThoai.Hoi("Bảng điểm đang mở có thay đổi chưa lưu. Bỏ các thay đổi đó?"))
            {
                // Trả ComboBox về bảng điểm đang mở
                dangNap = true;
                cboLop.SelectedValue = lopDangMo;
                NapMon();
                cboMon.SelectedValue = monDangMo;
                cboHocKy.SelectedIndex = kyDangMo - 1;
                dangNap = false;
                return;
            }
            try
            {
                if (sender == cboLop)
                {
                    dangNap = true;
                    NapMon();
                    dangNap = false;
                }
                MoBangDiem();
            }
            catch (Exception ex) { dangNap = false; HopThoai.Loi(ex); }
        }

        private void MoBangDiem()
        {
            dgvDiem.Rows.Clear();
            daSua = false;
            if (cboLop.SelectedValue == null || cboMon.SelectedValue == null)
            {
                lblTinhTrang.Text = "Lớp này chưa được phân môn học";
                lopDangMo = monDangMo = "";
                return;
            }
            lopDangMo = (string)cboLop.SelectedValue;
            monDangMo = (string)cboMon.SelectedValue;
            kyDangMo = cboHocKy.SelectedIndex + 1;
            soCotTX = (int)((DataRowView)cboMon.SelectedItem)["SoCotTX"];
            for (int i = 1; i <= 4; i++) dgvDiem.Columns["TX" + i].Visible = i <= soCotTX;

            Dictionary<string, DataGridViewRow> dong = new Dictionary<string, DataGridViewRow>();
            foreach (DataRow r in Db.Bang("SELECT MaHS, HoTen FROM HOCSINH WHERE MaLop = @lop ORDER BY MaHS", Db.P("@lop", lopDangMo)).Rows)
            {
                int i = dgvDiem.Rows.Add(r["MaHS"], r["HoTen"]);
                dong[(string)r["MaHS"]] = dgvDiem.Rows[i];
            }
            foreach (DataRow r in Db.Bang(@"SELECT d.MaHS, d.MaLoai, d.LanThu, d.Diem FROM DIEM d
                    INNER JOIN HOCSINH h ON h.MaHS = d.MaHS
                    WHERE h.MaLop = @lop AND d.MaMH = @mon AND d.HocKy = @ky",
                    Db.P("@lop", lopDangMo), Db.P("@mon", monDangMo), Db.P("@ky", kyDangMo)).Rows)
                dong[(string)r["MaHS"]].Cells[(string)r["MaLoai"] + r["LanThu"]].Value = ((decimal)r["Diem"]).ToString("0.0");
            foreach (DataGridViewRow r in dgvDiem.Rows) TinhTB(r);
            CapNhatTinhTrang();
        }

        // Tính ngay trên lưới để người nhập thấy kết quả; số chính thức do view trong CSDL tính
        private void TinhTB(DataGridViewRow r)
        {
            decimal tong = 0;
            int tongHeSo = 0;
            bool du = true;
            foreach (string cot in CotDiem)
            {
                if (!dgvDiem.Columns[cot].Visible) continue;
                decimal? d;
                if (!KiemTra.DocDiem(r.Cells[cot].Value, out d) || d == null) { du = false; continue; }
                int hs = heSo[cot.Substring(0, 2)];
                tong += d.Value * hs;
                tongHeSo += hs;
            }
            r.Cells["TB"].Value = du ? KiemTra.LamTron(tong / tongHeSo).ToString("0.0") : "";
            r.Cells["TB"].Style.ForeColor = du && tong / tongHeSo < 5 ? GiaoDien.Do : GiaoDien.Chinh;
        }

        private void CapNhatTinhTrang()
        {
            int du = 0;
            foreach (DataGridViewRow r in dgvDiem.Rows) if (KiemTra.Chuoi(r.Cells["TB"].Value) != "") du++;
            lblTinhTrang.Text = "Đủ điểm: " + du + "/" + dgvDiem.Rows.Count + " học sinh" + (daSua ? "   (có thay đổi chưa lưu)" : "");
            lblTinhTrang.ForeColor = daSua ? GiaoDien.Cam : GiaoDien.Chu;
        }

        private void dgvDiem_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            if (dgvDiem.Columns[e.ColumnIndex].ReadOnly || !dgvDiem.IsCurrentCellInEditMode) return;
            decimal? d;
            if (KiemTra.DocDiem(e.FormattedValue, out d)) return;
            e.Cancel = true;
            HopThoai.Nhac("Điểm phải là số từ 0 đến 10, tối đa một chữ số thập phân. Ví dụ: 7,5");
        }

        private void dgvDiem_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            DataGridViewCell o = dgvDiem.Rows[e.RowIndex].Cells[e.ColumnIndex];
            decimal? d;
            KiemTra.DocDiem(o.Value, out d);
            o.Value = d == null ? "" : d.Value.ToString("0.0");
            daSua = true;
            TinhTB(dgvDiem.Rows[e.RowIndex]);
            CapNhatTinhTrang();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            dgvDiem.EndEdit();
            if (!daSua)
            {
                HopThoai.Nhac("Bảng điểm chưa có thay đổi nào.");
                return;
            }
            try
            {
                // Cả bảng điểm được lưu trong một giao dịch
                Db.GiaoDich(gd =>
                {
                    foreach (DataGridViewRow r in dgvDiem.Rows)
                        foreach (string cot in CotDiem)
                        {
                            if (!dgvDiem.Columns[cot].Visible) continue;
                            decimal? d;
                            if (!KiemTra.DocDiem(r.Cells[cot].Value, out d))
                                throw new InvalidOperationException("điểm không hợp lệ ở học sinh " + r.Cells["HoTen"].Value);
                            LuuMotDiem(gd, (string)r.Cells["MaHS"].Value, cot.Substring(0, 2), int.Parse(cot.Substring(2)), d);
                        }
                });
                MoBangDiem();
                HopThoai.Bao("Đã lưu bảng điểm.");
            }
            catch (Exception ex) { HopThoai.Loi(ex); }
        }

        // Ô trống thì xóa điểm; có điểm thì cập nhật, chưa có dòng nào thì thêm mới
        private void LuuMotDiem(GiaoDichSql gd, string maHS, string loai, int lan, decimal? diem)
        {
            const string dieuKien = " WHERE MaHS = @hs AND MaMH = @mon AND HocKy = @ky AND MaLoai = @loai AND LanThu = @lan";
            if (diem == null)
            {
                gd.Lenh("DELETE FROM DIEM" + dieuKien, Db.P("@hs", maHS), Db.P("@mon", monDangMo),
                    Db.P("@ky", kyDangMo), Db.P("@loai", loai), Db.P("@lan", lan));
                return;
            }
            int n = gd.Lenh("UPDATE DIEM SET Diem = @d" + dieuKien, Db.P("@d", diem), Db.P("@hs", maHS), Db.P("@mon", monDangMo),
                Db.P("@ky", kyDangMo), Db.P("@loai", loai), Db.P("@lan", lan));
            if (n == 0)
                gd.Lenh("INSERT INTO DIEM (MaHS, MaMH, HocKy, MaLoai, LanThu, Diem) VALUES (@hs, @mon, @ky, @loai, @lan, @d)",
                    Db.P("@d", diem), Db.P("@hs", maHS), Db.P("@mon", monDangMo),
                    Db.P("@ky", kyDangMo), Db.P("@loai", loai), Db.P("@lan", lan));
        }

        private void btnXuat_Click(object sender, EventArgs e)
        {
            GiaoDien.XuatCsv(dgvDiem, "Diem_" + lopDangMo + "_" + monDangMo + "_HK" + kyDangMo);
        }

        private void FrmNhapDiem_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (daSua && !HopThoai.Hoi("Có thay đổi chưa lưu. Đóng và bỏ các thay đổi đó?")) e.Cancel = true;
        }
    }
}
