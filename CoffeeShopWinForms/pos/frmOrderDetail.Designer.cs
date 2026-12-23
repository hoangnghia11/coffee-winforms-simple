namespace CoffeeShopWinForms
{
    partial class frmOrderDetail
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
            this.grpThongTinDon = new System.Windows.Forms.GroupBox();
            this.lblMaGiamGia = new System.Windows.Forms.Label();
            this.lblTrangThai = new System.Windows.Forms.Label();
            this.lblHinhThuc = new System.Windows.Forms.Label();
            this.lblThuNgan = new System.Windows.Forms.Label();
            this.lblNgayTao = new System.Windows.Forms.Label();
            this.lblMaDon = new System.Windows.Forms.Label();
            this.dgvChiTiet = new System.Windows.Forms.DataGridView();
            this.colTenMon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSoLuong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDonGia = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colThanhTien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGhiChu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblTamTinh = new System.Windows.Forms.Label();
            this.lblTongCong = new System.Windows.Forms.Label();
            this.btnDong = new System.Windows.Forms.Button();
            this.grpThongTinDon.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTiet)).BeginInit();
            this.SuspendLayout();
            // 
            // grpThongTinDon
            // 
            this.grpThongTinDon.Controls.Add(this.lblMaGiamGia);
            this.grpThongTinDon.Controls.Add(this.lblTrangThai);
            this.grpThongTinDon.Controls.Add(this.lblHinhThuc);
            this.grpThongTinDon.Controls.Add(this.lblThuNgan);
            this.grpThongTinDon.Controls.Add(this.lblNgayTao);
            this.grpThongTinDon.Controls.Add(this.lblMaDon);
            this.grpThongTinDon.Location = new System.Drawing.Point(12, 12);
            this.grpThongTinDon.Name = "grpThongTinDon";
            this.grpThongTinDon.Size = new System.Drawing.Size(616, 114);
            this.grpThongTinDon.TabIndex = 0;
            this.grpThongTinDon.TabStop = false;
            this.grpThongTinDon.Text = "Thông tin hóa đơn";
            // 
            // lblMaDon
            // 
            this.lblMaDon.Location = new System.Drawing.Point(16, 26);
            this.lblMaDon.Name = "lblMaDon";
            this.lblMaDon.Size = new System.Drawing.Size(284, 16);
            this.lblMaDon.TabIndex = 0;
            this.lblMaDon.Text = "Mã đơn: #";
            // 
            // lblNgayTao
            // 
            this.lblNgayTao.Location = new System.Drawing.Point(16, 54);
            this.lblNgayTao.Name = "lblNgayTao";
            this.lblNgayTao.Size = new System.Drawing.Size(284, 16);
            this.lblNgayTao.TabIndex = 1;
            this.lblNgayTao.Text = "Ngày tạo:";
            // 
            // lblThuNgan
            // 
            this.lblThuNgan.Location = new System.Drawing.Point(16, 82);
            this.lblThuNgan.Name = "lblThuNgan";
            this.lblThuNgan.Size = new System.Drawing.Size(284, 16);
            this.lblThuNgan.TabIndex = 2;
            this.lblThuNgan.Text = "Thu ngân:";
            // 
            // lblHinhThuc
            // 
            this.lblHinhThuc.Location = new System.Drawing.Point(316, 26);
            this.lblHinhThuc.Name = "lblHinhThuc";
            this.lblHinhThuc.Size = new System.Drawing.Size(284, 16);
            this.lblHinhThuc.TabIndex = 3;
            this.lblHinhThuc.Text = "Hình thức:";
            // 
            // lblTrangThai
            // 
            this.lblTrangThai.Location = new System.Drawing.Point(316, 54);
            this.lblTrangThai.Name = "lblTrangThai";
            this.lblTrangThai.Size = new System.Drawing.Size(284, 16);
            this.lblTrangThai.TabIndex = 4;
            this.lblTrangThai.Text = "Trạng thái:";
            // 
            // lblMaGiamGia
            // 
            this.lblMaGiamGia.Location = new System.Drawing.Point(316, 82);
            this.lblMaGiamGia.Name = "lblMaGiamGia";
            this.lblMaGiamGia.Size = new System.Drawing.Size(284, 16);
            this.lblMaGiamGia.TabIndex = 5;
            this.lblMaGiamGia.Text = "Mã giảm giá:";
            // 
            // dgvChiTiet
            // 
            this.dgvChiTiet.AllowUserToAddRows = false;
            this.dgvChiTiet.AllowUserToDeleteRows = false;
            this.dgvChiTiet.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvChiTiet.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvChiTiet.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colTenMon,
            this.colSoLuong,
            this.colDonGia,
            this.colThanhTien,
            this.colGhiChu});
            this.dgvChiTiet.Location = new System.Drawing.Point(12, 138);
            this.dgvChiTiet.MultiSelect = false;
            this.dgvChiTiet.Name = "dgvChiTiet";
            this.dgvChiTiet.ReadOnly = true;
            this.dgvChiTiet.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvChiTiet.Size = new System.Drawing.Size(616, 240);
            this.dgvChiTiet.TabIndex = 1;
            // 
            // colTenMon
            // 
            this.colTenMon.DataPropertyName = "Tên món";
            this.colTenMon.FillWeight = 160F;
            this.colTenMon.HeaderText = "Tên món";
            this.colTenMon.Name = "colTenMon";
            this.colTenMon.ReadOnly = true;
            // 
            // colSoLuong
            // 
            this.colSoLuong.DataPropertyName = "SL";
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colSoLuong.DefaultCellStyle = dataGridViewCellStyle1;
            this.colSoLuong.FillWeight = 50F;
            this.colSoLuong.HeaderText = "SL";
            this.colSoLuong.Name = "colSoLuong";
            this.colSoLuong.ReadOnly = true;
            // 
            // colDonGia
            // 
            this.colDonGia.DataPropertyName = "Đơn giá";
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle2.Format = "#,##0";
            this.colDonGia.DefaultCellStyle = dataGridViewCellStyle2;
            this.colDonGia.FillWeight = 85F;
            this.colDonGia.HeaderText = "Đơn giá";
            this.colDonGia.Name = "colDonGia";
            this.colDonGia.ReadOnly = true;
            // 
            // colThanhTien
            // 
            this.colThanhTien.DataPropertyName = "Thành tiền";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle3.Format = "#,##0";
            this.colThanhTien.DefaultCellStyle = dataGridViewCellStyle3;
            this.colThanhTien.FillWeight = 95F;
            this.colThanhTien.HeaderText = "Thành tiền";
            this.colThanhTien.Name = "colThanhTien";
            this.colThanhTien.ReadOnly = true;
            // 
            // colGhiChu
            // 
            this.colGhiChu.DataPropertyName = "Ghi chú";
            this.colGhiChu.FillWeight = 120F;
            this.colGhiChu.HeaderText = "Ghi chú";
            this.colGhiChu.Name = "colGhiChu";
            this.colGhiChu.ReadOnly = true;
            // 
            // lblTamTinh
            // 
            this.lblTamTinh.Location = new System.Drawing.Point(12, 394);
            this.lblTamTinh.Name = "lblTamTinh";
            this.lblTamTinh.Size = new System.Drawing.Size(320, 18);
            this.lblTamTinh.TabIndex = 2;
            this.lblTamTinh.Text = "Tạm tính: 0 đ";
            // 
            // lblTongCong
            // 
            this.lblTongCong.Location = new System.Drawing.Point(12, 422);
            this.lblTongCong.Name = "lblTongCong";
            this.lblTongCong.Size = new System.Drawing.Size(320, 18);
            this.lblTongCong.TabIndex = 3;
            this.lblTongCong.Text = "Tổng cộng: 0 đ";
            // 
            // btnDong
            // 
            this.btnDong.Location = new System.Drawing.Point(500, 404);
            this.btnDong.Name = "btnDong";
            this.btnDong.Size = new System.Drawing.Size(128, 36);
            this.btnDong.TabIndex = 4;
            this.btnDong.Text = "Đóng";
            this.btnDong.UseVisualStyleBackColor = true;
            this.btnDong.Click += new System.EventHandler(this.btnDong_Click);
            // 
            // frmOrderDetail
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(640, 460);
            this.Controls.Add(this.btnDong);
            this.Controls.Add(this.lblTongCong);
            this.Controls.Add(this.lblTamTinh);
            this.Controls.Add(this.dgvChiTiet);
            this.Controls.Add(this.grpThongTinDon);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frmOrderDetail";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "CHI TIẾT HÓA ĐƠN - NGUYỄN VĂN COFFEE";
            this.Load += new System.EventHandler(this.frmOrderDetail_Load);
            this.grpThongTinDon.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTiet)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox grpThongTinDon;
        private System.Windows.Forms.Label lblMaDon;
        private System.Windows.Forms.Label lblNgayTao;
        private System.Windows.Forms.Label lblThuNgan;
        private System.Windows.Forms.Label lblHinhThuc;
        private System.Windows.Forms.Label lblTrangThai;
        private System.Windows.Forms.Label lblMaGiamGia;
        private System.Windows.Forms.DataGridView dgvChiTiet;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenMon;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSoLuong;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDonGia;
        private System.Windows.Forms.DataGridViewTextBoxColumn colThanhTien;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGhiChu;
        private System.Windows.Forms.Label lblTamTinh;
        private System.Windows.Forms.Label lblTongCong;
        private System.Windows.Forms.Button btnDong;
    }
}
