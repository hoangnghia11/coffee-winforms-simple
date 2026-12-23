namespace CoffeeShopWinForms
{
    partial class frmChotCa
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
            this.grpThongTinCa = new System.Windows.Forms.GroupBox();
            this.lblTienDuKien = new System.Windows.Forms.Label();
            this.lblDoanhThuCa = new System.Windows.Forms.Label();
            this.lblSoTienDauCa = new System.Windows.Forms.Label();
            this.lblThongTinCa = new System.Windows.Forms.Label();
            this.lblCanhBao = new System.Windows.Forms.Label();
            this.grpChotTien = new System.Windows.Forms.GroupBox();
            this.txtGhiChuCa = new System.Windows.Forms.TextBox();
            this.lblGhiChuCa = new System.Windows.Forms.Label();
            this.txtTienCuoiCa = new System.Windows.Forms.TextBox();
            this.lblNhapTienCuoiCa = new System.Windows.Forms.Label();
            this.btnChotCa = new System.Windows.Forms.Button();
            this.btnHuy = new System.Windows.Forms.Button();
            this.grpThongTinCa.SuspendLayout();
            this.grpChotTien.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpThongTinCa
            // 
            this.grpThongTinCa.Controls.Add(this.lblTienDuKien);
            this.grpThongTinCa.Controls.Add(this.lblDoanhThuCa);
            this.grpThongTinCa.Controls.Add(this.lblSoTienDauCa);
            this.grpThongTinCa.Controls.Add(this.lblThongTinCa);
            this.grpThongTinCa.Controls.Add(this.lblCanhBao);
            this.grpThongTinCa.Location = new System.Drawing.Point(12, 12);
            this.grpThongTinCa.Name = "grpThongTinCa";
            this.grpThongTinCa.Size = new System.Drawing.Size(456, 134);
            this.grpThongTinCa.TabIndex = 0;
            this.grpThongTinCa.TabStop = false;
            this.grpThongTinCa.Text = "Thông tin ca làm việc hiện tại";
            // 
            // lblCanhBao
            // 
            this.lblCanhBao.Location = new System.Drawing.Point(16, 22);
            this.lblCanhBao.Name = "lblCanhBao";
            this.lblCanhBao.Size = new System.Drawing.Size(424, 28);
            this.lblCanhBao.TabIndex = 0;
            this.lblCanhBao.Text = "Hệ thống phát hiện bạn đang trong ca làm việc. Vui lòng chốt tiền để đăng xuất.";
            // 
            // lblThongTinCa
            // 
            this.lblThongTinCa.Location = new System.Drawing.Point(16, 58);
            this.lblThongTinCa.Name = "lblThongTinCa";
            this.lblThongTinCa.Size = new System.Drawing.Size(424, 16);
            this.lblThongTinCa.TabIndex = 1;
            this.lblThongTinCa.Text = "Ca hiện tại:";
            // 
            // lblSoTienDauCa
            // 
            this.lblSoTienDauCa.Location = new System.Drawing.Point(16, 82);
            this.lblSoTienDauCa.Name = "lblSoTienDauCa";
            this.lblSoTienDauCa.Size = new System.Drawing.Size(204, 16);
            this.lblSoTienDauCa.TabIndex = 2;
            this.lblSoTienDauCa.Text = "Tiền đầu ca: 0 đ";
            // 
            // lblDoanhThuCa
            // 
            this.lblDoanhThuCa.Location = new System.Drawing.Point(232, 82);
            this.lblDoanhThuCa.Name = "lblDoanhThuCa";
            this.lblDoanhThuCa.Size = new System.Drawing.Size(208, 16);
            this.lblDoanhThuCa.TabIndex = 3;
            this.lblDoanhThuCa.Text = "Doanh thu ca: 0 đ";
            // 
            // lblTienDuKien
            // 
            this.lblTienDuKien.Location = new System.Drawing.Point(16, 106);
            this.lblTienDuKien.Name = "lblTienDuKien";
            this.lblTienDuKien.Size = new System.Drawing.Size(424, 16);
            this.lblTienDuKien.TabIndex = 4;
            this.lblTienDuKien.Text = "Tiền dự kiến trong két: 0 đ";
            // 
            // grpChotTien
            // 
            this.grpChotTien.Controls.Add(this.txtGhiChuCa);
            this.grpChotTien.Controls.Add(this.lblGhiChuCa);
            this.grpChotTien.Controls.Add(this.txtTienCuoiCa);
            this.grpChotTien.Controls.Add(this.lblNhapTienCuoiCa);
            this.grpChotTien.Location = new System.Drawing.Point(12, 156);
            this.grpChotTien.Name = "grpChotTien";
            this.grpChotTien.Size = new System.Drawing.Size(456, 118);
            this.grpChotTien.TabIndex = 1;
            this.grpChotTien.TabStop = false;
            this.grpChotTien.Text = "Kê khai tiền cuối ca";
            // 
            // lblNhapTienCuoiCa
            // 
            this.lblNhapTienCuoiCa.Location = new System.Drawing.Point(16, 28);
            this.lblNhapTienCuoiCa.Name = "lblNhapTienCuoiCa";
            this.lblNhapTienCuoiCa.Size = new System.Drawing.Size(168, 16);
            this.lblNhapTienCuoiCa.TabIndex = 0;
            this.lblNhapTienCuoiCa.Text = "Tiền mặt thực tế (VNĐ):";
            // 
            // txtTienCuoiCa
            // 
            this.txtTienCuoiCa.Location = new System.Drawing.Point(192, 25);
            this.txtTienCuoiCa.Name = "txtTienCuoiCa";
            this.txtTienCuoiCa.Size = new System.Drawing.Size(248, 20);
            this.txtTienCuoiCa.TabIndex = 1;
            // 
            // lblGhiChuCa
            // 
            this.lblGhiChuCa.Location = new System.Drawing.Point(16, 62);
            this.lblGhiChuCa.Name = "lblGhiChuCa";
            this.lblGhiChuCa.Size = new System.Drawing.Size(168, 16);
            this.lblGhiChuCa.TabIndex = 2;
            this.lblGhiChuCa.Text = "Ghi chú (nếu lệch tiền):";
            // 
            // txtGhiChuCa
            // 
            this.txtGhiChuCa.Location = new System.Drawing.Point(192, 58);
            this.txtGhiChuCa.Multiline = true;
            this.txtGhiChuCa.Name = "txtGhiChuCa";
            this.txtGhiChuCa.Size = new System.Drawing.Size(248, 46);
            this.txtGhiChuCa.TabIndex = 3;
            // 
            // btnChotCa
            // 
            this.btnChotCa.Location = new System.Drawing.Point(176, 286);
            this.btnChotCa.Name = "btnChotCa";
            this.btnChotCa.Size = new System.Drawing.Size(178, 36);
            this.btnChotCa.TabIndex = 2;
            this.btnChotCa.Text = "Chốt ca && Đăng xuất";
            this.btnChotCa.UseVisualStyleBackColor = true;
            this.btnChotCa.Click += new System.EventHandler(this.btnChotCa_Click);
            // 
            // btnHuy
            // 
            this.btnHuy.Location = new System.Drawing.Point(366, 286);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(102, 36);
            this.btnHuy.TabIndex = 3;
            this.btnHuy.Text = "Hủy";
            this.btnHuy.UseVisualStyleBackColor = true;
            this.btnHuy.Click += new System.EventHandler(this.btnHuy_Click);
            // 
            // frmChotCa
            // 
            this.AcceptButton = this.btnChotCa;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnHuy;
            this.ClientSize = new System.Drawing.Size(480, 334);
            this.Controls.Add(this.btnHuy);
            this.Controls.Add(this.btnChotCa);
            this.Controls.Add(this.grpChotTien);
            this.Controls.Add(this.grpThongTinCa);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmChotCa";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "KẾT THÚC CA & ĐĂNG XUẤT - NGUYỄN VĂN COFFEE";
            this.Load += new System.EventHandler(this.frmChotCa_Load);
            this.grpThongTinCa.ResumeLayout(false);
            this.grpChotTien.ResumeLayout(false);
            this.grpChotTien.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpThongTinCa;
        private System.Windows.Forms.Label lblCanhBao;
        private System.Windows.Forms.Label lblThongTinCa;
        private System.Windows.Forms.Label lblSoTienDauCa;
        private System.Windows.Forms.Label lblDoanhThuCa;
        private System.Windows.Forms.Label lblTienDuKien;
        private System.Windows.Forms.GroupBox grpChotTien;
        private System.Windows.Forms.Label lblNhapTienCuoiCa;
        private System.Windows.Forms.TextBox txtTienCuoiCa;
        private System.Windows.Forms.Label lblGhiChuCa;
        private System.Windows.Forms.TextBox txtGhiChuCa;
        private System.Windows.Forms.Button btnChotCa;
        private System.Windows.Forms.Button btnHuy;
    }
}
