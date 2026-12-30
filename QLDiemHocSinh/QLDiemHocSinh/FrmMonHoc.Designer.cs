namespace QLDiemHocSinh
{
    partial class FrmMonHoc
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
            this.txtMaMH = new System.Windows.Forms.TextBox();
            this.lblTen = new System.Windows.Forms.Label();
            this.txtTenMH = new System.Windows.Forms.TextBox();
            this.lblTiet = new System.Windows.Forms.Label();
            this.numSoTiet = new System.Windows.Forms.NumericUpDown();
            this.lblCotTX = new System.Windows.Forms.Label();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.lblTim = new System.Windows.Forms.Label();
            this.txtTim = new System.Windows.Forms.TextBox();
            this.btnTim = new System.Windows.Forms.Button();
            this.dgvMon = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.numSoTiet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMon)).BeginInit();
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
            this.pnlDau.Size = new System.Drawing.Size(860, 54);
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
            this.lblTieuDe.Text = "Quản lý môn học";
            // 
            // lblMa
            // 
            this.lblMa.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblMa.Location = new System.Drawing.Point(20, 70);
            this.lblMa.Name = "lblMa";
            this.lblMa.Size = new System.Drawing.Size(130, 24);
            this.lblMa.TabIndex = 2;
            this.lblMa.Text = "Mã môn *";
            // 
            // txtMaMH
            // 
            this.txtMaMH.MaxLength = 10;
            this.txtMaMH.Location = new System.Drawing.Point(150, 70);
            this.txtMaMH.Name = "txtMaMH";
            this.txtMaMH.Size = new System.Drawing.Size(300, 25);
            this.txtMaMH.TabIndex = 3;
            // 
            // lblTen
            // 
            this.lblTen.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTen.Location = new System.Drawing.Point(20, 106);
            this.lblTen.Name = "lblTen";
            this.lblTen.Size = new System.Drawing.Size(130, 24);
            this.lblTen.TabIndex = 4;
            this.lblTen.Text = "Tên môn học *";
            // 
            // txtTenMH
            // 
            this.txtTenMH.MaxLength = 100;
            this.txtTenMH.Location = new System.Drawing.Point(150, 106);
            this.txtTenMH.Name = "txtTenMH";
            this.txtTenMH.Size = new System.Drawing.Size(300, 25);
            this.txtTenMH.TabIndex = 5;
            // 
            // lblTiet
            // 
            this.lblTiet.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTiet.Location = new System.Drawing.Point(20, 142);
            this.lblTiet.Name = "lblTiet";
            this.lblTiet.Size = new System.Drawing.Size(130, 24);
            this.lblTiet.TabIndex = 6;
            this.lblTiet.Text = "Số tiết/năm *";
            // 
            // numSoTiet
            // 
            this.numSoTiet.Maximum = new decimal(new int[] {
            300,
            0,
            0,
            0});
            this.numSoTiet.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numSoTiet.Value = new decimal(new int[] {
            70,
            0,
            0,
            0});
            this.numSoTiet.Location = new System.Drawing.Point(150, 142);
            this.numSoTiet.Name = "numSoTiet";
            this.numSoTiet.Size = new System.Drawing.Size(100, 25);
            this.numSoTiet.TabIndex = 7;
            this.numSoTiet.ValueChanged += new System.EventHandler(this.numSoTiet_ValueChanged);
            // 
            // lblCotTX
            // 
            this.lblCotTX.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblCotTX.Location = new System.Drawing.Point(264, 142);
            this.lblCotTX.Name = "lblCotTX";
            this.lblCotTX.Size = new System.Drawing.Size(360, 24);
            this.lblCotTX.TabIndex = 8;
            this.lblCotTX.Text = "Cần 3 điểm thường xuyên mỗi học kỳ";
            // 
            // btnThem
            // 
            this.btnThem.BackColor = System.Drawing.Color.FromArgb(30, 92, 74);
            this.btnThem.ForeColor = System.Drawing.Color.White;
            this.btnThem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThem.UseVisualStyleBackColor = false;
            this.btnThem.Location = new System.Drawing.Point(150, 180);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(96, 32);
            this.btnThem.TabIndex = 9;
            this.btnThem.Text = "Thêm";
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // btnSua
            // 
            this.btnSua.BackColor = System.Drawing.Color.FromArgb(232, 241, 237);
            this.btnSua.ForeColor = System.Drawing.Color.FromArgb(30, 92, 74);
            this.btnSua.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSua.UseVisualStyleBackColor = false;
            this.btnSua.Location = new System.Drawing.Point(254, 180);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(96, 32);
            this.btnSua.TabIndex = 10;
            this.btnSua.Text = "Sửa";
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.BackColor = System.Drawing.Color.FromArgb(250, 235, 233);
            this.btnXoa.ForeColor = System.Drawing.Color.FromArgb(176, 46, 38);
            this.btnXoa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoa.UseVisualStyleBackColor = false;
            this.btnXoa.Location = new System.Drawing.Point(358, 180);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(96, 32);
            this.btnXoa.TabIndex = 11;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.BackColor = System.Drawing.Color.FromArgb(232, 241, 237);
            this.btnLamMoi.ForeColor = System.Drawing.Color.FromArgb(30, 92, 74);
            this.btnLamMoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLamMoi.UseVisualStyleBackColor = false;
            this.btnLamMoi.Location = new System.Drawing.Point(462, 180);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(96, 32);
            this.btnLamMoi.TabIndex = 12;
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            // 
            // lblTim
            // 
            this.lblTim.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTim.Location = new System.Drawing.Point(20, 232);
            this.lblTim.Name = "lblTim";
            this.lblTim.Size = new System.Drawing.Size(80, 24);
            this.lblTim.TabIndex = 13;
            this.lblTim.Text = "Tìm kiếm";
            // 
            // txtTim
            // 
            this.txtTim.MaxLength = 50;
            this.txtTim.Location = new System.Drawing.Point(150, 232);
            this.txtTim.Name = "txtTim";
            this.txtTim.Size = new System.Drawing.Size(300, 25);
            this.txtTim.TabIndex = 14;
            // 
            // btnTim
            // 
            this.btnTim.BackColor = System.Drawing.Color.FromArgb(30, 92, 74);
            this.btnTim.ForeColor = System.Drawing.Color.White;
            this.btnTim.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTim.UseVisualStyleBackColor = false;
            this.btnTim.Location = new System.Drawing.Point(462, 228);
            this.btnTim.Name = "btnTim";
            this.btnTim.Size = new System.Drawing.Size(90, 32);
            this.btnTim.TabIndex = 15;
            this.btnTim.Text = "Tìm";
            this.btnTim.Click += new System.EventHandler(this.btnTim_Click);
            // 
            // dgvMon
            // 
            this.dgvMon.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right) | System.Windows.Forms.AnchorStyles.Bottom)));
            this.dgvMon.Location = new System.Drawing.Point(20, 272);
            this.dgvMon.Name = "dgvMon";
            this.dgvMon.Size = new System.Drawing.Size(820, 308);
            this.dgvMon.TabIndex = 16;
            this.dgvMon.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMon_CellClick);
            // 
            // FrmMonHoc
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(860, 600);
            this.Controls.Add(this.dgvMon);
            this.Controls.Add(this.btnTim);
            this.Controls.Add(this.txtTim);
            this.Controls.Add(this.lblTim);
            this.Controls.Add(this.btnLamMoi);
            this.Controls.Add(this.btnXoa);
            this.Controls.Add(this.btnSua);
            this.Controls.Add(this.btnThem);
            this.Controls.Add(this.lblCotTX);
            this.Controls.Add(this.numSoTiet);
            this.Controls.Add(this.lblTiet);
            this.Controls.Add(this.txtTenMH);
            this.Controls.Add(this.lblTen);
            this.Controls.Add(this.txtMaMH);
            this.Controls.Add(this.lblMa);
            this.Controls.Add(this.pnlDau);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular);
            this.ForeColor = System.Drawing.Color.FromArgb(38, 50, 46);
            this.MinimumSize = new System.Drawing.Size(876, 639);
            this.Name = "FrmMonHoc";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Môn học";
            this.Load += new System.EventHandler(this.FrmMonHoc_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numSoTiet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMon)).EndInit();
            this.pnlDau.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlDau;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblMa;
        private System.Windows.Forms.TextBox txtMaMH;
        private System.Windows.Forms.Label lblTen;
        private System.Windows.Forms.TextBox txtTenMH;
        private System.Windows.Forms.Label lblTiet;
        private System.Windows.Forms.NumericUpDown numSoTiet;
        private System.Windows.Forms.Label lblCotTX;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Label lblTim;
        private System.Windows.Forms.TextBox txtTim;
        private System.Windows.Forms.Button btnTim;
        private System.Windows.Forms.DataGridView dgvMon;
    }
}
