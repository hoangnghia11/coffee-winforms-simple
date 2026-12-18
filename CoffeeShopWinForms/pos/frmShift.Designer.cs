namespace CoffeeShopWinForms
{
    partial class frmShift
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
            this.grpMoCa = new System.Windows.Forms.GroupBox();
            this.btnMoCa = new System.Windows.Forms.Button();
            this.txtTienDauCa = new System.Windows.Forms.TextBox();
            this.lblTienDauCa = new System.Windows.Forms.Label();
            this.grpChotCa = new System.Windows.Forms.GroupBox();
            this.btnChotCa = new System.Windows.Forms.Button();
            this.txtGhiChuCa = new System.Windows.Forms.TextBox();
            this.lblGhiChuCa = new System.Windows.Forms.Label();
            this.txtTienCuoiCa = new System.Windows.Forms.TextBox();
            this.lblNhapTienCuoiCa = new System.Windows.Forms.Label();
            this.lblTienDuKien = new System.Windows.Forms.Label();
            this.lblDoanhThuTrongCa = new System.Windows.Forms.Label();
            this.lblSoTienDauCa = new System.Windows.Forms.Label();
            this.lblTrangThaiCa = new System.Windows.Forms.Label();
            this.grpLichSuCa = new System.Windows.Forms.GroupBox();
            this.dgvLichSuCa = new System.Windows.Forms.DataGridView();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.btnDong = new System.Windows.Forms.Button();
            this.grpMoCa.SuspendLayout();
            this.grpChotCa.SuspendLayout();
            this.grpLichSuCa.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLichSuCa)).BeginInit();
            this.SuspendLayout();
            // 
            // grpMoCa
            // 
            this.grpMoCa.Controls.Add(this.btnMoCa);
            this.grpMoCa.Controls.Add(this.txtTienDauCa);
            this.grpMoCa.Controls.Add(this.lblTienDauCa);
            this.grpMoCa.Location = new System.Drawing.Point(12, 12);
            this.grpMoCa.Name = "grpMoCa";
            this.grpMoCa.Size = new System.Drawing.Size(320, 210);
            this.grpMoCa.TabIndex = 0;
            this.grpMoCa.TabStop = false;
            this.grpMoCa.Text = "Mở ca làm việc";
            // 
            // lblTienDauCa
            // 
            this.lblTienDauCa.Location = new System.Drawing.Point(18, 40);
            this.lblTienDauCa.Name = "lblTienDauCa";
            this.lblTienDauCa.Size = new System.Drawing.Size(284, 16);
            this.lblTienDauCa.TabIndex = 0;
            this.lblTienDauCa.Text = "Tiền mặt đầu ca (VNĐ):";
            // 
            // txtTienDauCa
            // 
            this.txtTienDauCa.Location = new System.Drawing.Point(18, 66);
            this.txtTienDauCa.Name = "txtTienDauCa";
            this.txtTienDauCa.Size = new System.Drawing.Size(284, 20);
            this.txtTienDauCa.TabIndex = 1;
            // 
            // btnMoCa
            // 
            this.btnMoCa.Location = new System.Drawing.Point(18, 108);
            this.btnMoCa.Name = "btnMoCa";
            this.btnMoCa.Size = new System.Drawing.Size(284, 38);
            this.btnMoCa.TabIndex = 2;
            this.btnMoCa.Text = "Mở ca mới";
            this.btnMoCa.UseVisualStyleBackColor = true;
            this.btnMoCa.Click += new System.EventHandler(this.btnMoCa_Click);
            // 
            // grpChotCa
            // 
            this.grpChotCa.Controls.Add(this.btnChotCa);
            this.grpChotCa.Controls.Add(this.txtGhiChuCa);
            this.grpChotCa.Controls.Add(this.lblGhiChuCa);
            this.grpChotCa.Controls.Add(this.txtTienCuoiCa);
            this.grpChotCa.Controls.Add(this.lblNhapTienCuoiCa);
            this.grpChotCa.Controls.Add(this.lblTienDuKien);
            this.grpChotCa.Controls.Add(this.lblDoanhThuTrongCa);
            this.grpChotCa.Controls.Add(this.lblSoTienDauCa);
            this.grpChotCa.Controls.Add(this.lblTrangThaiCa);
            this.grpChotCa.Location = new System.Drawing.Point(344, 12);
            this.grpChotCa.Name = "grpChotCa";
            this.grpChotCa.Size = new System.Drawing.Size(424, 210);
            this.grpChotCa.TabIndex = 1;
            this.grpChotCa.TabStop = false;
            this.grpChotCa.Text = "Thông tin ca hiện tại & Chốt ca";
            // 
            // lblTrangThaiCa
            // 
            this.lblTrangThaiCa.Location = new System.Drawing.Point(16, 22);
            this.lblTrangThaiCa.Name = "lblTrangThaiCa";
            this.lblTrangThaiCa.Size = new System.Drawing.Size(392, 16);
            this.lblTrangThaiCa.TabIndex = 0;
            this.lblTrangThaiCa.Text = "Trạng thái: Chưa có ca làm việc nào đang mở.";
            // 
            // lblSoTienDauCa
            // 
            this.lblSoTienDauCa.Location = new System.Drawing.Point(16, 46);
            this.lblSoTienDauCa.Name = "lblSoTienDauCa";
            this.lblSoTienDauCa.Size = new System.Drawing.Size(192, 16);
            this.lblSoTienDauCa.TabIndex = 1;
            this.lblSoTienDauCa.Text = "Tiền đầu ca: 0 đ";
            // 
            // lblDoanhThuTrongCa
            // 
            this.lblDoanhThuTrongCa.Location = new System.Drawing.Point(216, 46);
            this.lblDoanhThuTrongCa.Name = "lblDoanhThuTrongCa";
            this.lblDoanhThuTrongCa.Size = new System.Drawing.Size(192, 16);
            this.lblDoanhThuTrongCa.TabIndex = 2;
            this.lblDoanhThuTrongCa.Text = "Doanh thu ca: 0 đ";
            // 
            // lblTienDuKien
            // 
            this.lblTienDuKien.Location = new System.Drawing.Point(16, 70);
            this.lblTienDuKien.Name = "lblTienDuKien";
            this.lblTienDuKien.Size = new System.Drawing.Size(392, 16);
            this.lblTienDuKien.TabIndex = 3;
            this.lblTienDuKien.Text = "Tiền dự kiến trong két: 0 đ";
            // 
            // lblNhapTienCuoiCa
            // 
            this.lblNhapTienCuoiCa.Location = new System.Drawing.Point(16, 98);
            this.lblNhapTienCuoiCa.Name = "lblNhapTienCuoiCa";
            this.lblNhapTienCuoiCa.Size = new System.Drawing.Size(130, 16);
            this.lblNhapTienCuoiCa.TabIndex = 4;
            this.lblNhapTienCuoiCa.Text = "Tiền cuối ca (VNĐ):";
            // 
            // txtTienCuoiCa
            // 
            this.txtTienCuoiCa.Location = new System.Drawing.Point(156, 95);
            this.txtTienCuoiCa.Name = "txtTienCuoiCa";
            this.txtTienCuoiCa.Size = new System.Drawing.Size(252, 20);
            this.txtTienCuoiCa.TabIndex = 5;
            // 
            // lblGhiChuCa
            // 
            this.lblGhiChuCa.Location = new System.Drawing.Point(16, 128);
            this.lblGhiChuCa.Name = "lblGhiChuCa";
            this.lblGhiChuCa.Size = new System.Drawing.Size(130, 16);
            this.lblGhiChuCa.TabIndex = 6;
            this.lblGhiChuCa.Text = "Ghi chú chốt ca:";
            // 
            // txtGhiChuCa
            // 
            this.txtGhiChuCa.Location = new System.Drawing.Point(156, 125);
            this.txtGhiChuCa.Name = "txtGhiChuCa";
            this.txtGhiChuCa.Size = new System.Drawing.Size(252, 20);
            this.txtGhiChuCa.TabIndex = 7;
            // 
            // btnChotCa
            // 
            this.btnChotCa.Location = new System.Drawing.Point(156, 158);
            this.btnChotCa.Name = "btnChotCa";
            this.btnChotCa.Size = new System.Drawing.Size(252, 36);
            this.btnChotCa.TabIndex = 8;
            this.btnChotCa.Text = "Chốt ca hiện tại";
            this.btnChotCa.UseVisualStyleBackColor = true;
            this.btnChotCa.Click += new System.EventHandler(this.btnChotCa_Click);
            // 
            // grpLichSuCa
            // 
            this.grpLichSuCa.Controls.Add(this.dgvLichSuCa);
            this.grpLichSuCa.Location = new System.Drawing.Point(12, 234);
            this.grpLichSuCa.Name = "grpLichSuCa";
            this.grpLichSuCa.Size = new System.Drawing.Size(756, 248);
            this.grpLichSuCa.TabIndex = 2;
            this.grpLichSuCa.TabStop = false;
            this.grpLichSuCa.Text = "Lịch sử 20 ca làm việc gần nhất";
            // 
            // dgvLichSuCa
            // 
            this.dgvLichSuCa.AllowUserToAddRows = false;
            this.dgvLichSuCa.AllowUserToDeleteRows = false;
            this.dgvLichSuCa.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLichSuCa.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLichSuCa.Location = new System.Drawing.Point(14, 24);
            this.dgvLichSuCa.MultiSelect = false;
            this.dgvLichSuCa.Name = "dgvLichSuCa";
            this.dgvLichSuCa.ReadOnly = true;
            this.dgvLichSuCa.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLichSuCa.Size = new System.Drawing.Size(728, 210);
            this.dgvLichSuCa.TabIndex = 0;
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.Location = new System.Drawing.Point(504, 494);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(126, 34);
            this.btnLamMoi.TabIndex = 3;
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.UseVisualStyleBackColor = true;
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            // 
            // btnDong
            // 
            this.btnDong.Location = new System.Drawing.Point(642, 494);
            this.btnDong.Name = "btnDong";
            this.btnDong.Size = new System.Drawing.Size(126, 34);
            this.btnDong.TabIndex = 4;
            this.btnDong.Text = "Đóng";
            this.btnDong.UseVisualStyleBackColor = true;
            this.btnDong.Click += new System.EventHandler(this.btnDong_Click);
            // 
            // frmShift
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(780, 540);
            this.Controls.Add(this.btnDong);
            this.Controls.Add(this.btnLamMoi);
            this.Controls.Add(this.grpLichSuCa);
            this.Controls.Add(this.grpChotCa);
            this.Controls.Add(this.grpMoCa);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frmShift";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "MỞ / CHỐT CA LÀM VIỆC - NGUYỄN VĂN COFFEE";
            this.Load += new System.EventHandler(this.frmShift_Load);
            this.grpMoCa.ResumeLayout(false);
            this.grpMoCa.PerformLayout();
            this.grpChotCa.ResumeLayout(false);
            this.grpChotCa.PerformLayout();
            this.grpLichSuCa.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLichSuCa)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.GroupBox grpMoCa;
        private System.Windows.Forms.Label lblTienDauCa;
        private System.Windows.Forms.TextBox txtTienDauCa;
        private System.Windows.Forms.Button btnMoCa;
        private System.Windows.Forms.GroupBox grpChotCa;
        private System.Windows.Forms.Label lblTrangThaiCa;
        private System.Windows.Forms.Label lblSoTienDauCa;
        private System.Windows.Forms.Label lblDoanhThuTrongCa;
        private System.Windows.Forms.Label lblTienDuKien;
        private System.Windows.Forms.Label lblNhapTienCuoiCa;
        private System.Windows.Forms.TextBox txtTienCuoiCa;
        private System.Windows.Forms.Label lblGhiChuCa;
        private System.Windows.Forms.TextBox txtGhiChuCa;
        private System.Windows.Forms.Button btnChotCa;
        private System.Windows.Forms.GroupBox grpLichSuCa;
        private System.Windows.Forms.DataGridView dgvLichSuCa;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Button btnDong;
    }
}
