namespace QLDiemHocSinh
{
    partial class FrmChinh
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
            this.menuChinh = new System.Windows.Forms.MenuStrip();
            this.mnuHeThong = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuLamMoi = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuThoat = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDanhMuc = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuHocSinh = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuLop = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuMonHoc = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDiem = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuNhapDiem = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuRenLuyen = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTrongSo = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuKetQua = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTongKet = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuXetLenLop = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTroGiup = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuGioiThieu = new System.Windows.Forms.ToolStripMenuItem();
            this.pnlDau = new System.Windows.Forms.Panel();
            this.lblTruong = new System.Windows.Forms.Label();
            this.lblMoTa = new System.Windows.Forms.Label();
            this.pnlThe1 = new System.Windows.Forms.Panel();
            this.lblSoHS = new System.Windows.Forms.Label();
            this.lblThe1 = new System.Windows.Forms.Label();
            this.pnlThe2 = new System.Windows.Forms.Panel();
            this.lblSoLop = new System.Windows.Forms.Label();
            this.lblThe2 = new System.Windows.Forms.Label();
            this.pnlThe3 = new System.Windows.Forms.Panel();
            this.lblSoMon = new System.Windows.Forms.Label();
            this.lblThe3 = new System.Windows.Forms.Label();
            this.pnlThe4 = new System.Windows.Forms.Panel();
            this.lblLenLop = new System.Windows.Forms.Label();
            this.lblThe4 = new System.Windows.Forms.Label();
            this.lblBangLop = new System.Windows.Forms.Label();
            this.dgvLop = new System.Windows.Forms.DataGridView();
            this.lblBieuDo = new System.Windows.Forms.Label();
            this.pnlBieuDo = new System.Windows.Forms.Panel();
            this.lblNhanh = new System.Windows.Forms.Label();
            this.btnHS = new System.Windows.Forms.Button();
            this.btnDiem = new System.Windows.Forms.Button();
            this.btnRL = new System.Windows.Forms.Button();
            this.btnTK = new System.Windows.Forms.Button();
            this.btnXet = new System.Windows.Forms.Button();
            this.lblTrangThai = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLop)).BeginInit();
            this.pnlDau.SuspendLayout();
            this.pnlThe1.SuspendLayout();
            this.pnlThe2.SuspendLayout();
            this.pnlThe3.SuspendLayout();
            this.pnlThe4.SuspendLayout();
            this.pnlBieuDo.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuChinh
            // 
            this.menuChinh.BackColor = System.Drawing.Color.FromArgb(232, 241, 237);
            this.menuChinh.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular);
            this.menuChinh.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuHeThong,
            this.mnuDanhMuc,
            this.mnuDiem,
            this.mnuKetQua,
            this.mnuTroGiup});
            this.menuChinh.Location = new System.Drawing.Point(0, 0);
            this.menuChinh.Name = "menuChinh";
            this.menuChinh.Size = new System.Drawing.Size(1100, 27);
            this.menuChinh.TabIndex = 0;
            // 
            // mnuHeThong
            // 
            this.mnuHeThong.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuLamMoi,
            this.mnuThoat});
            this.mnuHeThong.Name = "mnuHeThong";
            this.mnuHeThong.Size = new System.Drawing.Size(90, 23);
            this.mnuHeThong.Text = "&Hệ thống";
            // 
            // mnuLamMoi
            // 
            this.mnuLamMoi.Name = "mnuLamMoi";
            this.mnuLamMoi.Size = new System.Drawing.Size(200, 24);
            this.mnuLamMoi.Text = "Làm mới số liệu";
            this.mnuLamMoi.Click += new System.EventHandler(this.mnuLamMoi_Click);
            // 
            // mnuThoat
            // 
            this.mnuThoat.Name = "mnuThoat";
            this.mnuThoat.Size = new System.Drawing.Size(200, 24);
            this.mnuThoat.Text = "Thoát";
            this.mnuThoat.Click += new System.EventHandler(this.mnuThoat_Click);
            // 
            // mnuDanhMuc
            // 
            this.mnuDanhMuc.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuHocSinh,
            this.mnuLop,
            this.mnuMonHoc});
            this.mnuDanhMuc.Name = "mnuDanhMuc";
            this.mnuDanhMuc.Size = new System.Drawing.Size(90, 23);
            this.mnuDanhMuc.Text = "&Danh mục";
            // 
            // mnuHocSinh
            // 
            this.mnuHocSinh.Name = "mnuHocSinh";
            this.mnuHocSinh.Size = new System.Drawing.Size(200, 24);
            this.mnuHocSinh.Text = "Hồ sơ học sinh";
            this.mnuHocSinh.Click += new System.EventHandler(this.mnuHocSinh_Click);
            // 
            // mnuLop
            // 
            this.mnuLop.Name = "mnuLop";
            this.mnuLop.Size = new System.Drawing.Size(200, 24);
            this.mnuLop.Text = "Lớp học";
            this.mnuLop.Click += new System.EventHandler(this.mnuLop_Click);
            // 
            // mnuMonHoc
            // 
            this.mnuMonHoc.Name = "mnuMonHoc";
            this.mnuMonHoc.Size = new System.Drawing.Size(200, 24);
            this.mnuMonHoc.Text = "Môn học";
            this.mnuMonHoc.Click += new System.EventHandler(this.mnuMonHoc_Click);
            // 
            // mnuDiem
            // 
            this.mnuDiem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuNhapDiem,
            this.mnuRenLuyen,
            this.mnuTrongSo});
            this.mnuDiem.Name = "mnuDiem";
            this.mnuDiem.Size = new System.Drawing.Size(90, 23);
            this.mnuDiem.Text = "Đ&iểm";
            // 
            // mnuNhapDiem
            // 
            this.mnuNhapDiem.Name = "mnuNhapDiem";
            this.mnuNhapDiem.Size = new System.Drawing.Size(200, 24);
            this.mnuNhapDiem.Text = "Nhập điểm môn học";
            this.mnuNhapDiem.Click += new System.EventHandler(this.mnuNhapDiem_Click);
            // 
            // mnuRenLuyen
            // 
            this.mnuRenLuyen.Name = "mnuRenLuyen";
            this.mnuRenLuyen.Size = new System.Drawing.Size(200, 24);
            this.mnuRenLuyen.Text = "Điểm rèn luyện";
            this.mnuRenLuyen.Click += new System.EventHandler(this.mnuRenLuyen_Click);
            // 
            // mnuTrongSo
            // 
            this.mnuTrongSo.Name = "mnuTrongSo";
            this.mnuTrongSo.Size = new System.Drawing.Size(200, 24);
            this.mnuTrongSo.Text = "Trọng số và quy định";
            this.mnuTrongSo.Click += new System.EventHandler(this.mnuTrongSo_Click);
            // 
            // mnuKetQua
            // 
            this.mnuKetQua.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuTongKet,
            this.mnuXetLenLop});
            this.mnuKetQua.Name = "mnuKetQua";
            this.mnuKetQua.Size = new System.Drawing.Size(90, 23);
            this.mnuKetQua.Text = "&Kết quả";
            // 
            // mnuTongKet
            // 
            this.mnuTongKet.Name = "mnuTongKet";
            this.mnuTongKet.Size = new System.Drawing.Size(200, 24);
            this.mnuTongKet.Text = "Tổng kết điểm";
            this.mnuTongKet.Click += new System.EventHandler(this.mnuTongKet_Click);
            // 
            // mnuXetLenLop
            // 
            this.mnuXetLenLop.Name = "mnuXetLenLop";
            this.mnuXetLenLop.Size = new System.Drawing.Size(200, 24);
            this.mnuXetLenLop.Text = "Xét lên lớp";
            this.mnuXetLenLop.Click += new System.EventHandler(this.mnuXetLenLop_Click);
            // 
            // mnuTroGiup
            // 
            this.mnuTroGiup.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuGioiThieu});
            this.mnuTroGiup.Name = "mnuTroGiup";
            this.mnuTroGiup.Size = new System.Drawing.Size(90, 23);
            this.mnuTroGiup.Text = "&Trợ giúp";
            // 
            // mnuGioiThieu
            // 
            this.mnuGioiThieu.Name = "mnuGioiThieu";
            this.mnuGioiThieu.Size = new System.Drawing.Size(200, 24);
            this.mnuGioiThieu.Text = "Giới thiệu";
            this.mnuGioiThieu.Click += new System.EventHandler(this.mnuGioiThieu_Click);
            // 
            // pnlDau
            // 
            this.pnlDau.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlDau.Controls.Add(this.lblTruong);
            this.pnlDau.Controls.Add(this.lblMoTa);
            this.pnlDau.BackColor = System.Drawing.Color.FromArgb(30, 92, 74);
            this.pnlDau.Location = new System.Drawing.Point(0, 27);
            this.pnlDau.Name = "pnlDau";
            this.pnlDau.Size = new System.Drawing.Size(1100, 72);
            this.pnlDau.TabIndex = 17;
            // 
            // lblTruong
            // 
            this.lblTruong.ForeColor = System.Drawing.Color.White;
            this.lblTruong.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblTruong.Location = new System.Drawing.Point(20, 8);
            this.lblTruong.Name = "lblTruong";
            this.lblTruong.Size = new System.Drawing.Size(700, 30);
            this.lblTruong.TabIndex = 18;
            this.lblTruong.Text = "TRƯỜNG THPT TÙNG THIỆN";
            // 
            // lblMoTa
            // 
            this.lblMoTa.ForeColor = System.Drawing.Color.FromArgb(205, 226, 217);
            this.lblMoTa.Location = new System.Drawing.Point(21, 40);
            this.lblMoTa.Name = "lblMoTa";
            this.lblMoTa.Size = new System.Drawing.Size(700, 24);
            this.lblMoTa.TabIndex = 19;
            this.lblMoTa.Text = "Phần mềm quản lý điểm học sinh - Năm học 2025 - 2026";
            // 
            // pnlThe1
            // 
            this.pnlThe1.Controls.Add(this.lblSoHS);
            this.pnlThe1.Controls.Add(this.lblThe1);
            this.pnlThe1.BackColor = System.Drawing.Color.FromArgb(232, 241, 237);
            this.pnlThe1.Location = new System.Drawing.Point(20, 114);
            this.pnlThe1.Name = "pnlThe1";
            this.pnlThe1.Size = new System.Drawing.Size(256, 76);
            this.pnlThe1.TabIndex = 20;
            // 
            // lblSoHS
            // 
            this.lblSoHS.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblSoHS.ForeColor = System.Drawing.Color.FromArgb(30, 92, 74);
            this.lblSoHS.Location = new System.Drawing.Point(14, 6);
            this.lblSoHS.Name = "lblSoHS";
            this.lblSoHS.Size = new System.Drawing.Size(220, 40);
            this.lblSoHS.TabIndex = 21;
            this.lblSoHS.Text = "-";
            // 
            // lblThe1
            // 
            this.lblThe1.Location = new System.Drawing.Point(16, 46);
            this.lblThe1.Name = "lblThe1";
            this.lblThe1.Size = new System.Drawing.Size(220, 22);
            this.lblThe1.TabIndex = 22;
            this.lblThe1.Text = "Học sinh";
            // 
            // pnlThe2
            // 
            this.pnlThe2.Controls.Add(this.lblSoLop);
            this.pnlThe2.Controls.Add(this.lblThe2);
            this.pnlThe2.BackColor = System.Drawing.Color.FromArgb(232, 241, 237);
            this.pnlThe2.Location = new System.Drawing.Point(288, 114);
            this.pnlThe2.Name = "pnlThe2";
            this.pnlThe2.Size = new System.Drawing.Size(256, 76);
            this.pnlThe2.TabIndex = 23;
            // 
            // lblSoLop
            // 
            this.lblSoLop.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblSoLop.ForeColor = System.Drawing.Color.FromArgb(30, 92, 74);
            this.lblSoLop.Location = new System.Drawing.Point(14, 6);
            this.lblSoLop.Name = "lblSoLop";
            this.lblSoLop.Size = new System.Drawing.Size(220, 40);
            this.lblSoLop.TabIndex = 24;
            this.lblSoLop.Text = "-";
            // 
            // lblThe2
            // 
            this.lblThe2.Location = new System.Drawing.Point(16, 46);
            this.lblThe2.Name = "lblThe2";
            this.lblThe2.Size = new System.Drawing.Size(220, 22);
            this.lblThe2.TabIndex = 25;
            this.lblThe2.Text = "Lớp học";
            // 
            // pnlThe3
            // 
            this.pnlThe3.Controls.Add(this.lblSoMon);
            this.pnlThe3.Controls.Add(this.lblThe3);
            this.pnlThe3.BackColor = System.Drawing.Color.FromArgb(232, 241, 237);
            this.pnlThe3.Location = new System.Drawing.Point(556, 114);
            this.pnlThe3.Name = "pnlThe3";
            this.pnlThe3.Size = new System.Drawing.Size(256, 76);
            this.pnlThe3.TabIndex = 26;
            // 
            // lblSoMon
            // 
            this.lblSoMon.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblSoMon.ForeColor = System.Drawing.Color.FromArgb(30, 92, 74);
            this.lblSoMon.Location = new System.Drawing.Point(14, 6);
            this.lblSoMon.Name = "lblSoMon";
            this.lblSoMon.Size = new System.Drawing.Size(220, 40);
            this.lblSoMon.TabIndex = 27;
            this.lblSoMon.Text = "-";
            // 
            // lblThe3
            // 
            this.lblThe3.Location = new System.Drawing.Point(16, 46);
            this.lblThe3.Name = "lblThe3";
            this.lblThe3.Size = new System.Drawing.Size(220, 22);
            this.lblThe3.TabIndex = 28;
            this.lblThe3.Text = "Môn học";
            // 
            // pnlThe4
            // 
            this.pnlThe4.Controls.Add(this.lblLenLop);
            this.pnlThe4.Controls.Add(this.lblThe4);
            this.pnlThe4.BackColor = System.Drawing.Color.FromArgb(232, 241, 237);
            this.pnlThe4.Location = new System.Drawing.Point(824, 114);
            this.pnlThe4.Name = "pnlThe4";
            this.pnlThe4.Size = new System.Drawing.Size(256, 76);
            this.pnlThe4.TabIndex = 29;
            // 
            // lblLenLop
            // 
            this.lblLenLop.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblLenLop.ForeColor = System.Drawing.Color.FromArgb(30, 92, 74);
            this.lblLenLop.Location = new System.Drawing.Point(14, 6);
            this.lblLenLop.Name = "lblLenLop";
            this.lblLenLop.Size = new System.Drawing.Size(220, 40);
            this.lblLenLop.TabIndex = 30;
            this.lblLenLop.Text = "-";
            // 
            // lblThe4
            // 
            this.lblThe4.Location = new System.Drawing.Point(16, 46);
            this.lblThe4.Name = "lblThe4";
            this.lblThe4.Size = new System.Drawing.Size(220, 22);
            this.lblThe4.TabIndex = 31;
            this.lblThe4.Text = "Đủ điều kiện lên lớp";
            // 
            // lblBangLop
            // 
            this.lblBangLop.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblBangLop.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblBangLop.Location = new System.Drawing.Point(20, 204);
            this.lblBangLop.Name = "lblBangLop";
            this.lblBangLop.Size = new System.Drawing.Size(300, 24);
            this.lblBangLop.TabIndex = 32;
            this.lblBangLop.Text = "Tình hình các lớp";
            // 
            // dgvLop
            // 
            this.dgvLop.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right) | System.Windows.Forms.AnchorStyles.Bottom)));
            this.dgvLop.Location = new System.Drawing.Point(20, 232);
            this.dgvLop.Name = "dgvLop";
            this.dgvLop.Size = new System.Drawing.Size(664, 234);
            this.dgvLop.TabIndex = 33;
            // 
            // lblBieuDo
            // 
            this.lblBieuDo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblBieuDo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblBieuDo.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblBieuDo.Location = new System.Drawing.Point(712, 204);
            this.lblBieuDo.Name = "lblBieuDo";
            this.lblBieuDo.Size = new System.Drawing.Size(368, 24);
            this.lblBieuDo.TabIndex = 34;
            this.lblBieuDo.Text = "Kết quả học tập cả năm (số học sinh)";
            // 
            // pnlBieuDo
            // 
            this.pnlBieuDo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlBieuDo.Location = new System.Drawing.Point(712, 236);
            this.pnlBieuDo.Name = "pnlBieuDo";
            this.pnlBieuDo.Size = new System.Drawing.Size(368, 200);
            this.pnlBieuDo.TabIndex = 35;
            this.pnlBieuDo.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlBieuDo_Paint);
            // 
            // lblNhanh
            // 
            this.lblNhanh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblNhanh.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblNhanh.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblNhanh.Location = new System.Drawing.Point(20, 478);
            this.lblNhanh.Name = "lblNhanh";
            this.lblNhanh.Size = new System.Drawing.Size(300, 24);
            this.lblNhanh.TabIndex = 36;
            this.lblNhanh.Text = "Mở nhanh";
            // 
            // btnHS
            // 
            this.btnHS.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnHS.BackColor = System.Drawing.Color.FromArgb(30, 92, 74);
            this.btnHS.ForeColor = System.Drawing.Color.White;
            this.btnHS.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHS.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnHS.UseVisualStyleBackColor = false;
            this.btnHS.Location = new System.Drawing.Point(20, 508);
            this.btnHS.Name = "btnHS";
            this.btnHS.Size = new System.Drawing.Size(204, 52);
            this.btnHS.TabIndex = 37;
            this.btnHS.Text = "Hồ sơ học sinh";
            this.btnHS.Click += new System.EventHandler(this.mnuHocSinh_Click);
            // 
            // btnDiem
            // 
            this.btnDiem.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnDiem.BackColor = System.Drawing.Color.FromArgb(30, 92, 74);
            this.btnDiem.ForeColor = System.Drawing.Color.White;
            this.btnDiem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDiem.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnDiem.UseVisualStyleBackColor = false;
            this.btnDiem.Location = new System.Drawing.Point(234, 508);
            this.btnDiem.Name = "btnDiem";
            this.btnDiem.Size = new System.Drawing.Size(204, 52);
            this.btnDiem.TabIndex = 38;
            this.btnDiem.Text = "Nhập điểm";
            this.btnDiem.Click += new System.EventHandler(this.mnuNhapDiem_Click);
            // 
            // btnRL
            // 
            this.btnRL.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnRL.BackColor = System.Drawing.Color.FromArgb(30, 92, 74);
            this.btnRL.ForeColor = System.Drawing.Color.White;
            this.btnRL.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRL.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnRL.UseVisualStyleBackColor = false;
            this.btnRL.Location = new System.Drawing.Point(448, 508);
            this.btnRL.Name = "btnRL";
            this.btnRL.Size = new System.Drawing.Size(204, 52);
            this.btnRL.TabIndex = 39;
            this.btnRL.Text = "Điểm rèn luyện";
            this.btnRL.Click += new System.EventHandler(this.mnuRenLuyen_Click);
            // 
            // btnTK
            // 
            this.btnTK.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnTK.BackColor = System.Drawing.Color.FromArgb(30, 92, 74);
            this.btnTK.ForeColor = System.Drawing.Color.White;
            this.btnTK.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTK.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnTK.UseVisualStyleBackColor = false;
            this.btnTK.Location = new System.Drawing.Point(662, 508);
            this.btnTK.Name = "btnTK";
            this.btnTK.Size = new System.Drawing.Size(204, 52);
            this.btnTK.TabIndex = 40;
            this.btnTK.Text = "Tổng kết điểm";
            this.btnTK.Click += new System.EventHandler(this.mnuTongKet_Click);
            // 
            // btnXet
            // 
            this.btnXet.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnXet.BackColor = System.Drawing.Color.FromArgb(30, 92, 74);
            this.btnXet.ForeColor = System.Drawing.Color.White;
            this.btnXet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXet.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnXet.UseVisualStyleBackColor = false;
            this.btnXet.Location = new System.Drawing.Point(876, 508);
            this.btnXet.Name = "btnXet";
            this.btnXet.Size = new System.Drawing.Size(204, 52);
            this.btnXet.TabIndex = 41;
            this.btnXet.Text = "Xét lên lớp";
            this.btnXet.Click += new System.EventHandler(this.mnuXetLenLop_Click);
            // 
            // lblTrangThai
            // 
            this.lblTrangThai.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblTrangThai.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTrangThai.Location = new System.Drawing.Point(20, 582);
            this.lblTrangThai.Name = "lblTrangThai";
            this.lblTrangThai.Size = new System.Drawing.Size(700, 24);
            this.lblTrangThai.TabIndex = 42;
            this.lblTrangThai.Text = "";
            // 
            // FrmChinh
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1100, 620);
            this.Controls.Add(this.lblTrangThai);
            this.Controls.Add(this.btnXet);
            this.Controls.Add(this.btnTK);
            this.Controls.Add(this.btnRL);
            this.Controls.Add(this.btnDiem);
            this.Controls.Add(this.btnHS);
            this.Controls.Add(this.lblNhanh);
            this.Controls.Add(this.pnlBieuDo);
            this.Controls.Add(this.lblBieuDo);
            this.Controls.Add(this.dgvLop);
            this.Controls.Add(this.lblBangLop);
            this.Controls.Add(this.pnlThe4);
            this.Controls.Add(this.pnlThe3);
            this.Controls.Add(this.pnlThe2);
            this.Controls.Add(this.pnlThe1);
            this.Controls.Add(this.pnlDau);
            this.Controls.Add(this.menuChinh);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular);
            this.ForeColor = System.Drawing.Color.FromArgb(38, 50, 46);
            this.MainMenuStrip = this.menuChinh;
            this.MinimumSize = new System.Drawing.Size(1116, 659);
            this.Name = "FrmChinh";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản lý điểm học sinh - Trường THPT Tùng Thiện";
            this.Load += new System.EventHandler(this.FrmChinh_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLop)).EndInit();
            this.pnlDau.ResumeLayout(false);
            this.pnlThe1.ResumeLayout(false);
            this.pnlThe2.ResumeLayout(false);
            this.pnlThe3.ResumeLayout(false);
            this.pnlThe4.ResumeLayout(false);
            this.pnlBieuDo.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.MenuStrip menuChinh;
        private System.Windows.Forms.ToolStripMenuItem mnuHeThong;
        private System.Windows.Forms.ToolStripMenuItem mnuLamMoi;
        private System.Windows.Forms.ToolStripMenuItem mnuThoat;
        private System.Windows.Forms.ToolStripMenuItem mnuDanhMuc;
        private System.Windows.Forms.ToolStripMenuItem mnuHocSinh;
        private System.Windows.Forms.ToolStripMenuItem mnuLop;
        private System.Windows.Forms.ToolStripMenuItem mnuMonHoc;
        private System.Windows.Forms.ToolStripMenuItem mnuDiem;
        private System.Windows.Forms.ToolStripMenuItem mnuNhapDiem;
        private System.Windows.Forms.ToolStripMenuItem mnuRenLuyen;
        private System.Windows.Forms.ToolStripMenuItem mnuTrongSo;
        private System.Windows.Forms.ToolStripMenuItem mnuKetQua;
        private System.Windows.Forms.ToolStripMenuItem mnuTongKet;
        private System.Windows.Forms.ToolStripMenuItem mnuXetLenLop;
        private System.Windows.Forms.ToolStripMenuItem mnuTroGiup;
        private System.Windows.Forms.ToolStripMenuItem mnuGioiThieu;
        private System.Windows.Forms.Panel pnlDau;
        private System.Windows.Forms.Label lblTruong;
        private System.Windows.Forms.Label lblMoTa;
        private System.Windows.Forms.Panel pnlThe1;
        private System.Windows.Forms.Label lblSoHS;
        private System.Windows.Forms.Label lblThe1;
        private System.Windows.Forms.Panel pnlThe2;
        private System.Windows.Forms.Label lblSoLop;
        private System.Windows.Forms.Label lblThe2;
        private System.Windows.Forms.Panel pnlThe3;
        private System.Windows.Forms.Label lblSoMon;
        private System.Windows.Forms.Label lblThe3;
        private System.Windows.Forms.Panel pnlThe4;
        private System.Windows.Forms.Label lblLenLop;
        private System.Windows.Forms.Label lblThe4;
        private System.Windows.Forms.Label lblBangLop;
        private System.Windows.Forms.DataGridView dgvLop;
        private System.Windows.Forms.Label lblBieuDo;
        private System.Windows.Forms.Panel pnlBieuDo;
        private System.Windows.Forms.Label lblNhanh;
        private System.Windows.Forms.Button btnHS;
        private System.Windows.Forms.Button btnDiem;
        private System.Windows.Forms.Button btnRL;
        private System.Windows.Forms.Button btnTK;
        private System.Windows.Forms.Button btnXet;
        private System.Windows.Forms.Label lblTrangThai;
    }
}
