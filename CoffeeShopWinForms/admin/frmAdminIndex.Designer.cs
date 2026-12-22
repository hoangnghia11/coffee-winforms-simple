namespace CoffeeShopWinForms
{
    partial class frmAdminIndex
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
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.grpChucNang = new System.Windows.Forms.GroupBox();
            this.btnBaoCaoDoanhThu = new System.Windows.Forms.Button();
            this.btnQuanLyNhanVien = new System.Windows.Forms.Button();
            this.btnQuanLyPhanCa = new System.Windows.Forms.Button();
            this.btnKiemSoatTienCa = new System.Windows.Forms.Button();
            this.btnQuanLyVoucher = new System.Windows.Forms.Button();
            this.btnQuanLyDonHang = new System.Windows.Forms.Button();
            this.btnQuanLyMon = new System.Windows.Forms.Button();
            this.btnDong = new System.Windows.Forms.Button();
            this.grpChucNang.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.Location = new System.Drawing.Point(12, 16);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(516, 24);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "QUẢN TRỊ HỆ THỐNG - NGUYỄN VĂN COFFEE";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grpChucNang
            // 
            this.grpChucNang.Controls.Add(this.btnBaoCaoDoanhThu);
            this.grpChucNang.Controls.Add(this.btnQuanLyNhanVien);
            this.grpChucNang.Controls.Add(this.btnQuanLyPhanCa);
            this.grpChucNang.Controls.Add(this.btnKiemSoatTienCa);
            this.grpChucNang.Controls.Add(this.btnQuanLyVoucher);
            this.grpChucNang.Controls.Add(this.btnQuanLyDonHang);
            this.grpChucNang.Controls.Add(this.btnQuanLyMon);
            this.grpChucNang.Location = new System.Drawing.Point(12, 52);
            this.grpChucNang.Name = "grpChucNang";
            this.grpChucNang.Size = new System.Drawing.Size(516, 316);
            this.grpChucNang.TabIndex = 1;
            this.grpChucNang.TabStop = false;
            this.grpChucNang.Text = "Danh mục chức năng quản trị";
            // 
            // btnBaoCaoDoanhThu
            // 
            this.btnBaoCaoDoanhThu.Location = new System.Drawing.Point(20, 234);
            this.btnBaoCaoDoanhThu.Name = "btnBaoCaoDoanhThu";
            this.btnBaoCaoDoanhThu.Size = new System.Drawing.Size(476, 54);
            this.btnBaoCaoDoanhThu.TabIndex = 6;
            this.btnBaoCaoDoanhThu.Text = "7. Báo cáo Doanh thu";
            this.btnBaoCaoDoanhThu.UseVisualStyleBackColor = true;
            this.btnBaoCaoDoanhThu.Click += new System.EventHandler(this.btnBaoCaoDoanhThu_Click);
            // 
            // btnQuanLyNhanVien
            // 
            this.btnQuanLyNhanVien.Location = new System.Drawing.Point(266, 166);
            this.btnQuanLyNhanVien.Name = "btnQuanLyNhanVien";
            this.btnQuanLyNhanVien.Size = new System.Drawing.Size(230, 54);
            this.btnQuanLyNhanVien.TabIndex = 5;
            this.btnQuanLyNhanVien.Text = "6. Quản lý Nhân viên";
            this.btnQuanLyNhanVien.UseVisualStyleBackColor = true;
            this.btnQuanLyNhanVien.Click += new System.EventHandler(this.btnQuanLyNhanVien_Click);
            // 
            // btnQuanLyPhanCa
            // 
            this.btnQuanLyPhanCa.Location = new System.Drawing.Point(20, 166);
            this.btnQuanLyPhanCa.Name = "btnQuanLyPhanCa";
            this.btnQuanLyPhanCa.Size = new System.Drawing.Size(230, 54);
            this.btnQuanLyPhanCa.TabIndex = 4;
            this.btnQuanLyPhanCa.Text = "5. Quản lý Phân ca";
            this.btnQuanLyPhanCa.UseVisualStyleBackColor = true;
            this.btnQuanLyPhanCa.Click += new System.EventHandler(this.btnQuanLyPhanCa_Click);
            // 
            // btnKiemSoatTienCa
            // 
            this.btnKiemSoatTienCa.Location = new System.Drawing.Point(266, 98);
            this.btnKiemSoatTienCa.Name = "btnKiemSoatTienCa";
            this.btnKiemSoatTienCa.Size = new System.Drawing.Size(230, 54);
            this.btnKiemSoatTienCa.TabIndex = 3;
            this.btnKiemSoatTienCa.Text = "4. Kiểm soát Tiền ca";
            this.btnKiemSoatTienCa.UseVisualStyleBackColor = true;
            this.btnKiemSoatTienCa.Click += new System.EventHandler(this.btnKiemSoatTienCa_Click);
            // 
            // btnQuanLyVoucher
            // 
            this.btnQuanLyVoucher.Location = new System.Drawing.Point(20, 98);
            this.btnQuanLyVoucher.Name = "btnQuanLyVoucher";
            this.btnQuanLyVoucher.Size = new System.Drawing.Size(230, 54);
            this.btnQuanLyVoucher.TabIndex = 2;
            this.btnQuanLyVoucher.Text = "3. Quản lý Mã giảm giá";
            this.btnQuanLyVoucher.UseVisualStyleBackColor = true;
            this.btnQuanLyVoucher.Click += new System.EventHandler(this.btnQuanLyVoucher_Click);
            // 
            // btnQuanLyDonHang
            // 
            this.btnQuanLyDonHang.Location = new System.Drawing.Point(266, 30);
            this.btnQuanLyDonHang.Name = "btnQuanLyDonHang";
            this.btnQuanLyDonHang.Size = new System.Drawing.Size(230, 54);
            this.btnQuanLyDonHang.TabIndex = 1;
            this.btnQuanLyDonHang.Text = "2. Quản lý Đơn hàng";
            this.btnQuanLyDonHang.UseVisualStyleBackColor = true;
            this.btnQuanLyDonHang.Click += new System.EventHandler(this.btnQuanLyDonHang_Click);
            // 
            // btnQuanLyMon
            // 
            this.btnQuanLyMon.Location = new System.Drawing.Point(20, 30);
            this.btnQuanLyMon.Name = "btnQuanLyMon";
            this.btnQuanLyMon.Size = new System.Drawing.Size(230, 54);
            this.btnQuanLyMon.TabIndex = 0;
            this.btnQuanLyMon.Text = "1. Quản lý Thực đơn && Công thức";
            this.btnQuanLyMon.UseVisualStyleBackColor = true;
            this.btnQuanLyMon.Click += new System.EventHandler(this.btnQuanLyMon_Click);
            // 
            // btnDong
            // 
            this.btnDong.Location = new System.Drawing.Point(200, 380);
            this.btnDong.Name = "btnDong";
            this.btnDong.Size = new System.Drawing.Size(140, 36);
            this.btnDong.TabIndex = 2;
            this.btnDong.Text = "Quay lại";
            this.btnDong.UseVisualStyleBackColor = true;
            this.btnDong.Click += new System.EventHandler(this.btnDong_Click);
            // 
            // frmAdminIndex
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(540, 430);
            this.Controls.Add(this.btnDong);
            this.Controls.Add(this.grpChucNang);
            this.Controls.Add(this.lblTieuDe);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frmAdminIndex";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "QUẢN TRỊ HỆ THỐNG - NGUYỄN VĂN COFFEE";
            this.Load += new System.EventHandler(this.frmAdminIndex_Load);
            this.grpChucNang.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.GroupBox grpChucNang;
        private System.Windows.Forms.Button btnQuanLyMon;
        private System.Windows.Forms.Button btnQuanLyDonHang;
        private System.Windows.Forms.Button btnQuanLyVoucher;
        private System.Windows.Forms.Button btnKiemSoatTienCa;
        private System.Windows.Forms.Button btnQuanLyPhanCa;
        private System.Windows.Forms.Button btnQuanLyNhanVien;
        private System.Windows.Forms.Button btnBaoCaoDoanhThu;
        private System.Windows.Forms.Button btnDong;
    }
}
