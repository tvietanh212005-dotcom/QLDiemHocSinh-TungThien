using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace QLDiemHocSinh
{
    public partial class FrmLop : Form
    {
        private string maDangChon = "";

        public FrmLop()
        {
            InitializeComponent();
            GiaoDien.BieuTuong(this);
            GiaoDien.Luoi(dgvLop, false);
        }

        private void FrmLop_Load(object sender, EventArgs e)
        {
            try
            {
                clbMon.DisplayMember = "TenMH";
                foreach (DataRowView r in Db.Bang("SELECT MaMH, TenMH FROM MONHOC ORDER BY TenMH").DefaultView)
                    clbMon.Items.Add(r);
                LamMoi();
            }
            catch (Exception ex) { HopThoai.Loi(ex); }
        }

        private void NapLuoi()
        {
            dgvLop.DataSource = Db.Bang(@"
                SELECT l.MaLop, l.TenLop, l.Khoi, l.GVCN, l.PhongHoc,
                       (SELECT COUNT(*) FROM LOP_MONHOC m WHERE m.MaLop = l.MaLop) AS SoMon,
                       (SELECT COUNT(*) FROM HOCSINH h WHERE h.MaLop = l.MaLop) AS SiSo
                FROM LOP l
                WHERE l.MaLop LIKE @tu ESCAPE '\' OR l.TenLop LIKE @tu ESCAPE '\' OR l.GVCN LIKE @tu ESCAPE '\'
                ORDER BY l.Khoi, l.MaLop", Db.P("@tu", KiemTra.MauLike(txtTim.Text)));
            GiaoDien.Cot(dgvLop, "MaLop", "Mã lớp", 90);
            GiaoDien.Cot(dgvLop, "TenLop", "Tên lớp", 130);
            GiaoDien.Cot(dgvLop, "Khoi", "Khối", 70, true);
            GiaoDien.Cot(dgvLop, "GVCN", "Giáo viên chủ nhiệm", 200);
            GiaoDien.Cot(dgvLop, "PhongHoc", "Phòng học", 100, true);
            GiaoDien.Cot(dgvLop, "SoMon", "Số môn học", 105, true);
            GiaoDien.Cot(dgvLop, "SiSo", "Sĩ số", 75, true);
            GiaoDien.CotGian(dgvLop, "GVCN");
            dgvLop.ClearSelection();
        }

        private void LamMoi()
        {
            maDangChon = "";
            txtMaLop.Clear();
            txtMaLop.ReadOnly = false;
            txtTenLop.Clear();
            cboKhoi.SelectedIndex = 0;
            txtGVCN.Clear();
            txtPhong.Clear();
            DanhDauMon(new HashSet<string>());
            NapLuoi();
            txtMaLop.Focus();
        }

        private void DanhDauMon(HashSet<string> mon)
        {
            for (int i = 0; i < clbMon.Items.Count; i++)
                clbMon.SetItemChecked(i, mon.Contains((string)((DataRowView)clbMon.Items[i])["MaMH"]));
            lblSoMon.Text = "Số môn học đã chọn: " + clbMon.CheckedItems.Count;
        }

        // ItemCheck chạy TRƯỚC khi ô được đổi nên phải tự cộng, trừ 1
        private void clbMon_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            int so = clbMon.CheckedItems.Count;
            if (e.NewValue != e.CurrentValue) so += e.NewValue == CheckState.Checked ? 1 : -1;
            lblSoMon.Text = "Số môn học đã chọn: " + so;
        }

        private void dgvLop_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            try
            {
                DataRow r = ((DataRowView)dgvLop.Rows[e.RowIndex].DataBoundItem).Row;
                maDangChon = (string)r["MaLop"];
                txtMaLop.Text = maDangChon;
                txtMaLop.ReadOnly = true;
                txtTenLop.Text = (string)r["TenLop"];
                cboKhoi.Text = r["Khoi"].ToString();
                txtGVCN.Text = KiemTra.Chuoi(r["GVCN"]);
                txtPhong.Text = KiemTra.Chuoi(r["PhongHoc"]);
                HashSet<string> mon = new HashSet<string>();
                foreach (DataRow m in Db.Bang("SELECT MaMH FROM LOP_MONHOC WHERE MaLop = @ma", Db.P("@ma", maDangChon)).Rows)
                    mon.Add((string)m["MaMH"]);
                DanhDauMon(mon);
            }
            catch (Exception ex) { HopThoai.Loi(ex); }
        }

        private bool DuLieuHopLe()
        {
            string loi = "";
            if (!KiemTra.MaHopLe(txtMaLop.Text.Trim())) loi = "Mã lớp gồm 1 - 10 chữ cái không dấu hoặc chữ số.";
            else if (txtTenLop.Text.Trim() == "") loi = "Vui lòng nhập tên lớp.";
            else if (clbMon.CheckedItems.Count == 0) loi = "Hãy đánh dấu các môn mà lớp học.";
            if (loi != "") HopThoai.Nhac(loi);
            return loi == "";
        }

        // Ghi thông tin lớp và danh sách môn trong cùng một giao dịch
        private void Ghi(string ma, string sqlLop)
        {
            Db.GiaoDich(gd =>
            {
                gd.Lenh(sqlLop, Db.P("@ma", ma), Db.P("@ten", txtTenLop.Text.Trim()), Db.P("@khoi", int.Parse(cboKhoi.Text)),
                    Db.P("@gv", txtGVCN.Text.Trim()), Db.P("@phong", txtPhong.Text.Trim()));
                for (int i = 0; i < clbMon.Items.Count; i++)
                {
                    string mon = (string)((DataRowView)clbMon.Items[i])["MaMH"];
                    if (clbMon.GetItemChecked(i))
                        gd.Lenh(@"INSERT INTO LOP_MONHOC (MaLop, MaMH) SELECT @ma, MaMH FROM MONHOC
                                  WHERE MaMH = @mon AND NOT EXISTS (SELECT 1 FROM LOP_MONHOC WHERE MaLop = @ma AND MaMH = @mon)",
                                Db.P("@ma", ma), Db.P("@mon", mon));
                    else
                        gd.Lenh("DELETE FROM LOP_MONHOC WHERE MaLop = @ma AND MaMH = @mon", Db.P("@ma", ma), Db.P("@mon", mon));
                }
            });
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (maDangChon != "")
            {
                HopThoai.Nhac("Đang chọn lớp " + maDangChon + ". Bấm Làm mới trước khi thêm lớp khác.");
                return;
            }
            if (!DuLieuHopLe()) return;
            try
            {
                Ghi(txtMaLop.Text.Trim().ToUpperInvariant(),
                    "INSERT INTO LOP (MaLop, TenLop, Khoi, GVCN, PhongHoc) VALUES (@ma, @ten, @khoi, @gv, @phong)");
                HopThoai.Bao("Đã thêm " + txtTenLop.Text.Trim() + ".");
                LamMoi();
            }
            catch (Exception ex) { HopThoai.Loi(ex); }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!DaChon() || !DuLieuHopLe()) return;
            try
            {
                Ghi(maDangChon, "UPDATE LOP SET TenLop = @ten, Khoi = @khoi, GVCN = @gv, PhongHoc = @phong WHERE MaLop = @ma");
                HopThoai.Bao("Đã cập nhật lớp " + maDangChon + ".");
                LamMoi();
            }
            catch (Exception ex) { HopThoai.Loi(ex); }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (!DaChon()) return;
            try
            {
                int siSo = Convert.ToInt32(Db.GiaTri("SELECT COUNT(*) FROM HOCSINH WHERE MaLop = @ma", Db.P("@ma", maDangChon)));
                if (siSo > 0)
                {
                    HopThoai.Nhac("Lớp " + maDangChon + " còn " + siSo + " học sinh nên không thể xóa.");
                    return;
                }
                if (!HopThoai.Hoi("Xóa lớp " + maDangChon + "?")) return;
                Db.Lenh("DELETE FROM LOP WHERE MaLop = @ma", Db.P("@ma", maDangChon));
                HopThoai.Bao("Đã xóa lớp " + maDangChon + ".");
                LamMoi();
            }
            catch (Exception ex) { HopThoai.Loi(ex); }
        }

        private bool DaChon()
        {
            if (maDangChon == "") HopThoai.Nhac("Hãy bấm chọn một lớp trong danh sách trước.");
            return maDangChon != "";
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            try { LamMoi(); }
            catch (Exception ex) { HopThoai.Loi(ex); }
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            try { NapLuoi(); }
            catch (Exception ex) { HopThoai.Loi(ex); }
        }
    }
}
