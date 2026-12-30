namespace QLDiemHocSinh
{
    partial class FrmTrongSo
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
            this.lblHeSo = new System.Windows.Forms.Label();
            this.dgvHeSo = new System.Windows.Forms.DataGridView();
            this.lblThamSo = new System.Windows.Forms.Label();
            this.dgvThamSo = new System.Windows.Forms.DataGridView();
            this.btnLuu = new System.Windows.Forms.Button();
            this.btnDong = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHeSo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvThamSo)).BeginInit();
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
            this.pnlDau.Size = new System.Drawing.Size(680, 54);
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
            this.lblTieuDe.Text = "Trọng số và quy định";
            // 
            // lblHeSo
            // 
            this.lblHeSo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblHeSo.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblHeSo.Location = new System.Drawing.Point(20, 66);
            this.lblHeSo.Name = "lblHeSo";
            this.lblHeSo.Size = new System.Drawing.Size(400, 24);
            this.lblHeSo.TabIndex = 2;
            this.lblHeSo.Text = "Trọng số từng loại điểm";
            // 
            // dgvHeSo
            // 
            this.dgvHeSo.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right) | System.Windows.Forms.AnchorStyles.Bottom)));
            this.dgvHeSo.Location = new System.Drawing.Point(20, 94);
            this.dgvHeSo.Name = "dgvHeSo";
            this.dgvHeSo.Size = new System.Drawing.Size(640, 122);
            this.dgvHeSo.TabIndex = 3;
            // 
            // lblThamSo
            // 
            this.lblThamSo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblThamSo.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblThamSo.Location = new System.Drawing.Point(20, 232);
            this.lblThamSo.Name = "lblThamSo";
            this.lblThamSo.Size = new System.Drawing.Size(400, 24);
            this.lblThamSo.TabIndex = 4;
            this.lblThamSo.Text = "Quy định dùng khi xét";
            // 
            // dgvThamSo
            // 
            this.dgvThamSo.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right) | System.Windows.Forms.AnchorStyles.Bottom)));
            this.dgvThamSo.Location = new System.Drawing.Point(20, 260);
            this.dgvThamSo.Name = "dgvThamSo";
            this.dgvThamSo.Size = new System.Drawing.Size(640, 150);
            this.dgvThamSo.TabIndex = 5;
            // 
            // btnLuu
            // 
            this.btnLuu.BackColor = System.Drawing.Color.FromArgb(30, 92, 74);
            this.btnLuu.ForeColor = System.Drawing.Color.White;
            this.btnLuu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLuu.UseVisualStyleBackColor = false;
            this.btnLuu.Location = new System.Drawing.Point(440, 440);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(104, 32);
            this.btnLuu.TabIndex = 6;
            this.btnLuu.Text = "Lưu";
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // btnDong
            // 
            this.btnDong.BackColor = System.Drawing.Color.FromArgb(232, 241, 237);
            this.btnDong.ForeColor = System.Drawing.Color.FromArgb(30, 92, 74);
            this.btnDong.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDong.UseVisualStyleBackColor = false;
            this.btnDong.Location = new System.Drawing.Point(556, 440);
            this.btnDong.Name = "btnDong";
            this.btnDong.Size = new System.Drawing.Size(104, 32);
            this.btnDong.TabIndex = 7;
            this.btnDong.Text = "Đóng";
            this.btnDong.Click += new System.EventHandler(this.btnDong_Click);
            // 
            // FrmTrongSo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(680, 500);
            this.Controls.Add(this.btnDong);
            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.dgvThamSo);
            this.Controls.Add(this.lblThamSo);
            this.Controls.Add(this.dgvHeSo);
            this.Controls.Add(this.lblHeSo);
            this.Controls.Add(this.pnlDau);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular);
            this.ForeColor = System.Drawing.Color.FromArgb(38, 50, 46);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmTrongSo";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Trọng số và quy định";
            this.Load += new System.EventHandler(this.FrmTrongSo_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvHeSo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvThamSo)).EndInit();
            this.pnlDau.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlDau;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblHeSo;
        private System.Windows.Forms.DataGridView dgvHeSo;
        private System.Windows.Forms.Label lblThamSo;
        private System.Windows.Forms.DataGridView dgvThamSo;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnDong;
    }
}
