namespace QLDiemHocSinh
{
    partial class FrmNhapDiem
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
            this.lblLop = new System.Windows.Forms.Label();
            this.cboLop = new System.Windows.Forms.ComboBox();
            this.lblMon = new System.Windows.Forms.Label();
            this.cboMon = new System.Windows.Forms.ComboBox();
            this.lblHK = new System.Windows.Forms.Label();
            this.cboHocKy = new System.Windows.Forms.ComboBox();
            this.btnLuu = new System.Windows.Forms.Button();
            this.btnXuat = new System.Windows.Forms.Button();
            this.lblCongThuc = new System.Windows.Forms.Label();
            this.dgvDiem = new System.Windows.Forms.DataGridView();
            this.lblTinhTrang = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDiem)).BeginInit();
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
            this.lblTieuDe.Text = "Nhập điểm môn học";
            // 
            // lblLop
            // 
            this.lblLop.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblLop.Location = new System.Drawing.Point(20, 70);
            this.lblLop.Name = "lblLop";
            this.lblLop.Size = new System.Drawing.Size(36, 24);
            this.lblLop.TabIndex = 2;
            this.lblLop.Text = "Lớp";
            // 
            // cboLop
            // 
            this.cboLop.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLop.Location = new System.Drawing.Point(58, 70);
            this.cboLop.Name = "cboLop";
            this.cboLop.Size = new System.Drawing.Size(150, 25);
            this.cboLop.TabIndex = 3;
            this.cboLop.SelectedIndexChanged += new System.EventHandler(this.ChonLai);
            // 
            // lblMon
            // 
            this.lblMon.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblMon.Location = new System.Drawing.Point(226, 70);
            this.lblMon.Name = "lblMon";
            this.lblMon.Size = new System.Drawing.Size(40, 24);
            this.lblMon.TabIndex = 4;
            this.lblMon.Text = "Môn";
            // 
            // cboMon
            // 
            this.cboMon.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMon.Location = new System.Drawing.Point(268, 70);
            this.cboMon.Name = "cboMon";
            this.cboMon.Size = new System.Drawing.Size(260, 25);
            this.cboMon.TabIndex = 5;
            this.cboMon.SelectedIndexChanged += new System.EventHandler(this.ChonLai);
            // 
            // lblHK
            // 
            this.lblHK.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblHK.Location = new System.Drawing.Point(546, 70);
            this.lblHK.Name = "lblHK";
            this.lblHK.Size = new System.Drawing.Size(52, 24);
            this.lblHK.TabIndex = 6;
            this.lblHK.Text = "Học kỳ";
            // 
            // cboHocKy
            // 
            this.cboHocKy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboHocKy.Items.AddRange(new object[] {
            "Học kỳ I",
            "Học kỳ II"});
            this.cboHocKy.Location = new System.Drawing.Point(600, 70);
            this.cboHocKy.Name = "cboHocKy";
            this.cboHocKy.Size = new System.Drawing.Size(120, 25);
            this.cboHocKy.TabIndex = 7;
            this.cboHocKy.SelectedIndexChanged += new System.EventHandler(this.ChonLai);
            // 
            // btnLuu
            // 
            this.btnLuu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLuu.BackColor = System.Drawing.Color.FromArgb(30, 92, 74);
            this.btnLuu.ForeColor = System.Drawing.Color.White;
            this.btnLuu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLuu.UseVisualStyleBackColor = false;
            this.btnLuu.Location = new System.Drawing.Point(760, 66);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(124, 32);
            this.btnLuu.TabIndex = 8;
            this.btnLuu.Text = "Lưu bảng điểm";
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // btnXuat
            // 
            this.btnXuat.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnXuat.BackColor = System.Drawing.Color.FromArgb(232, 241, 237);
            this.btnXuat.ForeColor = System.Drawing.Color.FromArgb(30, 92, 74);
            this.btnXuat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXuat.UseVisualStyleBackColor = false;
            this.btnXuat.Location = new System.Drawing.Point(892, 66);
            this.btnXuat.Name = "btnXuat";
            this.btnXuat.Size = new System.Drawing.Size(88, 32);
            this.btnXuat.TabIndex = 9;
            this.btnXuat.Text = "Xuất CSV";
            this.btnXuat.Click += new System.EventHandler(this.btnXuat_Click);
            // 
            // lblCongThuc
            // 
            this.lblCongThuc.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblCongThuc.ForeColor = System.Drawing.Color.DimGray;
            this.lblCongThuc.Location = new System.Drawing.Point(20, 106);
            this.lblCongThuc.Name = "lblCongThuc";
            this.lblCongThuc.Size = new System.Drawing.Size(940, 24);
            this.lblCongThuc.TabIndex = 10;
            this.lblCongThuc.Text = "";
            // 
            // dgvDiem
            // 
            this.dgvDiem.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right) | System.Windows.Forms.AnchorStyles.Bottom)));
            this.dgvDiem.Location = new System.Drawing.Point(20, 138);
            this.dgvDiem.Name = "dgvDiem";
            this.dgvDiem.Size = new System.Drawing.Size(960, 436);
            this.dgvDiem.TabIndex = 11;
            this.dgvDiem.CellValidating += new System.Windows.Forms.DataGridViewCellValidatingEventHandler(this.dgvDiem_CellValidating);
            this.dgvDiem.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDiem_CellEndEdit);
            // 
            // lblTinhTrang
            // 
            this.lblTinhTrang.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblTinhTrang.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTinhTrang.Location = new System.Drawing.Point(20, 584);
            this.lblTinhTrang.Name = "lblTinhTrang";
            this.lblTinhTrang.Size = new System.Drawing.Size(700, 24);
            this.lblTinhTrang.TabIndex = 12;
            this.lblTinhTrang.Text = "";
            // 
            // FrmNhapDiem
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1000, 620);
            this.Controls.Add(this.lblTinhTrang);
            this.Controls.Add(this.dgvDiem);
            this.Controls.Add(this.lblCongThuc);
            this.Controls.Add(this.btnXuat);
            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.cboHocKy);
            this.Controls.Add(this.lblHK);
            this.Controls.Add(this.cboMon);
            this.Controls.Add(this.lblMon);
            this.Controls.Add(this.cboLop);
            this.Controls.Add(this.lblLop);
            this.Controls.Add(this.pnlDau);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular);
            this.ForeColor = System.Drawing.Color.FromArgb(38, 50, 46);
            this.MinimumSize = new System.Drawing.Size(1016, 659);
            this.Name = "FrmNhapDiem";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Nhập điểm môn học";
            this.Load += new System.EventHandler(this.FrmNhapDiem_Load);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FrmNhapDiem_FormClosing);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDiem)).EndInit();
            this.pnlDau.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlDau;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblLop;
        private System.Windows.Forms.ComboBox cboLop;
        private System.Windows.Forms.Label lblMon;
        private System.Windows.Forms.ComboBox cboMon;
        private System.Windows.Forms.Label lblHK;
        private System.Windows.Forms.ComboBox cboHocKy;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnXuat;
        private System.Windows.Forms.Label lblCongThuc;
        private System.Windows.Forms.DataGridView dgvDiem;
        private System.Windows.Forms.Label lblTinhTrang;
    }
}
