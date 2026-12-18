namespace CoffeeShopWinForms
{
    partial class frmAdminCashFlow
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.grpLoc = new System.Windows.Forms.GroupBox();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.btnLoc = new System.Windows.Forms.Button();
            this.dtpDenNgay = new System.Windows.Forms.DateTimePicker();
            this.lblDenNgay = new System.Windows.Forms.Label();
            this.dtpTuNgay = new System.Windows.Forms.DateTimePicker();
            this.lblTuNgay = new System.Windows.Forms.Label();
            this.grpTongHop = new System.Windows.Forms.GroupBox();
            this.lblTongChenhLech = new System.Windows.Forms.Label();
            this.lblTongDoanhThu = new System.Windows.Forms.Label();
            this.lblTongCa = new System.Windows.Forms.Label();
            this.dgvTienCa = new System.Windows.Forms.DataGridView();
            this.btnDong = new System.Windows.Forms.Button();
            this.grpLoc.SuspendLayout();
            this.grpTongHop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTienCa)).BeginInit();
            this.SuspendLayout();
            // 
            // grpLoc
            // 
            this.grpLoc.Controls.Add(this.btnLamMoi);
            this.grpLoc.Controls.Add(this.btnLoc);
            this.grpLoc.Controls.Add(this.dtpDenNgay);
            this.grpLoc.Controls.Add(this.lblDenNgay);
            this.grpLoc.Controls.Add(this.dtpTuNgay);
            this.grpLoc.Controls.Add(this.lblTuNgay);
            this.grpLoc.Location = new System.Drawing.Point(12, 12);
            this.grpLoc.Name = "grpLoc";
            this.grpLoc.Size = new System.Drawing.Size(896, 62);
            this.grpLoc.TabIndex = 0;
            this.grpLoc.TabStop = false;
            this.grpLoc.Text = "Lọc theo thời gian";
            // 
            // lblTuNgay
            // 
            this.lblTuNgay.AutoSize = true;
            this.lblTuNgay.Location = new System.Drawing.Point(15, 28);
            this.lblTuNgay.Name = "lblTuNgay";
            this.lblTuNgay.Size = new System.Drawing.Size(52, 13);
            this.lblTuNgay.TabIndex = 0;
            this.lblTuNgay.Text = "Từ ngày:";
            // 
            // dtpTuNgay
            // 
            this.dtpTuNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTuNgay.Location = new System.Drawing.Point(78, 25);
            this.dtpTuNgay.Name = "dtpTuNgay";
            this.dtpTuNgay.Size = new System.Drawing.Size(125, 20);
            this.dtpTuNgay.TabIndex = 1;
            // 
            // lblDenNgay
            // 
            this.lblDenNgay.AutoSize = true;
            this.lblDenNgay.Location = new System.Drawing.Point(223, 28);
            this.lblDenNgay.Name = "lblDenNgay";
            this.lblDenNgay.Size = new System.Drawing.Size(58, 13);
            this.lblDenNgay.TabIndex = 2;
            this.lblDenNgay.Text = "Đến ngày:";
            // 
            // dtpDenNgay
            // 
            this.dtpDenNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDenNgay.Location = new System.Drawing.Point(292, 25);
            this.dtpDenNgay.Name = "dtpDenNgay";
            this.dtpDenNgay.Size = new System.Drawing.Size(125, 20);
            this.dtpDenNgay.TabIndex = 3;
            // 
            // btnLoc
            // 
            this.btnLoc.Location = new System.Drawing.Point(440, 22);
            this.btnLoc.Name = "btnLoc";
            this.btnLoc.Size = new System.Drawing.Size(115, 26);
            this.btnLoc.TabIndex = 4;
            this.btnLoc.Text = "Xem tiền ca";
            this.btnLoc.UseVisualStyleBackColor = true;
            this.btnLoc.Click += new System.EventHandler(this.btnLoc_Click);
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.Location = new System.Drawing.Point(567, 22);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(95, 26);
            this.btnLamMoi.TabIndex = 5;
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.UseVisualStyleBackColor = true;
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            // 
            // grpTongHop
            // 
            this.grpTongHop.Controls.Add(this.lblTongChenhLech);
            this.grpTongHop.Controls.Add(this.lblTongDoanhThu);
            this.grpTongHop.Controls.Add(this.lblTongCa);
            this.grpTongHop.Location = new System.Drawing.Point(12, 84);
            this.grpTongHop.Name = "grpTongHop";
            this.grpTongHop.Size = new System.Drawing.Size(896, 54);
            this.grpTongHop.TabIndex = 1;
            this.grpTongHop.TabStop = false;
            this.grpTongHop.Text = "Tổng hợp tiền ca";
            // 
            // lblTongCa
            // 
            this.lblTongCa.AutoSize = true;
            this.lblTongCa.Location = new System.Drawing.Point(15, 24);
            this.lblTongCa.Name = "lblTongCa";
            this.lblTongCa.Size = new System.Drawing.Size(80, 13);
            this.lblTongCa.TabIndex = 0;
            this.lblTongCa.Text = "Tổng số ca: 0";
            // 
            // lblTongDoanhThu
            // 
            this.lblTongDoanhThu.AutoSize = true;
            this.lblTongDoanhThu.Location = new System.Drawing.Point(250, 24);
            this.lblTongDoanhThu.Name = "lblTongDoanhThu";
            this.lblTongDoanhThu.Size = new System.Drawing.Size(135, 13);
            this.lblTongDoanhThu.TabIndex = 1;
            this.lblTongDoanhThu.Text = "Tổng doanh thu ca: 0 đ";
            // 
            // lblTongChenhLech
            // 
            this.lblTongChenhLech.AutoSize = true;
            this.lblTongChenhLech.Location = new System.Drawing.Point(540, 24);
            this.lblTongChenhLech.Name = "lblTongChenhLech";
            this.lblTongChenhLech.Size = new System.Drawing.Size(125, 13);
            this.lblTongChenhLech.TabIndex = 2;
            this.lblTongChenhLech.Text = "Tổng chênh lệch: 0 đ";
            // 
            // dgvTienCa
            // 
            this.dgvTienCa.AllowUserToAddRows = false;
            this.dgvTienCa.AllowUserToDeleteRows = false;
            this.dgvTienCa.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTienCa.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTienCa.Location = new System.Drawing.Point(12, 148);
            this.dgvTienCa.MultiSelect = false;
            this.dgvTienCa.Name = "dgvTienCa";
            this.dgvTienCa.ReadOnly = true;
            this.dgvTienCa.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTienCa.Size = new System.Drawing.Size(896, 318);
            this.dgvTienCa.TabIndex = 2;
            // 
            // btnDong
            // 
            this.btnDong.Location = new System.Drawing.Point(798, 476);
            this.btnDong.Name = "btnDong";
            this.btnDong.Size = new System.Drawing.Size(110, 32);
            this.btnDong.TabIndex = 3;
            this.btnDong.Text = "Đóng";
            this.btnDong.UseVisualStyleBackColor = true;
            this.btnDong.Click += new System.EventHandler(this.btnDong_Click);
            // 
            // frmAdminCashFlow
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(920, 520);
            this.Controls.Add(this.btnDong);
            this.Controls.Add(this.dgvTienCa);
            this.Controls.Add(this.grpTongHop);
            this.Controls.Add(this.grpLoc);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frmAdminCashFlow";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "QUẢN LÝ TIỀN CA - NGUYỄN VĂN COFFEE";
            this.Load += new System.EventHandler(this.frmAdminCashFlow_Load);
            this.grpLoc.ResumeLayout(false);
            this.grpLoc.PerformLayout();
            this.grpTongHop.ResumeLayout(false);
            this.grpTongHop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTienCa)).EndInit();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.GroupBox grpLoc;
        private System.Windows.Forms.Label lblTuNgay;
        private System.Windows.Forms.DateTimePicker dtpTuNgay;
        private System.Windows.Forms.Label lblDenNgay;
        private System.Windows.Forms.DateTimePicker dtpDenNgay;
        private System.Windows.Forms.Button btnLoc;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.GroupBox grpTongHop;
        private System.Windows.Forms.Label lblTongCa;
        private System.Windows.Forms.Label lblTongDoanhThu;
        private System.Windows.Forms.Label lblTongChenhLech;
        private System.Windows.Forms.DataGridView dgvTienCa;
        private System.Windows.Forms.Button btnDong;
    }
}
