namespace QLDiemHocSinh
{
    partial class FrmHocSinh
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlDau = new System.Windows.Forms.Panel();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.lblMa = new System.Windows.Forms.Label();
            this.txtMaHS = new System.Windows.Forms.TextBox();
            this.lblTen = new System.Windows.Forms.Label();
            this.txtHoTen = new System.Windows.Forms.TextBox();
            this.lblNS = new System.Windows.Forms.Label();
            this.dtpNgaySinh = new System.Windows.Forms.DateTimePicker();
            this.lblGT = new System.Windows.Forms.Label();
            this.cboGioiTinh = new System.Windows.Forms.ComboBox();
            this.lblLop = new System.Windows.Forms.Label();
            this.cboLop = new System.Windows.Forms.ComboBox();
            this.lblDT = new System.Windows.Forms.Label();
            this.cboDanToc = new System.Windows.Forms.ComboBox();
            this.lblDC = new System.Windows.Forms.Label();
            this.txtDiaChi = new System.Windows.Forms.TextBox();
            this.lblSDT = new System.Windows.Forms.Label();
            this.txtDienThoai = new System.Windows.Forms.TextBox();
            this.lblPH = new System.Windows.Forms.Label();
            this.txtPhuHuynh = new System.Windows.Forms.TextBox();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.picAnh = new System.Windows.Forms.PictureBox();
            this.lblChuaCoAnh = new System.Windows.Forms.Label();
            this.btnChonAnh = new System.Windows.Forms.Button();
            this.lblTim = new System.Windows.Forms.Label();
            this.txtTim = new System.Windows.Forms.TextBox();
            this.lblLocLop = new System.Windows.Forms.Label();
            this.cboLocLop = new System.Windows.Forms.ComboBox();
            this.btnTim = new System.Windows.Forms.Button();
            this.lblKetQua = new System.Windows.Forms.Label();
            this.dgvHocSinh = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.picAnh)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHocSinh)).BeginInit();
            this.pnlDau.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlDau
            // 
            this.pnlDau.Controls.Add(this.lblTieuDe);
            this.pnlDau.BackColor = System.Drawing.Color.FromArgb(30, 92, 74);
            this.pnlDau.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlDau.Location = new System.Drawing.Point(0, 0);
            this.pnlDau.Name = "pnlDau";
            this.pnlDau.Size = new System.Drawing.Size(1100, 54);
            this.pnlDau.TabIndex = 0;
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.ForeColor = System.Drawing.Color.White;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.Location = new System.Drawing.Point(18, 12);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(600, 30);
            this.lblTieuDe.TabIndex = 1;
            this.lblTieuDe.Text = "Hồ sơ học sinh";
            // 
            // lblMa
            // 
            this.lblMa.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblMa.Location = new System.Drawing.Point(20, 70);
            this.lblMa.Name = "lblMa";
            this.lblMa.Size = new System.Drawing.Size(92, 24);
            this.lblMa.TabIndex = 2;
            this.lblMa.Text = "Mã HS *";
            // 
            // txtMaHS
            // 
            this.txtMaHS.MaxLength = 10;
            this.txtMaHS.Location = new System.Drawing.Point(112, 70);
            this.txtMaHS.Name = "txtMaHS";
            this.txtMaHS.Size = new System.Drawing.Size(250, 25);
            this.txtMaHS.TabIndex = 3;
            // 
            // lblTen
            // 
            this.lblTen.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTen.Location = new System.Drawing.Point(20, 106);
            this.lblTen.Name = "lblTen";
            this.lblTen.Size = new System.Drawing.Size(92, 24);
            this.lblTen.TabIndex = 4;
            this.lblTen.Text = "Họ và tên *";
            // 
            // txtHoTen
            // 
            this.txtHoTen.MaxLength = 100;
            this.txtHoTen.Location = new System.Drawing.Point(112, 106);
            this.txtHoTen.Name = "txtHoTen";
            this.txtHoTen.Size = new System.Drawing.Size(250, 25);
            this.txtHoTen.TabIndex = 5;
            // 
            // lblNS
            // 
            this.lblNS.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblNS.Location = new System.Drawing.Point(20, 142);
            this.lblNS.Name = "lblNS";
            this.lblNS.Size = new System.Drawing.Size(92, 24);
            this.lblNS.TabIndex = 6;
            this.lblNS.Text = "Ngày sinh *";
            // 
            // dtpNgaySinh
            // 
            this.dtpNgaySinh.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNgaySinh.CustomFormat = "dd/MM/yyyy";
            this.dtpNgaySinh.Location = new System.Drawing.Point(112, 142);
            this.dtpNgaySinh.Name = "dtpNgaySinh";
            this.dtpNgaySinh.Size = new System.Drawing.Size(250, 25);
            this.dtpNgaySinh.TabIndex = 7;
            // 
            // lblGT
            // 
            this.lblGT.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblGT.Location = new System.Drawing.Point(20, 178);
            this.lblGT.Name = "lblGT";
            this.lblGT.Size = new System.Drawing.Size(92, 24);
            this.lblGT.TabIndex = 8;
            this.lblGT.Text = "Giới tính *";
            // 
            // cboGioiTinh
            // 
            this.cboGioiTinh.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboGioiTinh.Items.AddRange(new object[] {
            "Nam",
            "Nữ"});
            this.cboGioiTinh.Location = new System.Drawing.Point(112, 178);
            this.cboGioiTinh.Name = "cboGioiTinh";
            this.cboGioiTinh.Size = new System.Drawing.Size(250, 25);
            this.cboGioiTinh.TabIndex = 9;
            // 
            // lblLop
            // 
            this.lblLop.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblLop.Location = new System.Drawing.Point(20, 214);
            this.lblLop.Name = "lblLop";
            this.lblLop.Size = new System.Drawing.Size(92, 24);
            this.lblLop.TabIndex = 10;
            this.lblLop.Text = "Lớp *";
            // 
            // cboLop
            // 
            this.cboLop.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLop.Location = new System.Drawing.Point(112, 214);
            this.cboLop.Name = "cboLop";
            this.cboLop.Size = new System.Drawing.Size(250, 25);
            this.cboLop.TabIndex = 11;
            // 
            // lblDT
            // 
            this.lblDT.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblDT.Location = new System.Drawing.Point(390, 70);
            this.lblDT.Name = "lblDT";
            this.lblDT.Size = new System.Drawing.Size(92, 24);
            this.lblDT.TabIndex = 12;
            this.lblDT.Text = "Dân tộc *";
            // 
            // cboDanToc
            // 
            this.cboDanToc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;
            this.cboDanToc.Items.AddRange(new object[] {
            "Kinh",
            "Mường",
            "Dao",
            "Tày",
            "Thái",
            "Nùng",
            "Hoa",
            "Khơ Me",
            "H'Mông"});
            this.cboDanToc.Location = new System.Drawing.Point(482, 70);
            this.cboDanToc.Name = "cboDanToc";
            this.cboDanToc.Size = new System.Drawing.Size(380, 25);
            this.cboDanToc.TabIndex = 13;
            // 
            // lblDC
            // 
            this.lblDC.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblDC.Location = new System.Drawing.Point(390, 106);
            this.lblDC.Name = "lblDC";
            this.lblDC.Size = new System.Drawing.Size(92, 24);
            this.lblDC.TabIndex = 14;
            this.lblDC.Text = "Địa chỉ";
            // 
            // txtDiaChi
            // 
            this.txtDiaChi.MaxLength = 200;
            this.txtDiaChi.Location = new System.Drawing.Point(482, 106);
            this.txtDiaChi.Name = "txtDiaChi";
            this.txtDiaChi.Size = new System.Drawing.Size(380, 25);
            this.txtDiaChi.TabIndex = 15;
            // 
            // lblSDT
            // 
            this.lblSDT.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblSDT.Location = new System.Drawing.Point(390, 142);
            this.lblSDT.Name = "lblSDT";
            this.lblSDT.Size = new System.Drawing.Size(92, 24);
            this.lblSDT.TabIndex = 16;
            this.lblSDT.Text = "Điện thoại";
            // 
            // txtDienThoai
            // 
            this.txtDienThoai.MaxLength = 10;
            this.txtDienThoai.Location = new System.Drawing.Point(482, 142);
            this.txtDienThoai.Name = "txtDienThoai";
            this.txtDienThoai.Size = new System.Drawing.Size(380, 25);
            this.txtDienThoai.TabIndex = 17;
            // 
            // lblPH
            // 
            this.lblPH.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblPH.Location = new System.Drawing.Point(390, 178);
            this.lblPH.Name = "lblPH";
            this.lblPH.Size = new System.Drawing.Size(92, 24);
            this.lblPH.TabIndex = 18;
            this.lblPH.Text = "Phụ huynh";
            // 
            // txtPhuHuynh
            // 
            this.txtPhuHuynh.MaxLength = 100;
            this.txtPhuHuynh.Location = new System.Drawing.Point(482, 178);
            this.txtPhuHuynh.Name = "txtPhuHuynh";
            this.txtPhuHuynh.Size = new System.Drawing.Size(380, 25);
            this.txtPhuHuynh.TabIndex = 19;
            // 
            // btnThem
            // 
            this.btnThem.BackColor = System.Drawing.Color.FromArgb(30, 92, 74);
            this.btnThem.ForeColor = System.Drawing.Color.White;
            this.btnThem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThem.UseVisualStyleBackColor = false;
            this.btnThem.Location = new System.Drawing.Point(482, 212);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(90, 32);
            this.btnThem.TabIndex = 20;
            this.btnThem.Text = "Thêm";
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // btnSua
            // 
            this.btnSua.BackColor = System.Drawing.Color.FromArgb(232, 241, 237);
            this.btnSua.ForeColor = System.Drawing.Color.FromArgb(30, 92, 74);
            this.btnSua.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSua.UseVisualStyleBackColor = false;
            this.btnSua.Location = new System.Drawing.Point(579, 212);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(90, 32);
            this.btnSua.TabIndex = 21;
            this.btnSua.Text = "Sửa";
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.BackColor = System.Drawing.Color.FromArgb(250, 235, 233);
            this.btnXoa.ForeColor = System.Drawing.Color.FromArgb(176, 46, 38);
            this.btnXoa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoa.UseVisualStyleBackColor = false;
            this.btnXoa.Location = new System.Drawing.Point(676, 212);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(90, 32);
            this.btnXoa.TabIndex = 22;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.BackColor = System.Drawing.Color.FromArgb(232, 241, 237);
            this.btnLamMoi.ForeColor = System.Drawing.Color.FromArgb(30, 92, 74);
            this.btnLamMoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLamMoi.UseVisualStyleBackColor = false;
            this.btnLamMoi.Location = new System.Drawing.Point(773, 212);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(90, 32);
            this.btnLamMoi.TabIndex = 23;
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            // 
            // picAnh
            // 
            this.picAnh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.picAnh.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picAnh.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picAnh.Location = new System.Drawing.Point(900, 70);
            this.picAnh.Name = "picAnh";
            this.picAnh.Size = new System.Drawing.Size(132, 140);
            this.picAnh.TabIndex = 24;
            // 
            // lblChuaCoAnh
            // 
            this.lblChuaCoAnh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblChuaCoAnh.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblChuaCoAnh.ForeColor = System.Drawing.Color.Gray;
            this.lblChuaCoAnh.Location = new System.Drawing.Point(901, 126);
            this.lblChuaCoAnh.Name = "lblChuaCoAnh";
            this.lblChuaCoAnh.Size = new System.Drawing.Size(130, 24);
            this.lblChuaCoAnh.TabIndex = 25;
            this.lblChuaCoAnh.Text = "Chưa có ảnh";
            // 
            // btnChonAnh
            // 
            this.btnChonAnh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnChonAnh.BackColor = System.Drawing.Color.FromArgb(232, 241, 237);
            this.btnChonAnh.ForeColor = System.Drawing.Color.FromArgb(30, 92, 74);
            this.btnChonAnh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnChonAnh.UseVisualStyleBackColor = false;
            this.btnChonAnh.Location = new System.Drawing.Point(900, 216);
            this.btnChonAnh.Name = "btnChonAnh";
            this.btnChonAnh.Size = new System.Drawing.Size(132, 32);
            this.btnChonAnh.TabIndex = 26;
            this.btnChonAnh.Text = "Chọn ảnh";
            this.btnChonAnh.Click += new System.EventHandler(this.btnChonAnh_Click);
            // 
            // lblTim
            // 
            this.lblTim.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTim.Location = new System.Drawing.Point(20, 266);
            this.lblTim.Name = "lblTim";
            this.lblTim.Size = new System.Drawing.Size(72, 24);
            this.lblTim.TabIndex = 27;
            this.lblTim.Text = "Tìm kiếm";
            // 
            // txtTim
            // 
            this.txtTim.MaxLength = 50;
            this.txtTim.Location = new System.Drawing.Point(92, 266);
            this.txtTim.Name = "txtTim";
            this.txtTim.Size = new System.Drawing.Size(300, 25);
            this.txtTim.TabIndex = 28;
            // 
            // lblLocLop
            // 
            this.lblLocLop.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblLocLop.Location = new System.Drawing.Point(410, 266);
            this.lblLocLop.Name = "lblLocLop";
            this.lblLocLop.Size = new System.Drawing.Size(36, 24);
            this.lblLocLop.TabIndex = 29;
            this.lblLocLop.Text = "Lớp";
            // 
            // cboLocLop
            // 
            this.cboLocLop.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLocLop.Location = new System.Drawing.Point(448, 266);
            this.cboLocLop.Name = "cboLocLop";
            this.cboLocLop.Size = new System.Drawing.Size(170, 25);
            this.cboLocLop.TabIndex = 30;
            this.cboLocLop.SelectedIndexChanged += new System.EventHandler(this.cboLocLop_SelectedIndexChanged);
            // 
            // btnTim
            // 
            this.btnTim.BackColor = System.Drawing.Color.FromArgb(30, 92, 74);
            this.btnTim.ForeColor = System.Drawing.Color.White;
            this.btnTim.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTim.UseVisualStyleBackColor = false;
            this.btnTim.Location = new System.Drawing.Point(634, 262);
            this.btnTim.Name = "btnTim";
            this.btnTim.Size = new System.Drawing.Size(90, 32);
            this.btnTim.TabIndex = 31;
            this.btnTim.Text = "Tìm";
            this.btnTim.Click += new System.EventHandler(this.btnTim_Click);
            // 
            // lblKetQua
            // 
            this.lblKetQua.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblKetQua.Location = new System.Drawing.Point(744, 266);
            this.lblKetQua.Name = "lblKetQua";
            this.lblKetQua.Size = new System.Drawing.Size(300, 24);
            this.lblKetQua.TabIndex = 32;
            this.lblKetQua.Text = "";
            // 
            // dgvHocSinh
            // 
            this.dgvHocSinh.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right) | System.Windows.Forms.AnchorStyles.Bottom)));
            this.dgvHocSinh.Location = new System.Drawing.Point(20, 304);
            this.dgvHocSinh.Name = "dgvHocSinh";
            this.dgvHocSinh.Size = new System.Drawing.Size(1060, 356);
            this.dgvHocSinh.TabIndex = 33;
            this.dgvHocSinh.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvHocSinh_CellClick);
            // 
            // FrmHocSinh
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1100, 680);
            this.Controls.Add(this.dgvHocSinh);
            this.Controls.Add(this.lblKetQua);
            this.Controls.Add(this.btnTim);
            this.Controls.Add(this.cboLocLop);
            this.Controls.Add(this.lblLocLop);
            this.Controls.Add(this.txtTim);
            this.Controls.Add(this.lblTim);
            this.Controls.Add(this.btnChonAnh);
            this.Controls.Add(this.lblChuaCoAnh);
            this.Controls.Add(this.picAnh);
            this.Controls.Add(this.btnLamMoi);
            this.Controls.Add(this.btnXoa);
            this.Controls.Add(this.btnSua);
            this.Controls.Add(this.btnThem);
            this.Controls.Add(this.txtPhuHuynh);
            this.Controls.Add(this.lblPH);
            this.Controls.Add(this.txtDienThoai);
            this.Controls.Add(this.lblSDT);
            this.Controls.Add(this.txtDiaChi);
            this.Controls.Add(this.lblDC);
            this.Controls.Add(this.cboDanToc);
            this.Controls.Add(this.lblDT);
            this.Controls.Add(this.cboLop);
            this.Controls.Add(this.lblLop);
            this.Controls.Add(this.cboGioiTinh);
            this.Controls.Add(this.lblGT);
            this.Controls.Add(this.dtpNgaySinh);
            this.Controls.Add(this.lblNS);
            this.Controls.Add(this.txtHoTen);
            this.Controls.Add(this.lblTen);
            this.Controls.Add(this.txtMaHS);
            this.Controls.Add(this.lblMa);
            this.Controls.Add(this.pnlDau);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular);
            this.ForeColor = System.Drawing.Color.FromArgb(38, 50, 46);
            this.MinimumSize = new System.Drawing.Size(1116, 719);
            this.Name = "FrmHocSinh";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Hồ sơ học sinh";
            this.Load += new System.EventHandler(this.FrmHocSinh_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picAnh)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHocSinh)).EndInit();
            this.pnlDau.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlDau;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblMa;
        private System.Windows.Forms.TextBox txtMaHS;
        private System.Windows.Forms.Label lblTen;
        private System.Windows.Forms.TextBox txtHoTen;
        private System.Windows.Forms.Label lblNS;
        private System.Windows.Forms.DateTimePicker dtpNgaySinh;
        private System.Windows.Forms.Label lblGT;
        private System.Windows.Forms.ComboBox cboGioiTinh;
        private System.Windows.Forms.Label lblLop;
        private System.Windows.Forms.ComboBox cboLop;
        private System.Windows.Forms.Label lblDT;
        private System.Windows.Forms.ComboBox cboDanToc;
        private System.Windows.Forms.Label lblDC;
        private System.Windows.Forms.TextBox txtDiaChi;
        private System.Windows.Forms.Label lblSDT;
        private System.Windows.Forms.TextBox txtDienThoai;
        private System.Windows.Forms.Label lblPH;
        private System.Windows.Forms.TextBox txtPhuHuynh;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.PictureBox picAnh;
        private System.Windows.Forms.Label lblChuaCoAnh;
        private System.Windows.Forms.Button btnChonAnh;
        private System.Windows.Forms.Label lblTim;
        private System.Windows.Forms.TextBox txtTim;
        private System.Windows.Forms.Label lblLocLop;
        private System.Windows.Forms.ComboBox cboLocLop;
        private System.Windows.Forms.Button btnTim;
        private System.Windows.Forms.Label lblKetQua;
        private System.Windows.Forms.DataGridView dgvHocSinh;
    }
}
