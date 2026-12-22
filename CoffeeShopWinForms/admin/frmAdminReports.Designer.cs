namespace CoffeeShopWinForms
{
    partial class frmAdminReports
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.grpLoc = new System.Windows.Forms.GroupBox();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.btnThongKe = new System.Windows.Forms.Button();
            this.dtpDenNgay = new System.Windows.Forms.DateTimePicker();
            this.lblDenNgay = new System.Windows.Forms.Label();
            this.dtpTuNgay = new System.Windows.Forms.DateTimePicker();
            this.lblTuNgay = new System.Windows.Forms.Label();
            this.grpTongQuan = new System.Windows.Forms.GroupBox();
            this.lblChuyenKhoan = new System.Windows.Forms.Label();
            this.lblTienMat = new System.Windows.Forms.Label();
            this.lblTongDoanhThu = new System.Windows.Forms.Label();
            this.lblDonHuy = new System.Windows.Forms.Label();
            this.lblTongDon = new System.Windows.Forms.Label();
            this.grpChiTietMon = new System.Windows.Forms.GroupBox();
            this.dgvThongKeMon = new System.Windows.Forms.DataGridView();
            this.colTenMon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSoLuongBan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDoanhThuMon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnDong = new System.Windows.Forms.Button();
            this.grpLoc.SuspendLayout();
            this.grpTongQuan.SuspendLayout();
            this.grpChiTietMon.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvThongKeMon)).BeginInit();
            this.SuspendLayout();
            // 
            // grpLoc
            // 
            this.grpLoc.Controls.Add(this.btnLamMoi);
            this.grpLoc.Controls.Add(this.btnThongKe);
            this.grpLoc.Controls.Add(this.dtpDenNgay);
            this.grpLoc.Controls.Add(this.lblDenNgay);
            this.grpLoc.Controls.Add(this.dtpTuNgay);
            this.grpLoc.Controls.Add(this.lblTuNgay);
            this.grpLoc.Location = new System.Drawing.Point(12, 12);
            this.grpLoc.Name = "grpLoc";
            this.grpLoc.Size = new System.Drawing.Size(796, 62);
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
            // btnThongKe
            // 
            this.btnThongKe.Location = new System.Drawing.Point(440, 22);
            this.btnThongKe.Name = "btnThongKe";
            this.btnThongKe.Size = new System.Drawing.Size(100, 26);
            this.btnThongKe.TabIndex = 4;
            this.btnThongKe.Text = "Thống kê";
            this.btnThongKe.UseVisualStyleBackColor = true;
            this.btnThongKe.Click += new System.EventHandler(this.btnThongKe_Click);
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.Location = new System.Drawing.Point(552, 22);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(95, 26);
            this.btnLamMoi.TabIndex = 5;
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.UseVisualStyleBackColor = true;
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            // 
            // grpTongQuan
            // 
            this.grpTongQuan.Controls.Add(this.lblChuyenKhoan);
            this.grpTongQuan.Controls.Add(this.lblTienMat);
            this.grpTongQuan.Controls.Add(this.lblTongDoanhThu);
            this.grpTongQuan.Controls.Add(this.lblDonHuy);
            this.grpTongQuan.Controls.Add(this.lblTongDon);
            this.grpTongQuan.Location = new System.Drawing.Point(12, 84);
            this.grpTongQuan.Name = "grpTongQuan";
            this.grpTongQuan.Size = new System.Drawing.Size(796, 86);
            this.grpTongQuan.TabIndex = 1;
            this.grpTongQuan.TabStop = false;
            this.grpTongQuan.Text = "Tổng quan doanh thu";
            // 
            // lblTongDon
            // 
            this.lblTongDon.AutoSize = true;
            this.lblTongDon.Location = new System.Drawing.Point(15, 26);
            this.lblTongDon.Name = "lblTongDon";
            this.lblTongDon.Size = new System.Drawing.Size(115, 13);
            this.lblTongDon.TabIndex = 0;
            this.lblTongDon.Text = "Đơn thành công: 0";
            // 
            // lblDonHuy
            // 
            this.lblDonHuy.AutoSize = true;
            this.lblDonHuy.Location = new System.Drawing.Point(275, 26);
            this.lblDonHuy.Name = "lblDonHuy";
            this.lblDonHuy.Size = new System.Drawing.Size(85, 13);
            this.lblDonHuy.TabIndex = 1;
            this.lblDonHuy.Text = "Đơn đã hủy: 0";
            // 
            // lblTongDoanhThu
            // 
            this.lblTongDoanhThu.AutoSize = true;
            this.lblTongDoanhThu.Location = new System.Drawing.Point(520, 26);
            this.lblTongDoanhThu.Name = "lblTongDoanhThu";
            this.lblTongDoanhThu.Size = new System.Drawing.Size(120, 13);
            this.lblTongDoanhThu.TabIndex = 2;
            this.lblTongDoanhThu.Text = "Tổng doanh thu: 0 đ";
            // 
            // lblTienMat
            // 
            this.lblTienMat.AutoSize = true;
            this.lblTienMat.Location = new System.Drawing.Point(15, 56);
            this.lblTienMat.Name = "lblTienMat";
            this.lblTienMat.Size = new System.Drawing.Size(85, 13);
            this.lblTienMat.TabIndex = 3;
            this.lblTienMat.Text = "Tiền mặt: 0 đ";
            // 
            // lblChuyenKhoan
            // 
            this.lblChuyenKhoan.AutoSize = true;
            this.lblChuyenKhoan.Location = new System.Drawing.Point(275, 56);
            this.lblChuyenKhoan.Name = "lblChuyenKhoan";
            this.lblChuyenKhoan.Size = new System.Drawing.Size(110, 13);
            this.lblChuyenKhoan.TabIndex = 4;
            this.lblChuyenKhoan.Text = "Chuyển khoản: 0 đ";
            // 
            // grpChiTietMon
            // 
            this.grpChiTietMon.Controls.Add(this.dgvThongKeMon);
            this.grpChiTietMon.Location = new System.Drawing.Point(12, 180);
            this.grpChiTietMon.Name = "grpChiTietMon";
            this.grpChiTietMon.Size = new System.Drawing.Size(796, 286);
            this.grpChiTietMon.TabIndex = 2;
            this.grpChiTietMon.TabStop = false;
            this.grpChiTietMon.Text = "Chi tiết món đã bán";
            // 
            // dgvThongKeMon
            // 
            this.dgvThongKeMon.AllowUserToAddRows = false;
            this.dgvThongKeMon.AllowUserToDeleteRows = false;
            this.dgvThongKeMon.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvThongKeMon.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvThongKeMon.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colTenMon,
            this.colSoLuongBan,
            this.colDoanhThuMon});
            this.dgvThongKeMon.Location = new System.Drawing.Point(15, 22);
            this.dgvThongKeMon.MultiSelect = false;
            this.dgvThongKeMon.Name = "dgvThongKeMon";
            this.dgvThongKeMon.ReadOnly = true;
            this.dgvThongKeMon.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvThongKeMon.Size = new System.Drawing.Size(766, 250);
            this.dgvThongKeMon.TabIndex = 0;
            // 
            // colTenMon
            // 
            this.colTenMon.DataPropertyName = "Tên món";
            this.colTenMon.FillWeight = 220F;
            this.colTenMon.HeaderText = "Tên món";
            this.colTenMon.Name = "colTenMon";
            this.colTenMon.ReadOnly = true;
            // 
            // colSoLuongBan
            // 
            this.colSoLuongBan.DataPropertyName = "Số lượng bán";
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colSoLuongBan.DefaultCellStyle = dataGridViewCellStyle1;
            this.colSoLuongBan.FillWeight = 100F;
            this.colSoLuongBan.HeaderText = "Số lượng bán";
            this.colSoLuongBan.Name = "colSoLuongBan";
            this.colSoLuongBan.ReadOnly = true;
            // 
            // colDoanhThuMon
            // 
            this.colDoanhThuMon.DataPropertyName = "Doanh thu món";
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle2.Format = "#,##0";
            this.colDoanhThuMon.DefaultCellStyle = dataGridViewCellStyle2;
            this.colDoanhThuMon.FillWeight = 130F;
            this.colDoanhThuMon.HeaderText = "Doanh thu món";
            this.colDoanhThuMon.Name = "colDoanhThuMon";
            this.colDoanhThuMon.ReadOnly = true;
            // 
            // btnDong
            // 
            this.btnDong.Location = new System.Drawing.Point(698, 476);
            this.btnDong.Name = "btnDong";
            this.btnDong.Size = new System.Drawing.Size(110, 32);
            this.btnDong.TabIndex = 3;
            this.btnDong.Text = "Đóng";
            this.btnDong.UseVisualStyleBackColor = true;
            this.btnDong.Click += new System.EventHandler(this.btnDong_Click);
            // 
            // frmAdminReports
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(820, 520);
            this.Controls.Add(this.btnDong);
            this.Controls.Add(this.grpChiTietMon);
            this.Controls.Add(this.grpTongQuan);
            this.Controls.Add(this.grpLoc);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frmAdminReports";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "BÁO CÁO THỐNG KÊ - NGUYỄN VĂN COFFEE";
            this.Load += new System.EventHandler(this.frmAdminReports_Load);
            this.grpLoc.ResumeLayout(false);
            this.grpLoc.PerformLayout();
            this.grpTongQuan.ResumeLayout(false);
            this.grpTongQuan.PerformLayout();
            this.grpChiTietMon.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvThongKeMon)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpLoc;
        private System.Windows.Forms.Label lblTuNgay;
        private System.Windows.Forms.DateTimePicker dtpTuNgay;
        private System.Windows.Forms.Label lblDenNgay;
        private System.Windows.Forms.DateTimePicker dtpDenNgay;
        private System.Windows.Forms.Button btnThongKe;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.GroupBox grpTongQuan;
        private System.Windows.Forms.Label lblTongDon;
        private System.Windows.Forms.Label lblDonHuy;
        private System.Windows.Forms.Label lblTongDoanhThu;
        private System.Windows.Forms.Label lblTienMat;
        private System.Windows.Forms.Label lblChuyenKhoan;
        private System.Windows.Forms.GroupBox grpChiTietMon;
        private System.Windows.Forms.DataGridView dgvThongKeMon;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenMon;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSoLuongBan;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDoanhThuMon;
        private System.Windows.Forms.Button btnDong;
    }
}
