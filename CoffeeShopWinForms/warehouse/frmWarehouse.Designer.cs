namespace CoffeeShopWinForms
{
    partial class frmWarehouse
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
            this.grpThongTinNL = new System.Windows.Forms.GroupBox();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.btnXoaNL = new System.Windows.Forms.Button();
            this.btnSuaNL = new System.Windows.Forms.Button();
            this.btnThemNL = new System.Windows.Forms.Button();
            this.txtMucToiThieu = new System.Windows.Forms.TextBox();
            this.lblMucToiThieu = new System.Windows.Forms.Label();
            this.txtTenNL = new System.Windows.Forms.TextBox();
            this.lblTenNL = new System.Windows.Forms.Label();
            this.txtTonKho = new System.Windows.Forms.TextBox();
            this.lblTonKho = new System.Windows.Forms.Label();
            this.txtDonVi = new System.Windows.Forms.TextBox();
            this.lblDonVi = new System.Windows.Forms.Label();
            this.txtMaNL = new System.Windows.Forms.TextBox();
            this.lblMaNL = new System.Windows.Forms.Label();
            this.grpNhapXuat = new System.Windows.Forms.GroupBox();
            this.btnXuatKho = new System.Windows.Forms.Button();
            this.btnNhapKho = new System.Windows.Forms.Button();
            this.txtGhiChuNX = new System.Windows.Forms.TextBox();
            this.lblGhiChuNX = new System.Windows.Forms.Label();
            this.txtChiPhiNhap = new System.Windows.Forms.TextBox();
            this.lblChiPhiNhap = new System.Windows.Forms.Label();
            this.txtSoLuongNX = new System.Windows.Forms.TextBox();
            this.lblSoLuongNX = new System.Windows.Forms.Label();
            this.grpTimKiem = new System.Windows.Forms.GroupBox();
            this.btnDong = new System.Windows.Forms.Button();
            this.btnDangXuat = new System.Windows.Forms.Button();
            this.btnLichSuKho = new System.Windows.Forms.Button();
            this.btnTimKiem = new System.Windows.Forms.Button();
            this.chkSapHet = new System.Windows.Forms.CheckBox();
            this.txtTimTenNL = new System.Windows.Forms.TextBox();
            this.lblTimTen = new System.Windows.Forms.Label();
            this.dgvNguyenLieu = new System.Windows.Forms.DataGridView();
            this.colMa = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTenNguyenLieu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDonVi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTonKho = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMucToiThieu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCapNhatCuoi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grpThongTinNL.SuspendLayout();
            this.grpNhapXuat.SuspendLayout();
            this.grpTimKiem.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNguyenLieu)).BeginInit();
            this.SuspendLayout();
            // 
            // grpThongTinNL
            // 
            this.grpThongTinNL.Controls.Add(this.btnLamMoi);
            this.grpThongTinNL.Controls.Add(this.btnXoaNL);
            this.grpThongTinNL.Controls.Add(this.btnSuaNL);
            this.grpThongTinNL.Controls.Add(this.btnThemNL);
            this.grpThongTinNL.Controls.Add(this.txtMucToiThieu);
            this.grpThongTinNL.Controls.Add(this.lblMucToiThieu);
            this.grpThongTinNL.Controls.Add(this.txtTenNL);
            this.grpThongTinNL.Controls.Add(this.lblTenNL);
            this.grpThongTinNL.Controls.Add(this.txtTonKho);
            this.grpThongTinNL.Controls.Add(this.lblTonKho);
            this.grpThongTinNL.Controls.Add(this.txtDonVi);
            this.grpThongTinNL.Controls.Add(this.lblDonVi);
            this.grpThongTinNL.Controls.Add(this.txtMaNL);
            this.grpThongTinNL.Controls.Add(this.lblMaNL);
            this.grpThongTinNL.Location = new System.Drawing.Point(12, 12);
            this.grpThongTinNL.Name = "grpThongTinNL";
            this.grpThongTinNL.Size = new System.Drawing.Size(460, 195);
            this.grpThongTinNL.TabIndex = 0;
            this.grpThongTinNL.TabStop = false;
            this.grpThongTinNL.Text = "Thông tin nguyên liệu";
            // 
            // lblMaNL
            // 
            this.lblMaNL.AutoSize = true;
            this.lblMaNL.Location = new System.Drawing.Point(14, 27);
            this.lblMaNL.Name = "lblMaNL";
            this.lblMaNL.Size = new System.Drawing.Size(42, 13);
            this.lblMaNL.TabIndex = 0;
            this.lblMaNL.Text = "Mã NL:";
            // 
            // txtMaNL
            // 
            this.txtMaNL.Location = new System.Drawing.Point(72, 24);
            this.txtMaNL.Name = "txtMaNL";
            this.txtMaNL.ReadOnly = true;
            this.txtMaNL.Size = new System.Drawing.Size(75, 20);
            this.txtMaNL.TabIndex = 1;
            // 
            // lblDonVi
            // 
            this.lblDonVi.AutoSize = true;
            this.lblDonVi.Location = new System.Drawing.Point(162, 27);
            this.lblDonVi.Name = "lblDonVi";
            this.lblDonVi.Size = new System.Drawing.Size(41, 13);
            this.lblDonVi.TabIndex = 2;
            this.lblDonVi.Text = "Đơn vị:";
            // 
            // txtDonVi
            // 
            this.txtDonVi.Location = new System.Drawing.Point(215, 24);
            this.txtDonVi.Name = "txtDonVi";
            this.txtDonVi.Size = new System.Drawing.Size(80, 20);
            this.txtDonVi.TabIndex = 3;
            // 
            // lblTonKho
            // 
            this.lblTonKho.AutoSize = true;
            this.lblTonKho.Location = new System.Drawing.Point(307, 27);
            this.lblTonKho.Name = "lblTonKho";
            this.lblTonKho.Size = new System.Drawing.Size(50, 13);
            this.lblTonKho.TabIndex = 4;
            this.lblTonKho.Text = "Tồn kho:";
            // 
            // txtTonKho
            // 
            this.txtTonKho.Location = new System.Drawing.Point(368, 24);
            this.txtTonKho.Name = "txtTonKho";
            this.txtTonKho.ReadOnly = true;
            this.txtTonKho.Size = new System.Drawing.Size(78, 20);
            this.txtTonKho.TabIndex = 5;
            // 
            // lblTenNL
            // 
            this.lblTenNL.AutoSize = true;
            this.lblTenNL.Location = new System.Drawing.Point(14, 61);
            this.lblTenNL.Name = "lblTenNL";
            this.lblTenNL.Size = new System.Drawing.Size(46, 13);
            this.lblTenNL.TabIndex = 6;
            this.lblTenNL.Text = "Tên NL:";
            // 
            // txtTenNL
            // 
            this.txtTenNL.Location = new System.Drawing.Point(72, 58);
            this.txtTenNL.Name = "txtTenNL";
            this.txtTenNL.Size = new System.Drawing.Size(374, 20);
            this.txtTenNL.TabIndex = 7;
            // 
            // lblMucToiThieu
            // 
            this.lblMucToiThieu.AutoSize = true;
            this.lblMucToiThieu.Location = new System.Drawing.Point(14, 95);
            this.lblMucToiThieu.Name = "lblMucToiThieu";
            this.lblMucToiThieu.Size = new System.Drawing.Size(73, 13);
            this.lblMucToiThieu.TabIndex = 8;
            this.lblMucToiThieu.Text = "Mức tối thiểu:";
            // 
            // txtMucToiThieu
            // 
            this.txtMucToiThieu.Location = new System.Drawing.Point(105, 92);
            this.txtMucToiThieu.Name = "txtMucToiThieu";
            this.txtMucToiThieu.Size = new System.Drawing.Size(120, 20);
            this.txtMucToiThieu.TabIndex = 9;
            // 
            // btnThemNL
            // 
            this.btnThemNL.Location = new System.Drawing.Point(14, 140);
            this.btnThemNL.Name = "btnThemNL";
            this.btnThemNL.Size = new System.Drawing.Size(100, 32);
            this.btnThemNL.TabIndex = 10;
            this.btnThemNL.Text = "Thêm mới";
            this.btnThemNL.UseVisualStyleBackColor = true;
            this.btnThemNL.Click += new System.EventHandler(this.btnThemNL_Click);
            // 
            // btnSuaNL
            // 
            this.btnSuaNL.Location = new System.Drawing.Point(124, 140);
            this.btnSuaNL.Name = "btnSuaNL";
            this.btnSuaNL.Size = new System.Drawing.Size(100, 32);
            this.btnSuaNL.TabIndex = 11;
            this.btnSuaNL.Text = "Cập nhật";
            this.btnSuaNL.UseVisualStyleBackColor = true;
            this.btnSuaNL.Click += new System.EventHandler(this.btnSuaNL_Click);
            // 
            // btnXoaNL
            // 
            this.btnXoaNL.Location = new System.Drawing.Point(234, 140);
            this.btnXoaNL.Name = "btnXoaNL";
            this.btnXoaNL.Size = new System.Drawing.Size(100, 32);
            this.btnXoaNL.TabIndex = 12;
            this.btnXoaNL.Text = "Xóa";
            this.btnXoaNL.UseVisualStyleBackColor = true;
            this.btnXoaNL.Click += new System.EventHandler(this.btnXoaNL_Click);
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.Location = new System.Drawing.Point(344, 140);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(102, 32);
            this.btnLamMoi.TabIndex = 13;
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.UseVisualStyleBackColor = true;
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            // 
            // grpNhapXuat
            // 
            this.grpNhapXuat.Controls.Add(this.btnXuatKho);
            this.grpNhapXuat.Controls.Add(this.btnNhapKho);
            this.grpNhapXuat.Controls.Add(this.txtGhiChuNX);
            this.grpNhapXuat.Controls.Add(this.lblGhiChuNX);
            this.grpNhapXuat.Controls.Add(this.txtChiPhiNhap);
            this.grpNhapXuat.Controls.Add(this.lblChiPhiNhap);
            this.grpNhapXuat.Controls.Add(this.txtSoLuongNX);
            this.grpNhapXuat.Controls.Add(this.lblSoLuongNX);
            this.grpNhapXuat.Location = new System.Drawing.Point(483, 12);
            this.grpNhapXuat.Name = "grpNhapXuat";
            this.grpNhapXuat.Size = new System.Drawing.Size(445, 195);
            this.grpNhapXuat.TabIndex = 1;
            this.grpNhapXuat.TabStop = false;
            this.grpNhapXuat.Text = "Nhập / Xuất kho";
            // 
            // lblSoLuongNX
            // 
            this.lblSoLuongNX.AutoSize = true;
            this.lblSoLuongNX.Location = new System.Drawing.Point(14, 27);
            this.lblSoLuongNX.Name = "lblSoLuongNX";
            this.lblSoLuongNX.Size = new System.Drawing.Size(52, 13);
            this.lblSoLuongNX.TabIndex = 0;
            this.lblSoLuongNX.Text = "Số lượng:";
            // 
            // txtSoLuongNX
            // 
            this.txtSoLuongNX.Location = new System.Drawing.Point(105, 24);
            this.txtSoLuongNX.Name = "txtSoLuongNX";
            this.txtSoLuongNX.Size = new System.Drawing.Size(140, 20);
            this.txtSoLuongNX.TabIndex = 1;
            // 
            // lblChiPhiNhap
            // 
            this.lblChiPhiNhap.AutoSize = true;
            this.lblChiPhiNhap.Location = new System.Drawing.Point(14, 61);
            this.lblChiPhiNhap.Name = "lblChiPhiNhap";
            this.lblChiPhiNhap.Size = new System.Drawing.Size(70, 13);
            this.lblChiPhiNhap.TabIndex = 2;
            this.lblChiPhiNhap.Text = "Chi phí nhập:";
            // 
            // txtChiPhiNhap
            // 
            this.txtChiPhiNhap.Location = new System.Drawing.Point(105, 58);
            this.txtChiPhiNhap.Name = "txtChiPhiNhap";
            this.txtChiPhiNhap.Size = new System.Drawing.Size(140, 20);
            this.txtChiPhiNhap.TabIndex = 3;
            this.txtChiPhiNhap.Text = "0";
            // 
            // lblGhiChuNX
            // 
            this.lblGhiChuNX.AutoSize = true;
            this.lblGhiChuNX.Location = new System.Drawing.Point(14, 95);
            this.lblGhiChuNX.Name = "lblGhiChuNX";
            this.lblGhiChuNX.Size = new System.Drawing.Size(47, 13);
            this.lblGhiChuNX.TabIndex = 4;
            this.lblGhiChuNX.Text = "Ghi chú:";
            // 
            // txtGhiChuNX
            // 
            this.txtGhiChuNX.Location = new System.Drawing.Point(105, 92);
            this.txtGhiChuNX.Name = "txtGhiChuNX";
            this.txtGhiChuNX.Size = new System.Drawing.Size(326, 20);
            this.txtGhiChuNX.TabIndex = 5;
            // 
            // btnNhapKho
            // 
            this.btnNhapKho.Location = new System.Drawing.Point(14, 140);
            this.btnNhapKho.Name = "btnNhapKho";
            this.btnNhapKho.Size = new System.Drawing.Size(202, 32);
            this.btnNhapKho.TabIndex = 6;
            this.btnNhapKho.Text = "Nhập kho";
            this.btnNhapKho.UseVisualStyleBackColor = true;
            this.btnNhapKho.Click += new System.EventHandler(this.btnNhapKho_Click);
            // 
            // btnXuatKho
            // 
            this.btnXuatKho.Location = new System.Drawing.Point(229, 140);
            this.btnXuatKho.Name = "btnXuatKho";
            this.btnXuatKho.Size = new System.Drawing.Size(202, 32);
            this.btnXuatKho.TabIndex = 7;
            this.btnXuatKho.Text = "Xuất kho";
            this.btnXuatKho.UseVisualStyleBackColor = true;
            this.btnXuatKho.Click += new System.EventHandler(this.btnXuatKho_Click);
            // 
            // grpTimKiem
            // 
            this.grpTimKiem.Controls.Add(this.btnDong);
            this.grpTimKiem.Controls.Add(this.btnDangXuat);
            this.grpTimKiem.Controls.Add(this.btnLichSuKho);
            this.grpTimKiem.Controls.Add(this.btnTimKiem);
            this.grpTimKiem.Controls.Add(this.chkSapHet);
            this.grpTimKiem.Controls.Add(this.txtTimTenNL);
            this.grpTimKiem.Controls.Add(this.lblTimTen);
            this.grpTimKiem.Location = new System.Drawing.Point(12, 217);
            this.grpTimKiem.Name = "grpTimKiem";
            this.grpTimKiem.Size = new System.Drawing.Size(916, 58);
            this.grpTimKiem.TabIndex = 2;
            this.grpTimKiem.TabStop = false;
            this.grpTimKiem.Text = "Tìm kiếm và thao tác";
            // 
            // lblTimTen
            // 
            this.lblTimTen.AutoSize = true;
            this.lblTimTen.Location = new System.Drawing.Point(14, 25);
            this.lblTimTen.Name = "lblTimTen";
            this.lblTimTen.Size = new System.Drawing.Size(48, 13);
            this.lblTimTen.TabIndex = 0;
            this.lblTimTen.Text = "Tìm tên:";
            // 
            // txtTimTenNL
            // 
            this.txtTimTenNL.Location = new System.Drawing.Point(78, 22);
            this.txtTimTenNL.Name = "txtTimTenNL";
            this.txtTimTenNL.Size = new System.Drawing.Size(185, 20);
            this.txtTimTenNL.TabIndex = 1;
            // 
            // chkSapHet
            // 
            this.chkSapHet.AutoSize = true;
            this.chkSapHet.Location = new System.Drawing.Point(277, 24);
            this.chkSapHet.Name = "chkSapHet";
            this.chkSapHet.Size = new System.Drawing.Size(172, 17);
            this.chkSapHet.TabIndex = 2;
            this.chkSapHet.Text = "Chỉ hiện nguyên liệu sắp hết";
            this.chkSapHet.UseVisualStyleBackColor = true;
            this.chkSapHet.CheckedChanged += new System.EventHandler(this.chkSapHet_CheckedChanged);
            // 
            // btnTimKiem
            // 
            this.btnTimKiem.Location = new System.Drawing.Point(483, 19);
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Size = new System.Drawing.Size(92, 27);
            this.btnTimKiem.TabIndex = 3;
            this.btnTimKiem.Text = "Tìm kiếm";
            this.btnTimKiem.UseVisualStyleBackColor = true;
            this.btnTimKiem.Click += new System.EventHandler(this.btnTimKiem_Click);
            // 
            // btnLichSuKho
            // 
            this.btnLichSuKho.Location = new System.Drawing.Point(585, 19);
            this.btnLichSuKho.Name = "btnLichSuKho";
            this.btnLichSuKho.Size = new System.Drawing.Size(110, 27);
            this.btnLichSuKho.TabIndex = 4;
            this.btnLichSuKho.Text = "Lịch sử kho";
            this.btnLichSuKho.UseVisualStyleBackColor = true;
            this.btnLichSuKho.Click += new System.EventHandler(this.btnLichSuKho_Click);
            // 
            // btnDangXuat
            // 
            this.btnDangXuat.Location = new System.Drawing.Point(705, 19);
            this.btnDangXuat.Name = "btnDangXuat";
            this.btnDangXuat.Size = new System.Drawing.Size(100, 27);
            this.btnDangXuat.TabIndex = 5;
            this.btnDangXuat.Text = "Đăng xuất";
            this.btnDangXuat.UseVisualStyleBackColor = true;
            this.btnDangXuat.Click += new System.EventHandler(this.btnDangXuat_Click);
            // 
            // btnDong
            // 
            this.btnDong.Location = new System.Drawing.Point(815, 19);
            this.btnDong.Name = "btnDong";
            this.btnDong.Size = new System.Drawing.Size(87, 27);
            this.btnDong.TabIndex = 6;
            this.btnDong.Text = "Đóng";
            this.btnDong.UseVisualStyleBackColor = true;
            this.btnDong.Click += new System.EventHandler(this.btnDong_Click);
            // 
            // dgvNguyenLieu
            // 
            this.dgvNguyenLieu.AllowUserToAddRows = false;
            this.dgvNguyenLieu.AllowUserToDeleteRows = false;
            this.dgvNguyenLieu.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvNguyenLieu.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvNguyenLieu.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMa,
            this.colTenNguyenLieu,
            this.colDonVi,
            this.colTonKho,
            this.colMucToiThieu,
            this.colCapNhatCuoi});
            this.dgvNguyenLieu.Location = new System.Drawing.Point(12, 285);
            this.dgvNguyenLieu.MultiSelect = false;
            this.dgvNguyenLieu.Name = "dgvNguyenLieu";
            this.dgvNguyenLieu.ReadOnly = true;
            this.dgvNguyenLieu.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvNguyenLieu.Size = new System.Drawing.Size(916, 293);
            this.dgvNguyenLieu.TabIndex = 3;
            this.dgvNguyenLieu.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvNguyenLieu_CellClick);
            // 
            // colMa
            // 
            this.colMa.DataPropertyName = "Mã";
            this.colMa.FillWeight = 50F;
            this.colMa.HeaderText = "Mã";
            this.colMa.Name = "colMa";
            this.colMa.ReadOnly = true;
            // 
            // colTenNguyenLieu
            // 
            this.colTenNguyenLieu.DataPropertyName = "Tên nguyên liệu";
            this.colTenNguyenLieu.FillWeight = 180F;
            this.colTenNguyenLieu.HeaderText = "Tên nguyên liệu";
            this.colTenNguyenLieu.Name = "colTenNguyenLieu";
            this.colTenNguyenLieu.ReadOnly = true;
            // 
            // colDonVi
            // 
            this.colDonVi.DataPropertyName = "Đơn vị";
            this.colDonVi.FillWeight = 75F;
            this.colDonVi.HeaderText = "Đơn vị";
            this.colDonVi.Name = "colDonVi";
            this.colDonVi.ReadOnly = true;
            // 
            // colTonKho
            // 
            this.colTonKho.DataPropertyName = "Tồn kho";
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle1.Format = "0.##";
            this.colTonKho.DefaultCellStyle = dataGridViewCellStyle1;
            this.colTonKho.FillWeight = 90F;
            this.colTonKho.HeaderText = "Tồn kho";
            this.colTonKho.Name = "colTonKho";
            this.colTonKho.ReadOnly = true;
            // 
            // colMucToiThieu
            // 
            this.colMucToiThieu.DataPropertyName = "Mức tối thiểu";
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle2.Format = "0.##";
            this.colMucToiThieu.DefaultCellStyle = dataGridViewCellStyle2;
            this.colMucToiThieu.FillWeight = 95F;
            this.colMucToiThieu.HeaderText = "Mức tối thiểu";
            this.colMucToiThieu.Name = "colMucToiThieu";
            this.colMucToiThieu.ReadOnly = true;
            // 
            // colCapNhatCuoi
            // 
            this.colCapNhatCuoi.DataPropertyName = "Cập nhật cuối";
            dataGridViewCellStyle3.Format = "dd/MM/yyyy HH:mm";
            this.colCapNhatCuoi.DefaultCellStyle = dataGridViewCellStyle3;
            this.colCapNhatCuoi.FillWeight = 125F;
            this.colCapNhatCuoi.HeaderText = "Cập nhật cuối";
            this.colCapNhatCuoi.Name = "colCapNhatCuoi";
            this.colCapNhatCuoi.ReadOnly = true;
            // 
            // frmWarehouse
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(940, 590);
            this.Controls.Add(this.dgvNguyenLieu);
            this.Controls.Add(this.grpTimKiem);
            this.Controls.Add(this.grpNhapXuat);
            this.Controls.Add(this.grpThongTinNL);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frmWarehouse";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "QUẢN LÝ KHO NGUYÊN LIỆU - NGUYỄN VĂN COFFEE";
            this.Load += new System.EventHandler(this.frmWarehouse_Load);
            this.grpThongTinNL.ResumeLayout(false);
            this.grpThongTinNL.PerformLayout();
            this.grpNhapXuat.ResumeLayout(false);
            this.grpNhapXuat.PerformLayout();
            this.grpTimKiem.ResumeLayout(false);
            this.grpTimKiem.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNguyenLieu)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpThongTinNL;
        private System.Windows.Forms.Label lblMaNL;
        private System.Windows.Forms.TextBox txtMaNL;
        private System.Windows.Forms.Label lblDonVi;
        private System.Windows.Forms.TextBox txtDonVi;
        private System.Windows.Forms.Label lblTonKho;
        private System.Windows.Forms.TextBox txtTonKho;
        private System.Windows.Forms.Label lblTenNL;
        private System.Windows.Forms.TextBox txtTenNL;
        private System.Windows.Forms.Label lblMucToiThieu;
        private System.Windows.Forms.TextBox txtMucToiThieu;
        private System.Windows.Forms.Button btnThemNL;
        private System.Windows.Forms.Button btnSuaNL;
        private System.Windows.Forms.Button btnXoaNL;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.GroupBox grpNhapXuat;
        private System.Windows.Forms.Label lblSoLuongNX;
        private System.Windows.Forms.TextBox txtSoLuongNX;
        private System.Windows.Forms.Label lblChiPhiNhap;
        private System.Windows.Forms.TextBox txtChiPhiNhap;
        private System.Windows.Forms.Label lblGhiChuNX;
        private System.Windows.Forms.TextBox txtGhiChuNX;
        private System.Windows.Forms.Button btnNhapKho;
        private System.Windows.Forms.Button btnXuatKho;
        private System.Windows.Forms.GroupBox grpTimKiem;
        private System.Windows.Forms.Label lblTimTen;
        private System.Windows.Forms.TextBox txtTimTenNL;
        private System.Windows.Forms.CheckBox chkSapHet;
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.Button btnLichSuKho;
        private System.Windows.Forms.Button btnDangXuat;
        private System.Windows.Forms.Button btnDong;
        private System.Windows.Forms.DataGridView dgvNguyenLieu;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMa;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenNguyenLieu;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDonVi;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTonKho;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMucToiThieu;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCapNhatCuoi;
    }
}
