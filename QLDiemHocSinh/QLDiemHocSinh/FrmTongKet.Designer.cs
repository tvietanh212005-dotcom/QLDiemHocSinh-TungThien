namespace QLDiemHocSinh
{
    partial class FrmTongKet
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
            this.lblKy = new System.Windows.Forms.Label();
            this.cboKy = new System.Windows.Forms.ComboBox();
            this.btnXuat = new System.Windows.Forms.Button();
            this.dgvTongKet = new System.Windows.Forms.DataGridView();
            this.lblThongKe = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTongKet)).BeginInit();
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
            this.pnlDau.Size = new System.Drawing.Size(1160, 54);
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
            this.lblTieuDe.Text = "Tổng kết điểm theo lớp";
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
            // lblKy
            // 
            this.lblKy.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblKy.Location = new System.Drawing.Point(226, 70);
            this.lblKy.Name = "lblKy";
            this.lblKy.Size = new System.Drawing.Size(28, 24);
            this.lblKy.TabIndex = 4;
            this.lblKy.Text = "Kỳ";
            // 
            // cboKy
            // 
            this.cboKy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboKy.Items.AddRange(new object[] {
            "Học kỳ I",
            "Học kỳ II",
            "Cả năm"});
            this.cboKy.Location = new System.Drawing.Point(256, 70);
            this.cboKy.Name = "cboKy";
            this.cboKy.Size = new System.Drawing.Size(130, 25);
            this.cboKy.TabIndex = 5;
            this.cboKy.SelectedIndexChanged += new System.EventHandler(this.ChonLai);
            // 
            // btnXuat
            // 
            this.btnXuat.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnXuat.BackColor = System.Drawing.Color.FromArgb(232, 241, 237);
            this.btnXuat.ForeColor = System.Drawing.Color.FromArgb(30, 92, 74);
            this.btnXuat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXuat.UseVisualStyleBackColor = false;
            this.btnXuat.Location = new System.Drawing.Point(1040, 66);
            this.btnXuat.Name = "btnXuat";
            this.btnXuat.Size = new System.Drawing.Size(100, 32);
            this.btnXuat.TabIndex = 6;
            this.btnXuat.Text = "Xuất CSV";
            this.btnXuat.Click += new System.EventHandler(this.btnXuat_Click);
            // 
            // dgvTongKet
            // 
            this.dgvTongKet.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right) | System.Windows.Forms.AnchorStyles.Bottom)));
            this.dgvTongKet.Location = new System.Drawing.Point(20, 110);
            this.dgvTongKet.Name = "dgvTongKet";
            this.dgvTongKet.Size = new System.Drawing.Size(1120, 460);
            this.dgvTongKet.TabIndex = 7;
            this.dgvTongKet.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvTongKet_CellFormatting);
            // 
            // lblThongKe
            // 
            this.lblThongKe.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblThongKe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblThongKe.Location = new System.Drawing.Point(20, 582);
            this.lblThongKe.Name = "lblThongKe";
            this.lblThongKe.Size = new System.Drawing.Size(1100, 24);
            this.lblThongKe.TabIndex = 8;
            this.lblThongKe.Text = "";
            // 
            // FrmTongKet
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1160, 620);
            this.Controls.Add(this.lblThongKe);
            this.Controls.Add(this.dgvTongKet);
            this.Controls.Add(this.btnXuat);
            this.Controls.Add(this.cboKy);
            this.Controls.Add(this.lblKy);
            this.Controls.Add(this.cboLop);
            this.Controls.Add(this.lblLop);
            this.Controls.Add(this.pnlDau);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular);
            this.ForeColor = System.Drawing.Color.FromArgb(38, 50, 46);
            this.MinimumSize = new System.Drawing.Size(1176, 659);
            this.Name = "FrmTongKet";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Tổng kết điểm";
            this.Load += new System.EventHandler(this.FrmTongKet_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTongKet)).EndInit();
            this.pnlDau.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlDau;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblLop;
        private System.Windows.Forms.ComboBox cboLop;
        private System.Windows.Forms.Label lblKy;
        private System.Windows.Forms.ComboBox cboKy;
        private System.Windows.Forms.Button btnXuat;
        private System.Windows.Forms.DataGridView dgvTongKet;
        private System.Windows.Forms.Label lblThongKe;
    }
}
