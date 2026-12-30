namespace QLDiemHocSinh
{
    partial class FrmLop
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
            this.txtMaLop = new System.Windows.Forms.TextBox();
            this.lblTen = new System.Windows.Forms.Label();
            this.txtTenLop = new System.Windows.Forms.TextBox();
            this.lblKhoi = new System.Windows.Forms.Label();
            this.cboKhoi = new System.Windows.Forms.ComboBox();
            this.lblGV = new System.Windows.Forms.Label();
            this.txtGVCN = new System.Windows.Forms.TextBox();
            this.lblPhong = new System.Windows.Forms.Label();
            this.txtPhong = new System.Windows.Forms.TextBox();
            this.lblMon = new System.Windows.Forms.Label();
            this.clbMon = new System.Windows.Forms.CheckedListBox();
            this.lblSoMon = new System.Windows.Forms.Label();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.lblTim = new System.Windows.Forms.Label();
            this.txtTim = new System.Windows.Forms.TextBox();
            this.btnTim = new System.Windows.Forms.Button();
            this.dgvLop = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLop)).BeginInit();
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
            this.pnlDau.Size = new System.Drawing.Size(1000, 54);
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
            this.lblTieuDe.Text = "Quản lý lớp học";
            // 
            // lblMa
            // 
            this.lblMa.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblMa.Location = new System.Drawing.Point(20, 70);
            this.lblMa.Name = "lblMa";
            this.lblMa.Size = new System.Drawing.Size(130, 24);
            this.lblMa.TabIndex = 2;
            this.lblMa.Text = "Mã lớp *";
            // 
            // txtMaLop
            // 
            this.txtMaLop.MaxLength = 10;
            this.txtMaLop.Location = new System.Drawing.Point(150, 70);
            this.txtMaLop.Name = "txtMaLop";
            this.txtMaLop.Size = new System.Drawing.Size(300, 25);
            this.txtMaLop.TabIndex = 3;
            // 
            // lblTen
            // 
            this.lblTen.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTen.Location = new System.Drawing.Point(20, 106);
            this.lblTen.Name = "lblTen";
            this.lblTen.Size = new System.Drawing.Size(130, 24);
            this.lblTen.TabIndex = 4;
            this.lblTen.Text = "Tên lớp *";
            // 
            // txtTenLop
            // 
            this.txtTenLop.MaxLength = 50;
            this.txtTenLop.Location = new System.Drawing.Point(150, 106);
            this.txtTenLop.Name = "txtTenLop";
            this.txtTenLop.Size = new System.Drawing.Size(300, 25);
            this.txtTenLop.TabIndex = 5;
            // 
            // lblKhoi
            // 
            this.lblKhoi.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblKhoi.Location = new System.Drawing.Point(20, 142);
            this.lblKhoi.Name = "lblKhoi";
            this.lblKhoi.Size = new System.Drawing.Size(130, 24);
            this.lblKhoi.TabIndex = 6;
            this.lblKhoi.Text = "Khối *";
            // 
            // cboKhoi
            // 
            this.cboKhoi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboKhoi.Items.AddRange(new object[] {
            "10",
            "11",
            "12"});
            this.cboKhoi.Location = new System.Drawing.Point(150, 142);
            this.cboKhoi.Name = "cboKhoi";
            this.cboKhoi.Size = new System.Drawing.Size(300, 25);
            this.cboKhoi.TabIndex = 7;
            // 
            // lblGV
            // 
            this.lblGV.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblGV.Location = new System.Drawing.Point(20, 178);
            this.lblGV.Name = "lblGV";
            this.lblGV.Size = new System.Drawing.Size(130, 24);
            this.lblGV.TabIndex = 8;
            this.lblGV.Text = "GV chủ nhiệm";
            // 
            // txtGVCN
            // 
            this.txtGVCN.MaxLength = 100;
            this.txtGVCN.Location = new System.Drawing.Point(150, 178);
            this.txtGVCN.Name = "txtGVCN";
            this.txtGVCN.Size = new System.Drawing.Size(300, 25);
            this.txtGVCN.TabIndex = 9;
            // 
            // lblPhong
            // 
            this.lblPhong.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblPhong.Location = new System.Drawing.Point(20, 214);
            this.lblPhong.Name = "lblPhong";
            this.lblPhong.Size = new System.Drawing.Size(130, 24);
            this.lblPhong.TabIndex = 10;
            this.lblPhong.Text = "Phòng học";
            // 
            // txtPhong
            // 
            this.txtPhong.MaxLength = 20;
            this.txtPhong.Location = new System.Drawing.Point(150, 214);
            this.txtPhong.Name = "txtPhong";
            this.txtPhong.Size = new System.Drawing.Size(300, 25);
            this.txtPhong.TabIndex = 11;
            // 
            // lblMon
            // 
            this.lblMon.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblMon.Location = new System.Drawing.Point(490, 70);
            this.lblMon.Name = "lblMon";
            this.lblMon.Size = new System.Drawing.Size(140, 24);
            this.lblMon.TabIndex = 12;
            this.lblMon.Text = "Các môn lớp học *";
            // 
            // clbMon
            // 
            this.clbMon.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.clbMon.CheckOnClick = true;
            this.clbMon.IntegralHeight = false;
            this.clbMon.Location = new System.Drawing.Point(640, 70);
            this.clbMon.Name = "clbMon";
            this.clbMon.Size = new System.Drawing.Size(340, 164);
            this.clbMon.TabIndex = 13;
            this.clbMon.ItemCheck += new System.Windows.Forms.ItemCheckEventHandler(this.clbMon_ItemCheck);
            // 
            // lblSoMon
            // 
            this.lblSoMon.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblSoMon.Location = new System.Drawing.Point(640, 238);
            this.lblSoMon.Name = "lblSoMon";
            this.lblSoMon.Size = new System.Drawing.Size(300, 24);
            this.lblSoMon.TabIndex = 14;
            this.lblSoMon.Text = "";
            // 
            // btnThem
            // 
            this.btnThem.BackColor = System.Drawing.Color.FromArgb(30, 92, 74);
            this.btnThem.ForeColor = System.Drawing.Color.White;
            this.btnThem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThem.UseVisualStyleBackColor = false;
            this.btnThem.Location = new System.Drawing.Point(150, 254);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(96, 32);
            this.btnThem.TabIndex = 15;
            this.btnThem.Text = "Thêm";
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // btnSua
            // 
            this.btnSua.BackColor = System.Drawing.Color.FromArgb(232, 241, 237);
            this.btnSua.ForeColor = System.Drawing.Color.FromArgb(30, 92, 74);
            this.btnSua.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSua.UseVisualStyleBackColor = false;
            this.btnSua.Location = new System.Drawing.Point(254, 254);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(96, 32);
            this.btnSua.TabIndex = 16;
            this.btnSua.Text = "Sửa";
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.BackColor = System.Drawing.Color.FromArgb(250, 235, 233);
            this.btnXoa.ForeColor = System.Drawing.Color.FromArgb(176, 46, 38);
            this.btnXoa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoa.UseVisualStyleBackColor = false;
            this.btnXoa.Location = new System.Drawing.Point(358, 254);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(96, 32);
            this.btnXoa.TabIndex = 17;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.BackColor = System.Drawing.Color.FromArgb(232, 241, 237);
            this.btnLamMoi.ForeColor = System.Drawing.Color.FromArgb(30, 92, 74);
            this.btnLamMoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLamMoi.UseVisualStyleBackColor = false;
            this.btnLamMoi.Location = new System.Drawing.Point(462, 254);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(96, 32);
            this.btnLamMoi.TabIndex = 18;
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            // 
            // lblTim
            // 
            this.lblTim.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTim.Location = new System.Drawing.Point(20, 304);
            this.lblTim.Name = "lblTim";
            this.lblTim.Size = new System.Drawing.Size(80, 24);
            this.lblTim.TabIndex = 19;
            this.lblTim.Text = "Tìm kiếm";
            // 
            // txtTim
            // 
            this.txtTim.MaxLength = 50;
            this.txtTim.Location = new System.Drawing.Point(150, 304);
            this.txtTim.Name = "txtTim";
            this.txtTim.Size = new System.Drawing.Size(300, 25);
            this.txtTim.TabIndex = 20;
            // 
            // btnTim
            // 
            this.btnTim.BackColor = System.Drawing.Color.FromArgb(30, 92, 74);
            this.btnTim.ForeColor = System.Drawing.Color.White;
            this.btnTim.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTim.UseVisualStyleBackColor = false;
            this.btnTim.Location = new System.Drawing.Point(462, 300);
            this.btnTim.Name = "btnTim";
            this.btnTim.Size = new System.Drawing.Size(90, 32);
            this.btnTim.TabIndex = 21;
            this.btnTim.Text = "Tìm";
            this.btnTim.Click += new System.EventHandler(this.btnTim_Click);
            // 
            // dgvLop
            // 
            this.dgvLop.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right) | System.Windows.Forms.AnchorStyles.Bottom)));
            this.dgvLop.Location = new System.Drawing.Point(20, 344);
            this.dgvLop.Name = "dgvLop";
            this.dgvLop.Size = new System.Drawing.Size(960, 256);
            this.dgvLop.TabIndex = 22;
            this.dgvLop.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvLop_CellClick);
            // 
            // FrmLop
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1000, 620);
            this.Controls.Add(this.dgvLop);
            this.Controls.Add(this.btnTim);
            this.Controls.Add(this.txtTim);
            this.Controls.Add(this.lblTim);
            this.Controls.Add(this.btnLamMoi);
            this.Controls.Add(this.btnXoa);
            this.Controls.Add(this.btnSua);
            this.Controls.Add(this.btnThem);
            this.Controls.Add(this.lblSoMon);
            this.Controls.Add(this.clbMon);
            this.Controls.Add(this.lblMon);
            this.Controls.Add(this.txtPhong);
            this.Controls.Add(this.lblPhong);
            this.Controls.Add(this.txtGVCN);
            this.Controls.Add(this.lblGV);
            this.Controls.Add(this.cboKhoi);
            this.Controls.Add(this.lblKhoi);
            this.Controls.Add(this.txtTenLop);
            this.Controls.Add(this.lblTen);
            this.Controls.Add(this.txtMaLop);
            this.Controls.Add(this.lblMa);
            this.Controls.Add(this.pnlDau);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular);
            this.ForeColor = System.Drawing.Color.FromArgb(38, 50, 46);
            this.MinimumSize = new System.Drawing.Size(1016, 659);
            this.Name = "FrmLop";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Lớp học";
            this.Load += new System.EventHandler(this.FrmLop_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLop)).EndInit();
            this.pnlDau.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlDau;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblMa;
        private System.Windows.Forms.TextBox txtMaLop;
        private System.Windows.Forms.Label lblTen;
        private System.Windows.Forms.TextBox txtTenLop;
        private System.Windows.Forms.Label lblKhoi;
        private System.Windows.Forms.ComboBox cboKhoi;
        private System.Windows.Forms.Label lblGV;
        private System.Windows.Forms.TextBox txtGVCN;
        private System.Windows.Forms.Label lblPhong;
        private System.Windows.Forms.TextBox txtPhong;
        private System.Windows.Forms.Label lblMon;
        private System.Windows.Forms.CheckedListBox clbMon;
        private System.Windows.Forms.Label lblSoMon;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Label lblTim;
        private System.Windows.Forms.TextBox txtTim;
        private System.Windows.Forms.Button btnTim;
        private System.Windows.Forms.DataGridView dgvLop;
    }
}
