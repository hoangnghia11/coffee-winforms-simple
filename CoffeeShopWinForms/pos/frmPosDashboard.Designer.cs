namespace CoffeeShopWinForms
{
    partial class frmPosDashboard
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
            this.grpThongTinNV = new System.Windows.Forms.GroupBox();
            this.lblDoanhThuHomNay = new System.Windows.Forms.Label();
            this.lblDonHomNay = new System.Windows.Forms.Label();
            this.lblCaHienTai = new System.Windows.Forms.Label();
            this.lblVaiTro = new System.Windows.Forms.Label();
            this.lblHoTen = new System.Windows.Forms.Label();
            this.grpChucNangPos = new System.Windows.Forms.GroupBox();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.btnCaLamViec = new System.Windows.Forms.Button();
            this.btnLichSuDon = new System.Windows.Forms.Button();
            this.btnBanHang = new System.Windows.Forms.Button();
            this.grpCanhBaoKho = new System.Windows.Forms.GroupBox();
            this.dgvSapHetHang = new System.Windows.Forms.DataGridView();
            this.btnDangXuat = new System.Windows.Forms.Button();
            this.btnDong = new System.Windows.Forms.Button();
            this.grpThongTinNV.SuspendLayout();
            this.grpChucNangPos.SuspendLayout();
            this.grpCanhBaoKho.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSapHetHang)).BeginInit();
            this.SuspendLayout();
            // 
            // grpThongTinNV
            // 
            this.grpThongTinNV.Controls.Add(this.lblDoanhThuHomNay);
            this.grpThongTinNV.Controls.Add(this.lblDonHomNay);
            this.grpThongTinNV.Controls.Add(this.lblCaHienTai);
            this.grpThongTinNV.Controls.Add(this.lblVaiTro);
            this.grpThongTinNV.Controls.Add(this.lblHoTen);
            this.grpThongTinNV.Location = new System.Drawing.Point(12, 12);
            this.grpThongTinNV.Name = "grpThongTinNV";
            this.grpThongTinNV.Size = new System.Drawing.Size(366, 178);
            this.grpThongTinNV.TabIndex = 0;
            this.grpThongTinNV.TabStop = false;
            this.grpThongTinNV.Text = "Thông tin nhân viên & ca làm việc";
            // 
            // lblHoTen
            // 
            this.lblHoTen.Location = new System.Drawing.Point(16, 26);
            this.lblHoTen.Name = "lblHoTen";
            this.lblHoTen.Size = new System.Drawing.Size(334, 16);
            this.lblHoTen.TabIndex = 0;
            this.lblHoTen.Text = "Họ tên:";
            // 
            // lblVaiTro
            // 
            this.lblVaiTro.Location = new System.Drawing.Point(16, 54);
            this.lblVaiTro.Name = "lblVaiTro";
            this.lblVaiTro.Size = new System.Drawing.Size(334, 16);
            this.lblVaiTro.TabIndex = 1;
            this.lblVaiTro.Text = "Vai trò:";
            // 
            // lblCaHienTai
            // 
            this.lblCaHienTai.Location = new System.Drawing.Point(16, 82);
            this.lblCaHienTai.Name = "lblCaHienTai";
            this.lblCaHienTai.Size = new System.Drawing.Size(334, 16);
            this.lblCaHienTai.TabIndex = 2;
            this.lblCaHienTai.Text = "Ca hiện tại:";
            // 
            // lblDonHomNay
            // 
            this.lblDonHomNay.Location = new System.Drawing.Point(16, 110);
            this.lblDonHomNay.Name = "lblDonHomNay";
            this.lblDonHomNay.Size = new System.Drawing.Size(334, 16);
            this.lblDonHomNay.TabIndex = 3;
            this.lblDonHomNay.Text = "Đơn hôm nay: 0 đơn";
            // 
            // lblDoanhThuHomNay
            // 
            this.lblDoanhThuHomNay.Location = new System.Drawing.Point(16, 138);
            this.lblDoanhThuHomNay.Name = "lblDoanhThuHomNay";
            this.lblDoanhThuHomNay.Size = new System.Drawing.Size(334, 16);
            this.lblDoanhThuHomNay.TabIndex = 4;
            this.lblDoanhThuHomNay.Text = "Doanh thu hôm nay: 0 đ";
            // 
            // grpChucNangPos
            // 
            this.grpChucNangPos.Controls.Add(this.btnLamMoi);
            this.grpChucNangPos.Controls.Add(this.btnCaLamViec);
            this.grpChucNangPos.Controls.Add(this.btnLichSuDon);
            this.grpChucNangPos.Controls.Add(this.btnBanHang);
            this.grpChucNangPos.Location = new System.Drawing.Point(390, 12);
            this.grpChucNangPos.Name = "grpChucNangPos";
            this.grpChucNangPos.Size = new System.Drawing.Size(358, 178);
            this.grpChucNangPos.TabIndex = 1;
            this.grpChucNangPos.TabStop = false;
            this.grpChucNangPos.Text = "Chức năng bán hàng (POS)";
            // 
            // btnBanHang
            // 
            this.btnBanHang.Location = new System.Drawing.Point(16, 30);
            this.btnBanHang.Name = "btnBanHang";
            this.btnBanHang.Size = new System.Drawing.Size(156, 58);
            this.btnBanHang.TabIndex = 0;
            this.btnBanHang.Text = "Bán hàng (Menu)";
            this.btnBanHang.UseVisualStyleBackColor = true;
            this.btnBanHang.Click += new System.EventHandler(this.btnBanHang_Click);
            // 
            // btnLichSuDon
            // 
            this.btnLichSuDon.Location = new System.Drawing.Point(186, 30);
            this.btnLichSuDon.Name = "btnLichSuDon";
            this.btnLichSuDon.Size = new System.Drawing.Size(156, 58);
            this.btnLichSuDon.TabIndex = 1;
            this.btnLichSuDon.Text = "Lịch sử đơn hàng";
            this.btnLichSuDon.UseVisualStyleBackColor = true;
            this.btnLichSuDon.Click += new System.EventHandler(this.btnLichSuDon_Click);
            // 
            // btnCaLamViec
            // 
            this.btnCaLamViec.Location = new System.Drawing.Point(16, 102);
            this.btnCaLamViec.Name = "btnCaLamViec";
            this.btnCaLamViec.Size = new System.Drawing.Size(156, 58);
            this.btnCaLamViec.TabIndex = 2;
            this.btnCaLamViec.Text = "Mở / Chốt ca";
            this.btnCaLamViec.UseVisualStyleBackColor = true;
            this.btnCaLamViec.Click += new System.EventHandler(this.btnCaLamViec_Click);
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.Location = new System.Drawing.Point(186, 102);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(156, 58);
            this.btnLamMoi.TabIndex = 3;
            this.btnLamMoi.Text = "Làm mới dữ liệu";
            this.btnLamMoi.UseVisualStyleBackColor = true;
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            // 
            // grpCanhBaoKho
            // 
            this.grpCanhBaoKho.Controls.Add(this.dgvSapHetHang);
            this.grpCanhBaoKho.Location = new System.Drawing.Point(12, 202);
            this.grpCanhBaoKho.Name = "grpCanhBaoKho";
            this.grpCanhBaoKho.Size = new System.Drawing.Size(736, 204);
            this.grpCanhBaoKho.TabIndex = 2;
            this.grpCanhBaoKho.TabStop = false;
            this.grpCanhBaoKho.Text = "Cảnh báo nguyên liệu sắp hết hàng";
            // 
            // dgvSapHetHang
            // 
            this.dgvSapHetHang.AllowUserToAddRows = false;
            this.dgvSapHetHang.AllowUserToDeleteRows = false;
            this.dgvSapHetHang.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSapHetHang.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSapHetHang.Location = new System.Drawing.Point(14, 24);
            this.dgvSapHetHang.MultiSelect = false;
            this.dgvSapHetHang.Name = "dgvSapHetHang";
            this.dgvSapHetHang.ReadOnly = true;
            this.dgvSapHetHang.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSapHetHang.Size = new System.Drawing.Size(708, 166);
            this.dgvSapHetHang.TabIndex = 0;
            // 
            // btnDangXuat
            // 
            this.btnDangXuat.Location = new System.Drawing.Point(488, 420);
            this.btnDangXuat.Name = "btnDangXuat";
            this.btnDangXuat.Size = new System.Drawing.Size(124, 36);
            this.btnDangXuat.TabIndex = 3;
            this.btnDangXuat.Text = "Đăng xuất";
            this.btnDangXuat.UseVisualStyleBackColor = true;
            this.btnDangXuat.Click += new System.EventHandler(this.btnDangXuat_Click);
            // 
            // btnDong
            // 
            this.btnDong.Location = new System.Drawing.Point(624, 420);
            this.btnDong.Name = "btnDong";
            this.btnDong.Size = new System.Drawing.Size(124, 36);
            this.btnDong.TabIndex = 4;
            this.btnDong.Text = "Quay lại / Đóng";
            this.btnDong.UseVisualStyleBackColor = true;
            this.btnDong.Click += new System.EventHandler(this.btnDong_Click);
            // 
            // frmPosDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(760, 470);
            this.Controls.Add(this.btnDong);
            this.Controls.Add(this.btnDangXuat);
            this.Controls.Add(this.grpCanhBaoKho);
            this.Controls.Add(this.grpChucNangPos);
            this.Controls.Add(this.grpThongTinNV);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frmPosDashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "BẢNG ĐIỀU KHIỂN POS - NGUYỄN VĂN COFFEE";
            this.Load += new System.EventHandler(this.frmPosDashboard_Load);
            this.grpThongTinNV.ResumeLayout(false);
            this.grpChucNangPos.ResumeLayout(false);
            this.grpCanhBaoKho.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSapHetHang)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.GroupBox grpThongTinNV;
        private System.Windows.Forms.Label lblHoTen;
        private System.Windows.Forms.Label lblVaiTro;
        private System.Windows.Forms.Label lblCaHienTai;
        private System.Windows.Forms.Label lblDonHomNay;
        private System.Windows.Forms.Label lblDoanhThuHomNay;
        private System.Windows.Forms.GroupBox grpChucNangPos;
        private System.Windows.Forms.Button btnBanHang;
        private System.Windows.Forms.Button btnLichSuDon;
        private System.Windows.Forms.Button btnCaLamViec;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.GroupBox grpCanhBaoKho;
        private System.Windows.Forms.DataGridView dgvSapHetHang;
        private System.Windows.Forms.Button btnDangXuat;
        private System.Windows.Forms.Button btnDong;
    }
}
