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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.grpThongTinNV = new System.Windows.Forms.GroupBox();
            this.lblDoanhThuHomNay = new System.Windows.Forms.Label();
            this.lblDonHomNay = new System.Windows.Forms.Label();
            this.lblCaHienTai = new System.Windows.Forms.Label();
            this.lblVaiTro = new System.Windows.Forms.Label();
            this.lblHoTen = new System.Windows.Forms.Label();
            this.grpChucNangPos = new System.Windows.Forms.GroupBox();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.btnLichSuDon = new System.Windows.Forms.Button();
            this.btnBanHang = new System.Windows.Forms.Button();
            this.grpCanhBaoKho = new System.Windows.Forms.GroupBox();
            this.dgvSapHetHang = new System.Windows.Forms.DataGridView();
            this.colNlTen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNlTonKho = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNlMucToiThieu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNlDonVi = new System.Windows.Forms.DataGridViewTextBoxColumn();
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
            this.grpThongTinNV.Text = "Thông tin nhân viên && ca làm việc";
            // 
            // lblDoanhThuHomNay
            // 
            this.lblDoanhThuHomNay.Location = new System.Drawing.Point(16, 138);
            this.lblDoanhThuHomNay.Name = "lblDoanhThuHomNay";
            this.lblDoanhThuHomNay.Size = new System.Drawing.Size(334, 16);
            this.lblDoanhThuHomNay.TabIndex = 4;
            this.lblDoanhThuHomNay.Text = "Doanh thu hôm nay: 0 đ";
            // 
            // lblDonHomNay
            // 
            this.lblDonHomNay.Location = new System.Drawing.Point(16, 110);
            this.lblDonHomNay.Name = "lblDonHomNay";
            this.lblDonHomNay.Size = new System.Drawing.Size(334, 16);
            this.lblDonHomNay.TabIndex = 3;
            this.lblDonHomNay.Text = "Đơn hôm nay: 0 đơn";
            // 
            // lblCaHienTai
            // 
            this.lblCaHienTai.Location = new System.Drawing.Point(16, 82);
            this.lblCaHienTai.Name = "lblCaHienTai";
            this.lblCaHienTai.Size = new System.Drawing.Size(334, 16);
            this.lblCaHienTai.TabIndex = 2;
            this.lblCaHienTai.Text = "Ca hiện tại:";
            // 
            // lblVaiTro
            // 
            this.lblVaiTro.Location = new System.Drawing.Point(16, 54);
            this.lblVaiTro.Name = "lblVaiTro";
            this.lblVaiTro.Size = new System.Drawing.Size(334, 16);
            this.lblVaiTro.TabIndex = 1;
            this.lblVaiTro.Text = "Vai trò:";
            // 
            // lblHoTen
            // 
            this.lblHoTen.Location = new System.Drawing.Point(16, 26);
            this.lblHoTen.Name = "lblHoTen";
            this.lblHoTen.Size = new System.Drawing.Size(334, 16);
            this.lblHoTen.TabIndex = 0;
            this.lblHoTen.Text = "Họ tên:";
            // 
            // grpChucNangPos
            // 
            this.grpChucNangPos.Controls.Add(this.btnLamMoi);
            this.grpChucNangPos.Controls.Add(this.btnLichSuDon);
            this.grpChucNangPos.Controls.Add(this.btnBanHang);
            this.grpChucNangPos.Location = new System.Drawing.Point(390, 12);
            this.grpChucNangPos.Name = "grpChucNangPos";
            this.grpChucNangPos.Size = new System.Drawing.Size(358, 178);
            this.grpChucNangPos.TabIndex = 1;
            this.grpChucNangPos.TabStop = false;
            this.grpChucNangPos.Text = "Chức năng bán hàng (POS)";
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.Location = new System.Drawing.Point(186, 102);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(156, 58);
            this.btnLamMoi.TabIndex = 2;
            this.btnLamMoi.Text = "Làm mới dữ liệu";
            this.btnLamMoi.UseVisualStyleBackColor = true;
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            // 
            // btnLichSuDon
            // 
            this.btnLichSuDon.Location = new System.Drawing.Point(16, 102);
            this.btnLichSuDon.Name = "btnLichSuDon";
            this.btnLichSuDon.Size = new System.Drawing.Size(156, 58);
            this.btnLichSuDon.TabIndex = 1;
            this.btnLichSuDon.Text = "Lịch sử đơn hàng";
            this.btnLichSuDon.UseVisualStyleBackColor = true;
            this.btnLichSuDon.Click += new System.EventHandler(this.btnLichSuDon_Click);
            // 
            // btnBanHang
            // 
            this.btnBanHang.Location = new System.Drawing.Point(16, 30);
            this.btnBanHang.Name = "btnBanHang";
            this.btnBanHang.Size = new System.Drawing.Size(326, 58);
            this.btnBanHang.TabIndex = 0;
            this.btnBanHang.Text = "Bắt đầu bán hàng (Menu)";
            this.btnBanHang.UseVisualStyleBackColor = true;
            this.btnBanHang.Click += new System.EventHandler(this.btnBanHang_Click);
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
            this.dgvSapHetHang.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colNlTen,
            this.colNlTonKho,
            this.colNlMucToiThieu,
            this.colNlDonVi});
            this.dgvSapHetHang.Location = new System.Drawing.Point(14, 24);
            this.dgvSapHetHang.MultiSelect = false;
            this.dgvSapHetHang.Name = "dgvSapHetHang";
            this.dgvSapHetHang.ReadOnly = true;
            this.dgvSapHetHang.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSapHetHang.Size = new System.Drawing.Size(708, 166);
            this.dgvSapHetHang.TabIndex = 0;
            // 
            // colNlTen
            // 
            this.colNlTen.DataPropertyName = "Nguyên liệu";
            this.colNlTen.FillWeight = 160F;
            this.colNlTen.HeaderText = "Nguyên liệu";
            this.colNlTen.Name = "colNlTen";
            this.colNlTen.ReadOnly = true;
            // 
            // colNlTonKho
            // 
            this.colNlTonKho.DataPropertyName = "Tồn kho";
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle1.Format = "0.##";
            this.colNlTonKho.DefaultCellStyle = dataGridViewCellStyle1;
            this.colNlTonKho.FillWeight = 85F;
            this.colNlTonKho.HeaderText = "Tồn kho";
            this.colNlTonKho.Name = "colNlTonKho";
            this.colNlTonKho.ReadOnly = true;
            // 
            // colNlMucToiThieu
            // 
            this.colNlMucToiThieu.DataPropertyName = "Mức tối thiểu";
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle2.Format = "0.##";
            this.colNlMucToiThieu.DefaultCellStyle = dataGridViewCellStyle2;
            this.colNlMucToiThieu.FillWeight = 95F;
            this.colNlMucToiThieu.HeaderText = "Mức tối thiểu";
            this.colNlMucToiThieu.Name = "colNlMucToiThieu";
            this.colNlMucToiThieu.ReadOnly = true;
            // 
            // colNlDonVi
            // 
            this.colNlDonVi.DataPropertyName = "Đơn vị";
            this.colNlDonVi.FillWeight = 75F;
            this.colNlDonVi.HeaderText = "Đơn vị";
            this.colNlDonVi.Name = "colNlDonVi";
            this.colNlDonVi.ReadOnly = true;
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
            this.btnDong.Text = "Đóng";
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

        #endregion

        private System.Windows.Forms.GroupBox grpThongTinNV;
        private System.Windows.Forms.Label lblHoTen;
        private System.Windows.Forms.Label lblVaiTro;
        private System.Windows.Forms.Label lblCaHienTai;
        private System.Windows.Forms.Label lblDonHomNay;
        private System.Windows.Forms.Label lblDoanhThuHomNay;
        private System.Windows.Forms.GroupBox grpChucNangPos;
        private System.Windows.Forms.Button btnBanHang;
        private System.Windows.Forms.Button btnLichSuDon;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.GroupBox grpCanhBaoKho;
        private System.Windows.Forms.DataGridView dgvSapHetHang;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNlTen;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNlTonKho;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNlMucToiThieu;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNlDonVi;
        private System.Windows.Forms.Button btnDangXuat;
        private System.Windows.Forms.Button btnDong;
    }
}
