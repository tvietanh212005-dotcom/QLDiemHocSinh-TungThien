namespace QLDiemHocSinh
{
    partial class FrmXetLenLop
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
            this.lblKQ = new System.Windows.Forms.Label();
            this.cboKetQua = new System.Windows.Forms.ComboBox();
            this.lblTim = new System.Windows.Forms.Label();
            this.txtTim = new System.Windows.Forms.TextBox();
            this.btnTim = new System.Windows.Forms.Button();
            this.btnXuat = new System.Windows.Forms.Button();
            this.dgvXet = new System.Windows.Forms.DataGridView();
            this.dgvMon = new System.Windows.Forms.DataGridView();
            this.lblCanCu = new System.Windows.Forms.Label();
            this.lblThongKe = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvXet)).BeginInit();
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
            this.pnlDau.Size = new System.Drawing.Size(1240, 54);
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
            this.lblTieuDe.Text = "Xét lên lớp cuối năm";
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
            // lblKQ
            // 
            this.lblKQ.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblKQ.Location = new System.Drawing.Point(226, 70);
            this.lblKQ.Name = "lblKQ";
            this.lblKQ.Size = new System.Drawing.Size(58, 24);
            this.lblKQ.TabIndex = 4;
            this.lblKQ.Text = "Kết quả";
            // 
            // cboKetQua
            // 
            this.cboKetQua.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboKetQua.Items.AddRange(new object[] {
            "Tất cả kết quả",
            "Được lên lớp",
            "Hoàn thành chương trình",
            "Đánh giá lại trong hè",
            "Rèn luyện trong hè",
            "Không được lên lớp",
            "Chưa đủ dữ liệu"});
            this.cboKetQua.Location = new System.Drawing.Point(286, 70);
            this.cboKetQua.Name = "cboKetQua";
            this.cboKetQua.Size = new System.Drawing.Size(200, 25);
            this.cboKetQua.TabIndex = 5;
            this.cboKetQua.SelectedIndexChanged += new System.EventHandler(this.ChonLai);
            // 
            // lblTim
            // 
            this.lblTim.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTim.Location = new System.Drawing.Point(506, 70);
            this.lblTim.Name = "lblTim";
            this.lblTim.Size = new System.Drawing.Size(86, 24);
            this.lblTim.TabIndex = 6;
            this.lblTim.Text = "Tên hoặc mã";
            // 
            // txtTim
            // 
            this.txtTim.MaxLength = 50;
            this.txtTim.Location = new System.Drawing.Point(594, 70);
            this.txtTim.Name = "txtTim";
            this.txtTim.Size = new System.Drawing.Size(170, 25);
            this.txtTim.TabIndex = 7;
            // 
            // btnTim
            // 
            this.btnTim.BackColor = System.Drawing.Color.FromArgb(30, 92, 74);
            this.btnTim.ForeColor = System.Drawing.Color.White;
            this.btnTim.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTim.UseVisualStyleBackColor = false;
            this.btnTim.Location = new System.Drawing.Point(774, 66);
            this.btnTim.Name = "btnTim";
            this.btnTim.Size = new System.Drawing.Size(74, 32);
            this.btnTim.TabIndex = 8;
            this.btnTim.Text = "Tìm";
            this.btnTim.Click += new System.EventHandler(this.ChonLai);
            // 
            // btnXuat
            // 
            this.btnXuat.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnXuat.BackColor = System.Drawing.Color.FromArgb(232, 241, 237);
            this.btnXuat.ForeColor = System.Drawing.Color.FromArgb(30, 92, 74);
            this.btnXuat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXuat.UseVisualStyleBackColor = false;
            this.btnXuat.Location = new System.Drawing.Point(1120, 66);
            this.btnXuat.Name = "btnXuat";
            this.btnXuat.Size = new System.Drawing.Size(100, 32);
            this.btnXuat.TabIndex = 9;
            this.btnXuat.Text = "Xuất CSV";
            this.btnXuat.Click += new System.EventHandler(this.btnXuat_Click);
            // 
            // dgvXet
            // 
            this.dgvXet.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right) | System.Windows.Forms.AnchorStyles.Bottom)));
            this.dgvXet.Location = new System.Drawing.Point(20, 110);
            this.dgvXet.Name = "dgvXet";
            this.dgvXet.Size = new System.Drawing.Size(836, 500);
            this.dgvXet.TabIndex = 10;
            this.dgvXet.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvXet_CellClick);
            this.dgvXet.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvXet_CellFormatting);
            // 
            // dgvMon
            // 
            this.dgvMon.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right) | System.Windows.Forms.AnchorStyles.Bottom)));
            this.dgvMon.Location = new System.Drawing.Point(872, 110);
            this.dgvMon.Name = "dgvMon";
            this.dgvMon.Size = new System.Drawing.Size(348, 302);
            this.dgvMon.TabIndex = 11;
            // 
            // lblCanCu
            // 
            this.lblCanCu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCanCu.BackColor = System.Drawing.Color.FromArgb(232, 241, 237);
            this.lblCanCu.Padding = new System.Windows.Forms.Padding(8);
            this.lblCanCu.Location = new System.Drawing.Point(872, 422);
            this.lblCanCu.Name = "lblCanCu";
            this.lblCanCu.Size = new System.Drawing.Size(348, 188);
            this.lblCanCu.TabIndex = 12;
            this.lblCanCu.Text = "";
            // 
            // lblThongKe
            // 
            this.lblThongKe.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblThongKe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblThongKe.Location = new System.Drawing.Point(20, 622);
            this.lblThongKe.Name = "lblThongKe";
            this.lblThongKe.Size = new System.Drawing.Size(1200, 24);
            this.lblThongKe.TabIndex = 13;
            this.lblThongKe.Text = "";
            // 
            // FrmXetLenLop
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1240, 660);
            this.Controls.Add(this.lblThongKe);
            this.Controls.Add(this.lblCanCu);
            this.Controls.Add(this.dgvMon);
            this.Controls.Add(this.dgvXet);
            this.Controls.Add(this.btnXuat);
            this.Controls.Add(this.btnTim);
            this.Controls.Add(this.txtTim);
            this.Controls.Add(this.lblTim);
            this.Controls.Add(this.cboKetQua);
            this.Controls.Add(this.lblKQ);
            this.Controls.Add(this.cboLop);
            this.Controls.Add(this.lblLop);
            this.Controls.Add(this.pnlDau);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular);
            this.ForeColor = System.Drawing.Color.FromArgb(38, 50, 46);
            this.MinimumSize = new System.Drawing.Size(1256, 699);
            this.Name = "FrmXetLenLop";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Xét lên lớp";
            this.Load += new System.EventHandler(this.FrmXetLenLop_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvXet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMon)).EndInit();
            this.pnlDau.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlDau;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblLop;
        private System.Windows.Forms.ComboBox cboLop;
        private System.Windows.Forms.Label lblKQ;
        private System.Windows.Forms.ComboBox cboKetQua;
        private System.Windows.Forms.Label lblTim;
        private System.Windows.Forms.TextBox txtTim;
        private System.Windows.Forms.Button btnTim;
        private System.Windows.Forms.Button btnXuat;
        private System.Windows.Forms.DataGridView dgvXet;
        private System.Windows.Forms.DataGridView dgvMon;
        private System.Windows.Forms.Label lblCanCu;
        private System.Windows.Forms.Label lblThongKe;
    }
}
