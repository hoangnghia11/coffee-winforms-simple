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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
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
            this.colMaCa = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNhanVien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBatDau = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colKetThuc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDauCa = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDoanhThu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDuKien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colThucTe = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colChenhLech = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTrangThai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGhiChu = new System.Windows.Forms.DataGridViewTextBoxColumn();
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
            this.dgvTienCa.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMaCa,
            this.colNhanVien,
            this.colBatDau,
            this.colKetThuc,
            this.colDauCa,
            this.colDoanhThu,
            this.colDuKien,
            this.colThucTe,
            this.colChenhLech,
            this.colTrangThai,
            this.colGhiChu});
            this.dgvTienCa.Location = new System.Drawing.Point(12, 148);
            this.dgvTienCa.MultiSelect = false;
            this.dgvTienCa.Name = "dgvTienCa";
            this.dgvTienCa.ReadOnly = true;
            this.dgvTienCa.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTienCa.Size = new System.Drawing.Size(896, 318);
            this.dgvTienCa.TabIndex = 2;
            // 
            // colMaCa
            // 
            this.colMaCa.DataPropertyName = "Mã ca";
            this.colMaCa.FillWeight = 50F;
            this.colMaCa.HeaderText = "Mã ca";
            this.colMaCa.Name = "colMaCa";
            this.colMaCa.ReadOnly = true;
            // 
            // colNhanVien
            // 
            this.colNhanVien.DataPropertyName = "Nhân viên";
            this.colNhanVien.FillWeight = 105F;
            this.colNhanVien.HeaderText = "Nhân viên";
            this.colNhanVien.Name = "colNhanVien";
            this.colNhanVien.ReadOnly = true;
            // 
            // colBatDau
            // 
            this.colBatDau.DataPropertyName = "Bắt đầu";
            dataGridViewCellStyle1.Format = "dd/MM/yyyy HH:mm";
            this.colBatDau.DefaultCellStyle = dataGridViewCellStyle1;
            this.colBatDau.FillWeight = 108F;
            this.colBatDau.HeaderText = "Bắt đầu";
            this.colBatDau.Name = "colBatDau";
            this.colBatDau.ReadOnly = true;
            // 
            // colKetThuc
            // 
            this.colKetThuc.DataPropertyName = "Kết thúc";
            dataGridViewCellStyle2.Format = "dd/MM/yyyy HH:mm";
            this.colKetThuc.DefaultCellStyle = dataGridViewCellStyle2;
            this.colKetThuc.FillWeight = 108F;
            this.colKetThuc.HeaderText = "Kết thúc";
            this.colKetThuc.Name = "colKetThuc";
            this.colKetThuc.ReadOnly = true;
            // 
            // colDauCa
            // 
            this.colDauCa.DataPropertyName = "Đầu ca";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle3.Format = "#,##0";
            this.colDauCa.DefaultCellStyle = dataGridViewCellStyle3;
            this.colDauCa.FillWeight = 75F;
            this.colDauCa.HeaderText = "Đầu ca";
            this.colDauCa.Name = "colDauCa";
            this.colDauCa.ReadOnly = true;
            // 
            // colDoanhThu
            // 
            this.colDoanhThu.DataPropertyName = "Doanh thu";
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle4.Format = "#,##0";
            this.colDoanhThu.DefaultCellStyle = dataGridViewCellStyle4;
            this.colDoanhThu.FillWeight = 78F;
            this.colDoanhThu.HeaderText = "Doanh thu";
            this.colDoanhThu.Name = "colDoanhThu";
            this.colDoanhThu.ReadOnly = true;
            // 
            // colDuKien
            // 
            this.colDuKien.DataPropertyName = "Dự kiến";
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle5.Format = "#,##0";
            this.colDuKien.DefaultCellStyle = dataGridViewCellStyle5;
            this.colDuKien.FillWeight = 75F;
            this.colDuKien.HeaderText = "Dự kiến";
            this.colDuKien.Name = "colDuKien";
            this.colDuKien.ReadOnly = true;
            // 
            // colThucTe
            // 
            this.colThucTe.DataPropertyName = "Thực tế";
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle6.Format = "#,##0";
            this.colThucTe.DefaultCellStyle = dataGridViewCellStyle6;
            this.colThucTe.FillWeight = 75F;
            this.colThucTe.HeaderText = "Thực tế";
            this.colThucTe.Name = "colThucTe";
            this.colThucTe.ReadOnly = true;
            // 
            // colChenhLech
            // 
            this.colChenhLech.DataPropertyName = "Chênh lệch";
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle7.Format = "#,##0";
            this.colChenhLech.DefaultCellStyle = dataGridViewCellStyle7;
            this.colChenhLech.FillWeight = 78F;
            this.colChenhLech.HeaderText = "Chênh lệch";
            this.colChenhLech.Name = "colChenhLech";
            this.colChenhLech.ReadOnly = true;
            // 
            // colTrangThai
            // 
            this.colTrangThai.DataPropertyName = "Trạng thái";
            this.colTrangThai.FillWeight = 68F;
            this.colTrangThai.HeaderText = "Trạng thái";
            this.colTrangThai.Name = "colTrangThai";
            this.colTrangThai.ReadOnly = true;
            // 
            // colGhiChu
            // 
            this.colGhiChu.DataPropertyName = "Ghi chú";
            this.colGhiChu.FillWeight = 95F;
            this.colGhiChu.HeaderText = "Ghi chú";
            this.colGhiChu.Name = "colGhiChu";
            this.colGhiChu.ReadOnly = true;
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

        #endregion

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
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaCa;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNhanVien;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBatDau;
        private System.Windows.Forms.DataGridViewTextBoxColumn colKetThuc;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDauCa;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDoanhThu;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDuKien;
        private System.Windows.Forms.DataGridViewTextBoxColumn colThucTe;
        private System.Windows.Forms.DataGridViewTextBoxColumn colChenhLech;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTrangThai;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGhiChu;
        private System.Windows.Forms.Button btnDong;
    }
}
