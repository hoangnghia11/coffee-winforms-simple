namespace CoffeeShopWinForms
{
    partial class frmPosMenu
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            this.grpThucDon = new System.Windows.Forms.GroupBox();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.btnThemVaoGio = new System.Windows.Forms.Button();
            this.txtGhiChu = new System.Windows.Forms.TextBox();
            this.lblGhiChu = new System.Windows.Forms.Label();
            this.numSoLuong = new System.Windows.Forms.NumericUpDown();
            this.lblSoLuong = new System.Windows.Forms.Label();
            this.dgvThucDon = new System.Windows.Forms.DataGridView();
            this.btnTimMon = new System.Windows.Forms.Button();
            this.txtTimMon = new System.Windows.Forms.TextBox();
            this.lblTimMon = new System.Windows.Forms.Label();
            this.cboDanhMuc = new System.Windows.Forms.ComboBox();
            this.lblDanhMuc = new System.Windows.Forms.Label();
            this.grpGioHang = new System.Windows.Forms.GroupBox();
            this.btnXoaGio = new System.Windows.Forms.Button();
            this.btnXoaMon = new System.Windows.Forms.Button();
            this.dgvGioHang = new System.Windows.Forms.DataGridView();
            this.colGhMaMon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGhTenMon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGhDonGia = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGhSoLuong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGhThanhTien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGhGhiChu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grpThanhToan = new System.Windows.Forms.GroupBox();
            this.btnDong = new System.Windows.Forms.Button();
            this.btnThoatCa = new System.Windows.Forms.Button();
            this.btnThanhToan = new System.Windows.Forms.Button();
            this.lblThuNgan = new System.Windows.Forms.Label();
            this.lblTienThua = new System.Windows.Forms.Label();
            this.lblTitleTienThua = new System.Windows.Forms.Label();
            this.lblTongTien = new System.Windows.Forms.Label();
            this.lblTitleTongTien = new System.Windows.Forms.Label();
            this.lblGiamGia = new System.Windows.Forms.Label();
            this.lblTitleGiamGia = new System.Windows.Forms.Label();
            this.lblTamTinh = new System.Windows.Forms.Label();
            this.lblTitleTamTinh = new System.Windows.Forms.Label();
            this.txtKhachDua = new System.Windows.Forms.TextBox();
            this.lblKhachDua = new System.Windows.Forms.Label();
            this.cboThanhToan = new System.Windows.Forms.ComboBox();
            this.lblHinhThuc = new System.Windows.Forms.Label();
            this.btnBoMa = new System.Windows.Forms.Button();
            this.btnApDungMa = new System.Windows.Forms.Button();
            this.txtMaGiamGia = new System.Windows.Forms.TextBox();
            this.lblMaGiamGia = new System.Windows.Forms.Label();
            this.colTdMa = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTdSLKhaDung = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTdTenMon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTdDanhMuc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTdGiaBan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grpThucDon.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSoLuong)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvThucDon)).BeginInit();
            this.grpGioHang.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGioHang)).BeginInit();
            this.grpThanhToan.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpThucDon
            // 
            this.grpThucDon.Controls.Add(this.btnLamMoi);
            this.grpThucDon.Controls.Add(this.btnThemVaoGio);
            this.grpThucDon.Controls.Add(this.txtGhiChu);
            this.grpThucDon.Controls.Add(this.lblGhiChu);
            this.grpThucDon.Controls.Add(this.numSoLuong);
            this.grpThucDon.Controls.Add(this.lblSoLuong);
            this.grpThucDon.Controls.Add(this.dgvThucDon);
            this.grpThucDon.Controls.Add(this.btnTimMon);
            this.grpThucDon.Controls.Add(this.txtTimMon);
            this.grpThucDon.Controls.Add(this.lblTimMon);
            this.grpThucDon.Controls.Add(this.cboDanhMuc);
            this.grpThucDon.Controls.Add(this.lblDanhMuc);
            this.grpThucDon.Location = new System.Drawing.Point(12, 12);
            this.grpThucDon.Name = "grpThucDon";
            this.grpThucDon.Size = new System.Drawing.Size(480, 586);
            this.grpThucDon.TabIndex = 0;
            this.grpThucDon.TabStop = false;
            this.grpThucDon.Text = "Danh sách thực đơn";
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.Location = new System.Drawing.Point(248, 538);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(218, 34);
            this.btnLamMoi.TabIndex = 11;
            this.btnLamMoi.Text = "Làm mới thực đơn";
            this.btnLamMoi.UseVisualStyleBackColor = true;
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            // 
            // btnThemVaoGio
            // 
            this.btnThemVaoGio.Location = new System.Drawing.Point(15, 538);
            this.btnThemVaoGio.Name = "btnThemVaoGio";
            this.btnThemVaoGio.Size = new System.Drawing.Size(218, 34);
            this.btnThemVaoGio.TabIndex = 10;
            this.btnThemVaoGio.Text = "Thêm vào giỏ";
            this.btnThemVaoGio.UseVisualStyleBackColor = true;
            this.btnThemVaoGio.Click += new System.EventHandler(this.btnThemVaoGio_Click);
            // 
            // txtGhiChu
            // 
            this.txtGhiChu.Location = new System.Drawing.Point(212, 502);
            this.txtGhiChu.Name = "txtGhiChu";
            this.txtGhiChu.Size = new System.Drawing.Size(254, 20);
            this.txtGhiChu.TabIndex = 9;
            // 
            // lblGhiChu
            // 
            this.lblGhiChu.AutoSize = true;
            this.lblGhiChu.Location = new System.Drawing.Point(156, 505);
            this.lblGhiChu.Name = "lblGhiChu";
            this.lblGhiChu.Size = new System.Drawing.Size(47, 13);
            this.lblGhiChu.TabIndex = 8;
            this.lblGhiChu.Text = "Ghi chú:";
            // 
            // numSoLuong
            // 
            this.numSoLuong.Location = new System.Drawing.Point(82, 502);
            this.numSoLuong.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numSoLuong.Name = "numSoLuong";
            this.numSoLuong.Size = new System.Drawing.Size(62, 20);
            this.numSoLuong.TabIndex = 7;
            this.numSoLuong.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // lblSoLuong
            // 
            this.lblSoLuong.AutoSize = true;
            this.lblSoLuong.Location = new System.Drawing.Point(15, 505);
            this.lblSoLuong.Name = "lblSoLuong";
            this.lblSoLuong.Size = new System.Drawing.Size(52, 13);
            this.lblSoLuong.TabIndex = 6;
            this.lblSoLuong.Text = "Số lượng:";
            // 
            // dgvThucDon
            // 
            this.dgvThucDon.AllowUserToAddRows = false;
            this.dgvThucDon.AllowUserToDeleteRows = false;
            this.dgvThucDon.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvThucDon.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvThucDon.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colTdMa,
            this.colTdSLKhaDung,
            this.colTdTenMon,
            this.colTdDanhMuc,
            this.colTdGiaBan});
            this.dgvThucDon.Location = new System.Drawing.Point(15, 58);
            this.dgvThucDon.MultiSelect = false;
            this.dgvThucDon.Name = "dgvThucDon";
            this.dgvThucDon.ReadOnly = true;
            this.dgvThucDon.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvThucDon.Size = new System.Drawing.Size(451, 430);
            this.dgvThucDon.TabIndex = 5;
            this.dgvThucDon.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvThucDon_CellContentClick);
            // 
            // btnTimMon
            // 
            this.btnTimMon.Location = new System.Drawing.Point(404, 23);
            this.btnTimMon.Name = "btnTimMon";
            this.btnTimMon.Size = new System.Drawing.Size(62, 24);
            this.btnTimMon.TabIndex = 4;
            this.btnTimMon.Text = "Tìm";
            this.btnTimMon.UseVisualStyleBackColor = true;
            this.btnTimMon.Click += new System.EventHandler(this.btnTimMon_Click);
            // 
            // txtTimMon
            // 
            this.txtTimMon.Location = new System.Drawing.Point(296, 25);
            this.txtTimMon.Name = "txtTimMon";
            this.txtTimMon.Size = new System.Drawing.Size(102, 20);
            this.txtTimMon.TabIndex = 3;
            // 
            // lblTimMon
            // 
            this.lblTimMon.AutoSize = true;
            this.lblTimMon.Location = new System.Drawing.Point(238, 28);
            this.lblTimMon.Name = "lblTimMon";
            this.lblTimMon.Size = new System.Drawing.Size(50, 13);
            this.lblTimMon.TabIndex = 2;
            this.lblTimMon.Text = "Tìm món:";
            // 
            // cboDanhMuc
            // 
            this.cboDanhMuc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDanhMuc.FormattingEnabled = true;
            this.cboDanhMuc.Location = new System.Drawing.Point(82, 25);
            this.cboDanhMuc.Name = "cboDanhMuc";
            this.cboDanhMuc.Size = new System.Drawing.Size(145, 21);
            this.cboDanhMuc.TabIndex = 1;
            this.cboDanhMuc.SelectedIndexChanged += new System.EventHandler(this.cboDanhMuc_SelectedIndexChanged);
            // 
            // lblDanhMuc
            // 
            this.lblDanhMuc.AutoSize = true;
            this.lblDanhMuc.Location = new System.Drawing.Point(15, 28);
            this.lblDanhMuc.Name = "lblDanhMuc";
            this.lblDanhMuc.Size = new System.Drawing.Size(59, 13);
            this.lblDanhMuc.TabIndex = 0;
            this.lblDanhMuc.Text = "Danh mục:";
            // 
            // grpGioHang
            // 
            this.grpGioHang.Controls.Add(this.btnXoaGio);
            this.grpGioHang.Controls.Add(this.btnXoaMon);
            this.grpGioHang.Controls.Add(this.dgvGioHang);
            this.grpGioHang.Location = new System.Drawing.Point(504, 12);
            this.grpGioHang.Name = "grpGioHang";
            this.grpGioHang.Size = new System.Drawing.Size(504, 320);
            this.grpGioHang.TabIndex = 1;
            this.grpGioHang.TabStop = false;
            this.grpGioHang.Text = "Giỏ hàng hiện tại";
            // 
            // btnXoaGio
            // 
            this.btnXoaGio.Location = new System.Drawing.Point(184, 276);
            this.btnXoaGio.Name = "btnXoaGio";
            this.btnXoaGio.Size = new System.Drawing.Size(145, 30);
            this.btnXoaGio.TabIndex = 2;
            this.btnXoaGio.Text = "Xóa toàn bộ giỏ";
            this.btnXoaGio.UseVisualStyleBackColor = true;
            this.btnXoaGio.Click += new System.EventHandler(this.btnXoaGio_Click);
            // 
            // btnXoaMon
            // 
            this.btnXoaMon.Location = new System.Drawing.Point(15, 276);
            this.btnXoaMon.Name = "btnXoaMon";
            this.btnXoaMon.Size = new System.Drawing.Size(155, 30);
            this.btnXoaMon.TabIndex = 1;
            this.btnXoaMon.Text = "Xóa món đang chọn";
            this.btnXoaMon.UseVisualStyleBackColor = true;
            this.btnXoaMon.Click += new System.EventHandler(this.btnXoaMon_Click);
            // 
            // dgvGioHang
            // 
            this.dgvGioHang.AllowUserToAddRows = false;
            this.dgvGioHang.AllowUserToDeleteRows = false;
            this.dgvGioHang.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvGioHang.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvGioHang.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colGhMaMon,
            this.colGhTenMon,
            this.colGhDonGia,
            this.colGhSoLuong,
            this.colGhThanhTien,
            this.colGhGhiChu});
            this.dgvGioHang.Location = new System.Drawing.Point(15, 24);
            this.dgvGioHang.MultiSelect = false;
            this.dgvGioHang.Name = "dgvGioHang";
            this.dgvGioHang.ReadOnly = true;
            this.dgvGioHang.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvGioHang.Size = new System.Drawing.Size(474, 242);
            this.dgvGioHang.TabIndex = 0;
            // 
            // colGhMaMon
            // 
            this.colGhMaMon.DataPropertyName = "MaMon";
            this.colGhMaMon.FillWeight = 42F;
            this.colGhMaMon.HeaderText = "Mã";
            this.colGhMaMon.Name = "colGhMaMon";
            this.colGhMaMon.ReadOnly = true;
            // 
            // colGhTenMon
            // 
            this.colGhTenMon.DataPropertyName = "TenMon";
            this.colGhTenMon.FillWeight = 135F;
            this.colGhTenMon.HeaderText = "Tên món";
            this.colGhTenMon.Name = "colGhTenMon";
            this.colGhTenMon.ReadOnly = true;
            // 
            // colGhDonGia
            // 
            this.colGhDonGia.DataPropertyName = "DonGia";
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle6.Format = "#,##0";
            this.colGhDonGia.DefaultCellStyle = dataGridViewCellStyle6;
            this.colGhDonGia.FillWeight = 72F;
            this.colGhDonGia.HeaderText = "Đơn giá";
            this.colGhDonGia.Name = "colGhDonGia";
            this.colGhDonGia.ReadOnly = true;
            // 
            // colGhSoLuong
            // 
            this.colGhSoLuong.DataPropertyName = "SoLuong";
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colGhSoLuong.DefaultCellStyle = dataGridViewCellStyle7;
            this.colGhSoLuong.FillWeight = 42F;
            this.colGhSoLuong.HeaderText = "SL";
            this.colGhSoLuong.Name = "colGhSoLuong";
            this.colGhSoLuong.ReadOnly = true;
            // 
            // colGhThanhTien
            // 
            this.colGhThanhTien.DataPropertyName = "ThanhTien";
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle8.Format = "#,##0";
            this.colGhThanhTien.DefaultCellStyle = dataGridViewCellStyle8;
            this.colGhThanhTien.FillWeight = 82F;
            this.colGhThanhTien.HeaderText = "Thành tiền";
            this.colGhThanhTien.Name = "colGhThanhTien";
            this.colGhThanhTien.ReadOnly = true;
            // 
            // colGhGhiChu
            // 
            this.colGhGhiChu.DataPropertyName = "GhiChu";
            this.colGhGhiChu.FillWeight = 105F;
            this.colGhGhiChu.HeaderText = "Ghi chú";
            this.colGhGhiChu.Name = "colGhGhiChu";
            this.colGhGhiChu.ReadOnly = true;
            // 
            // grpThanhToan
            // 
            this.grpThanhToan.Controls.Add(this.btnDong);
            this.grpThanhToan.Controls.Add(this.btnThoatCa);
            this.grpThanhToan.Controls.Add(this.btnThanhToan);
            this.grpThanhToan.Controls.Add(this.lblThuNgan);
            this.grpThanhToan.Controls.Add(this.lblTienThua);
            this.grpThanhToan.Controls.Add(this.lblTitleTienThua);
            this.grpThanhToan.Controls.Add(this.lblTongTien);
            this.grpThanhToan.Controls.Add(this.lblTitleTongTien);
            this.grpThanhToan.Controls.Add(this.lblGiamGia);
            this.grpThanhToan.Controls.Add(this.lblTitleGiamGia);
            this.grpThanhToan.Controls.Add(this.lblTamTinh);
            this.grpThanhToan.Controls.Add(this.lblTitleTamTinh);
            this.grpThanhToan.Controls.Add(this.txtKhachDua);
            this.grpThanhToan.Controls.Add(this.lblKhachDua);
            this.grpThanhToan.Controls.Add(this.cboThanhToan);
            this.grpThanhToan.Controls.Add(this.lblHinhThuc);
            this.grpThanhToan.Controls.Add(this.btnBoMa);
            this.grpThanhToan.Controls.Add(this.btnApDungMa);
            this.grpThanhToan.Controls.Add(this.txtMaGiamGia);
            this.grpThanhToan.Controls.Add(this.lblMaGiamGia);
            this.grpThanhToan.Location = new System.Drawing.Point(504, 342);
            this.grpThanhToan.Name = "grpThanhToan";
            this.grpThanhToan.Size = new System.Drawing.Size(504, 256);
            this.grpThanhToan.TabIndex = 2;
            this.grpThanhToan.TabStop = false;
            this.grpThanhToan.Text = "Thanh toán";
            // 
            // btnDong
            // 
            this.btnDong.Location = new System.Drawing.Point(357, 198);
            this.btnDong.Name = "btnDong";
            this.btnDong.Size = new System.Drawing.Size(132, 40);
            this.btnDong.TabIndex = 19;
            this.btnDong.Text = "Đóng";
            this.btnDong.UseVisualStyleBackColor = true;
            this.btnDong.Click += new System.EventHandler(this.btnDong_Click);
            // 
            // btnThoatCa
            // 
            this.btnThoatCa.Location = new System.Drawing.Point(215, 198);
            this.btnThoatCa.Name = "btnThoatCa";
            this.btnThoatCa.Size = new System.Drawing.Size(132, 40);
            this.btnThoatCa.TabIndex = 18;
            this.btnThoatCa.Text = "Thoát ca";
            this.btnThoatCa.UseVisualStyleBackColor = true;
            this.btnThoatCa.Click += new System.EventHandler(this.btnThoatCa_Click);
            // 
            // btnThanhToan
            // 
            this.btnThanhToan.Location = new System.Drawing.Point(15, 198);
            this.btnThanhToan.Name = "btnThanhToan";
            this.btnThanhToan.Size = new System.Drawing.Size(190, 40);
            this.btnThanhToan.TabIndex = 17;
            this.btnThanhToan.Text = "Thanh toán";
            this.btnThanhToan.UseVisualStyleBackColor = true;
            this.btnThanhToan.Click += new System.EventHandler(this.btnThanhToan_Click);
            // 
            // lblThuNgan
            // 
            this.lblThuNgan.AutoSize = true;
            this.lblThuNgan.Location = new System.Drawing.Point(15, 162);
            this.lblThuNgan.Name = "lblThuNgan";
            this.lblThuNgan.Size = new System.Drawing.Size(56, 13);
            this.lblThuNgan.TabIndex = 16;
            this.lblThuNgan.Text = "Thu ngân:";
            // 
            // lblTienThua
            // 
            this.lblTienThua.AutoSize = true;
            this.lblTienThua.Location = new System.Drawing.Point(340, 128);
            this.lblTienThua.Name = "lblTienThua";
            this.lblTienThua.Size = new System.Drawing.Size(23, 13);
            this.lblTienThua.TabIndex = 15;
            this.lblTienThua.Text = "0 đ";
            // 
            // lblTitleTienThua
            // 
            this.lblTitleTienThua.AutoSize = true;
            this.lblTitleTienThua.Location = new System.Drawing.Point(265, 128);
            this.lblTitleTienThua.Name = "lblTitleTienThua";
            this.lblTitleTienThua.Size = new System.Drawing.Size(55, 13);
            this.lblTitleTienThua.TabIndex = 14;
            this.lblTitleTienThua.Text = "Tiền thừa:";
            // 
            // lblTongTien
            // 
            this.lblTongTien.AutoSize = true;
            this.lblTongTien.Location = new System.Drawing.Point(115, 128);
            this.lblTongTien.Name = "lblTongTien";
            this.lblTongTien.Size = new System.Drawing.Size(23, 13);
            this.lblTongTien.TabIndex = 13;
            this.lblTongTien.Text = "0 đ";
            // 
            // lblTitleTongTien
            // 
            this.lblTitleTongTien.AutoSize = true;
            this.lblTitleTongTien.Location = new System.Drawing.Point(15, 128);
            this.lblTitleTongTien.Name = "lblTitleTongTien";
            this.lblTitleTongTien.Size = new System.Drawing.Size(89, 13);
            this.lblTitleTongTien.TabIndex = 12;
            this.lblTitleTongTien.Text = "Tổng thanh toán:";
            // 
            // lblGiamGia
            // 
            this.lblGiamGia.AutoSize = true;
            this.lblGiamGia.Location = new System.Drawing.Point(340, 98);
            this.lblGiamGia.Name = "lblGiamGia";
            this.lblGiamGia.Size = new System.Drawing.Size(46, 13);
            this.lblGiamGia.TabIndex = 11;
            this.lblGiamGia.Text = "0 đ (0%)";
            // 
            // lblTitleGiamGia
            // 
            this.lblTitleGiamGia.AutoSize = true;
            this.lblTitleGiamGia.Location = new System.Drawing.Point(265, 98);
            this.lblTitleGiamGia.Name = "lblTitleGiamGia";
            this.lblTitleGiamGia.Size = new System.Drawing.Size(51, 13);
            this.lblTitleGiamGia.TabIndex = 10;
            this.lblTitleGiamGia.Text = "Giảm giá:";
            // 
            // lblTamTinh
            // 
            this.lblTamTinh.AutoSize = true;
            this.lblTamTinh.Location = new System.Drawing.Point(115, 98);
            this.lblTamTinh.Name = "lblTamTinh";
            this.lblTamTinh.Size = new System.Drawing.Size(23, 13);
            this.lblTamTinh.TabIndex = 9;
            this.lblTamTinh.Text = "0 đ";
            // 
            // lblTitleTamTinh
            // 
            this.lblTitleTamTinh.AutoSize = true;
            this.lblTitleTamTinh.Location = new System.Drawing.Point(15, 98);
            this.lblTitleTamTinh.Name = "lblTitleTamTinh";
            this.lblTitleTamTinh.Size = new System.Drawing.Size(53, 13);
            this.lblTitleTamTinh.TabIndex = 8;
            this.lblTitleTamTinh.Text = "Tạm tính:";
            // 
            // txtKhachDua
            // 
            this.txtKhachDua.Location = new System.Drawing.Point(340, 59);
            this.txtKhachDua.Name = "txtKhachDua";
            this.txtKhachDua.Size = new System.Drawing.Size(149, 20);
            this.txtKhachDua.TabIndex = 7;
            this.txtKhachDua.TextChanged += new System.EventHandler(this.txtKhachDua_TextChanged);
            // 
            // lblKhachDua
            // 
            this.lblKhachDua.AutoSize = true;
            this.lblKhachDua.Location = new System.Drawing.Point(265, 62);
            this.lblKhachDua.Name = "lblKhachDua";
            this.lblKhachDua.Size = new System.Drawing.Size(63, 13);
            this.lblKhachDua.TabIndex = 6;
            this.lblKhachDua.Text = "Khách đưa:";
            // 
            // cboThanhToan
            // 
            this.cboThanhToan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboThanhToan.FormattingEnabled = true;
            this.cboThanhToan.Items.AddRange(new object[] {
            "Tiền mặt",
            "Chuyển khoản"});
            this.cboThanhToan.Location = new System.Drawing.Point(105, 59);
            this.cboThanhToan.Name = "cboThanhToan";
            this.cboThanhToan.Size = new System.Drawing.Size(150, 21);
            this.cboThanhToan.TabIndex = 5;
            this.cboThanhToan.SelectedIndexChanged += new System.EventHandler(this.cboThanhToan_SelectedIndexChanged);
            // 
            // lblHinhThuc
            // 
            this.lblHinhThuc.AutoSize = true;
            this.lblHinhThuc.Location = new System.Drawing.Point(15, 62);
            this.lblHinhThuc.Name = "lblHinhThuc";
            this.lblHinhThuc.Size = new System.Drawing.Size(65, 13);
            this.lblHinhThuc.TabIndex = 4;
            this.lblHinhThuc.Text = "Thanh toán:";
            // 
            // btnBoMa
            // 
            this.btnBoMa.Location = new System.Drawing.Point(370, 23);
            this.btnBoMa.Name = "btnBoMa";
            this.btnBoMa.Size = new System.Drawing.Size(75, 24);
            this.btnBoMa.TabIndex = 3;
            this.btnBoMa.Text = "Bỏ mã";
            this.btnBoMa.UseVisualStyleBackColor = true;
            this.btnBoMa.Click += new System.EventHandler(this.btnBoMa_Click);
            // 
            // btnApDungMa
            // 
            this.btnApDungMa.Location = new System.Drawing.Point(265, 23);
            this.btnApDungMa.Name = "btnApDungMa";
            this.btnApDungMa.Size = new System.Drawing.Size(95, 24);
            this.btnApDungMa.TabIndex = 2;
            this.btnApDungMa.Text = "Áp dụng mã";
            this.btnApDungMa.UseVisualStyleBackColor = true;
            this.btnApDungMa.Click += new System.EventHandler(this.btnApDungMa_Click);
            // 
            // txtMaGiamGia
            // 
            this.txtMaGiamGia.Location = new System.Drawing.Point(105, 25);
            this.txtMaGiamGia.Name = "txtMaGiamGia";
            this.txtMaGiamGia.Size = new System.Drawing.Size(150, 20);
            this.txtMaGiamGia.TabIndex = 1;
            // 
            // lblMaGiamGia
            // 
            this.lblMaGiamGia.AutoSize = true;
            this.lblMaGiamGia.Location = new System.Drawing.Point(15, 28);
            this.lblMaGiamGia.Name = "lblMaGiamGia";
            this.lblMaGiamGia.Size = new System.Drawing.Size(67, 13);
            this.lblMaGiamGia.TabIndex = 0;
            this.lblMaGiamGia.Text = "Mã giảm giá:";
            // 
            // colTdMa
            // 
            this.colTdMa.DataPropertyName = "Mã";
            this.colTdMa.FillWeight = 53.69722F;
            this.colTdMa.HeaderText = "Mã";
            this.colTdMa.Name = "colTdMa";
            this.colTdMa.ReadOnly = true;
            // 
            // colTdSLKhaDung
            // 
            this.colTdSLKhaDung.DataPropertyName = "SL Khả dụng";
            this.colTdSLKhaDung.FillWeight = 51.5736F;
            this.colTdSLKhaDung.HeaderText = "SL Khả dụng";
            this.colTdSLKhaDung.Name = "colTdSLKhaDung";
            this.colTdSLKhaDung.ReadOnly = true;
            // 
            // colTdTenMon
            // 
            this.colTdTenMon.DataPropertyName = "Tên món";
            this.colTdTenMon.FillWeight = 184.5842F;
            this.colTdTenMon.HeaderText = "Tên món";
            this.colTdTenMon.Name = "colTdTenMon";
            this.colTdTenMon.ReadOnly = true;
            // 
            // colTdDanhMuc
            // 
            this.colTdDanhMuc.DataPropertyName = "Danh mục";
            this.colTdDanhMuc.FillWeight = 123.0561F;
            this.colTdDanhMuc.HeaderText = "Danh mục";
            this.colTdDanhMuc.Name = "colTdDanhMuc";
            this.colTdDanhMuc.ReadOnly = true;
            // 
            // colTdGiaBan
            // 
            this.colTdGiaBan.DataPropertyName = "Giá bán";
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle5.Format = "#,##0";
            this.colTdGiaBan.DefaultCellStyle = dataGridViewCellStyle5;
            this.colTdGiaBan.FillWeight = 95.08883F;
            this.colTdGiaBan.HeaderText = "Giá bán";
            this.colTdGiaBan.Name = "colTdGiaBan";
            this.colTdGiaBan.ReadOnly = true;
            // 
            // frmPosMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1020, 610);
            this.Controls.Add(this.grpThanhToan);
            this.Controls.Add(this.grpGioHang);
            this.Controls.Add(this.grpThucDon);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frmPosMenu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "BÁN HÀNG (POS) - NGUYỄN VĂN COFFEE";
            this.Load += new System.EventHandler(this.frmPosMenu_Load);
            this.grpThucDon.ResumeLayout(false);
            this.grpThucDon.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSoLuong)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvThucDon)).EndInit();
            this.grpGioHang.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvGioHang)).EndInit();
            this.grpThanhToan.ResumeLayout(false);
            this.grpThanhToan.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpThucDon;
        private System.Windows.Forms.Label lblDanhMuc;
        private System.Windows.Forms.ComboBox cboDanhMuc;
        private System.Windows.Forms.Label lblTimMon;
        private System.Windows.Forms.TextBox txtTimMon;
        private System.Windows.Forms.Button btnTimMon;
        private System.Windows.Forms.DataGridView dgvThucDon;
        private System.Windows.Forms.Label lblSoLuong;
        private System.Windows.Forms.NumericUpDown numSoLuong;
        private System.Windows.Forms.Label lblGhiChu;
        private System.Windows.Forms.TextBox txtGhiChu;
        private System.Windows.Forms.Button btnThemVaoGio;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.GroupBox grpGioHang;
        private System.Windows.Forms.DataGridView dgvGioHang;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGhMaMon;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGhTenMon;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGhDonGia;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGhSoLuong;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGhThanhTien;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGhGhiChu;
        private System.Windows.Forms.Button btnXoaMon;
        private System.Windows.Forms.Button btnXoaGio;
        private System.Windows.Forms.GroupBox grpThanhToan;
        private System.Windows.Forms.Label lblMaGiamGia;
        private System.Windows.Forms.TextBox txtMaGiamGia;
        private System.Windows.Forms.Button btnApDungMa;
        private System.Windows.Forms.Button btnBoMa;
        private System.Windows.Forms.Label lblHinhThuc;
        private System.Windows.Forms.ComboBox cboThanhToan;
        private System.Windows.Forms.Label lblKhachDua;
        private System.Windows.Forms.TextBox txtKhachDua;
        private System.Windows.Forms.Label lblTitleTamTinh;
        private System.Windows.Forms.Label lblTamTinh;
        private System.Windows.Forms.Label lblTitleGiamGia;
        private System.Windows.Forms.Label lblGiamGia;
        private System.Windows.Forms.Label lblTitleTongTien;
        private System.Windows.Forms.Label lblTongTien;
        private System.Windows.Forms.Label lblTitleTienThua;
        private System.Windows.Forms.Label lblTienThua;
        private System.Windows.Forms.Label lblThuNgan;
        private System.Windows.Forms.Button btnThanhToan;
        private System.Windows.Forms.Button btnThoatCa;
        private System.Windows.Forms.Button btnDong;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTdMa;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTdSLKhaDung;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTdTenMon;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTdDanhMuc;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTdGiaBan;
    }
}
