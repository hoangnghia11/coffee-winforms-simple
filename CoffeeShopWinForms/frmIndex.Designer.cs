namespace CoffeeShopWinForms
{
    partial class frmIndex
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
            this.grpThongTin = new System.Windows.Forms.GroupBox();
            this.lblTrangThaiCa = new System.Windows.Forms.Label();
            this.lblXinChao = new System.Windows.Forms.Label();
            this.grpCongChucNang = new System.Windows.Forms.GroupBox();
            this.btnQuanLyCa = new System.Windows.Forms.Button();
            this.btnVaoAdmin = new System.Windows.Forms.Button();
            this.btnVaoKho = new System.Windows.Forms.Button();
            this.btnVaoPos = new System.Windows.Forms.Button();
            this.btnDangXuat = new System.Windows.Forms.Button();
            this.btnThoat = new System.Windows.Forms.Button();
            this.grpThongTin.SuspendLayout();
            this.grpCongChucNang.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpThongTin
            // 
            this.grpThongTin.Controls.Add(this.lblTrangThaiCa);
            this.grpThongTin.Controls.Add(this.lblXinChao);
            this.grpThongTin.Location = new System.Drawing.Point(12, 12);
            this.grpThongTin.Name = "grpThongTin";
            this.grpThongTin.Size = new System.Drawing.Size(516, 86);
            this.grpThongTin.TabIndex = 0;
            this.grpThongTin.TabStop = false;
            this.grpThongTin.Text = "Thông tin phiên làm việc";
            // 
            // lblXinChao
            // 
            this.lblXinChao.Location = new System.Drawing.Point(18, 28);
            this.lblXinChao.Name = "lblXinChao";
            this.lblXinChao.Size = new System.Drawing.Size(480, 18);
            this.lblXinChao.TabIndex = 0;
            this.lblXinChao.Text = "Xin chào:";
            // 
            // lblTrangThaiCa
            // 
            this.lblTrangThaiCa.Location = new System.Drawing.Point(18, 54);
            this.lblTrangThaiCa.Name = "lblTrangThaiCa";
            this.lblTrangThaiCa.Size = new System.Drawing.Size(480, 18);
            this.lblTrangThaiCa.TabIndex = 1;
            this.lblTrangThaiCa.Text = "Trạng thái ca:";
            // 
            // grpCongChucNang
            // 
            this.grpCongChucNang.Controls.Add(this.btnQuanLyCa);
            this.grpCongChucNang.Controls.Add(this.btnVaoAdmin);
            this.grpCongChucNang.Controls.Add(this.btnVaoKho);
            this.grpCongChucNang.Controls.Add(this.btnVaoPos);
            this.grpCongChucNang.Location = new System.Drawing.Point(12, 110);
            this.grpCongChucNang.Name = "grpCongChucNang";
            this.grpCongChucNang.Size = new System.Drawing.Size(516, 178);
            this.grpCongChucNang.TabIndex = 1;
            this.grpCongChucNang.TabStop = false;
            this.grpCongChucNang.Text = "Cổng chức năng";
            // 
            // btnVaoPos
            // 
            this.btnVaoPos.Location = new System.Drawing.Point(18, 30);
            this.btnVaoPos.Name = "btnVaoPos";
            this.btnVaoPos.Size = new System.Drawing.Size(232, 58);
            this.btnVaoPos.TabIndex = 0;
            this.btnVaoPos.Text = "1. Bán hàng (POS)";
            this.btnVaoPos.UseVisualStyleBackColor = true;
            this.btnVaoPos.Click += new System.EventHandler(this.btnVaoPos_Click);
            // 
            // btnVaoKho
            // 
            this.btnVaoKho.Location = new System.Drawing.Point(266, 30);
            this.btnVaoKho.Name = "btnVaoKho";
            this.btnVaoKho.Size = new System.Drawing.Size(232, 58);
            this.btnVaoKho.TabIndex = 1;
            this.btnVaoKho.Text = "2. Kho hàng (Warehouse)";
            this.btnVaoKho.UseVisualStyleBackColor = true;
            this.btnVaoKho.Click += new System.EventHandler(this.btnVaoKho_Click);
            // 
            // btnVaoAdmin
            // 
            this.btnVaoAdmin.Location = new System.Drawing.Point(18, 102);
            this.btnVaoAdmin.Name = "btnVaoAdmin";
            this.btnVaoAdmin.Size = new System.Drawing.Size(232, 58);
            this.btnVaoAdmin.TabIndex = 2;
            this.btnVaoAdmin.Text = "3. Quản trị (Admin)";
            this.btnVaoAdmin.UseVisualStyleBackColor = true;
            this.btnVaoAdmin.Click += new System.EventHandler(this.btnVaoAdmin_Click);
            // 
            // btnQuanLyCa
            // 
            this.btnQuanLyCa.Location = new System.Drawing.Point(266, 102);
            this.btnQuanLyCa.Name = "btnQuanLyCa";
            this.btnQuanLyCa.Size = new System.Drawing.Size(232, 58);
            this.btnQuanLyCa.TabIndex = 3;
            this.btnQuanLyCa.Text = "4. Mở / Chốt ca làm việc";
            this.btnQuanLyCa.UseVisualStyleBackColor = true;
            this.btnQuanLyCa.Click += new System.EventHandler(this.btnQuanLyCa_Click);
            // 
            // btnDangXuat
            // 
            this.btnDangXuat.Location = new System.Drawing.Point(268, 304);
            this.btnDangXuat.Name = "btnDangXuat";
            this.btnDangXuat.Size = new System.Drawing.Size(124, 38);
            this.btnDangXuat.TabIndex = 2;
            this.btnDangXuat.Text = "Đăng xuất";
            this.btnDangXuat.UseVisualStyleBackColor = true;
            this.btnDangXuat.Click += new System.EventHandler(this.btnDangXuat_Click);
            // 
            // btnThoat
            // 
            this.btnThoat.Location = new System.Drawing.Point(404, 304);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(124, 38);
            this.btnThoat.TabIndex = 3;
            this.btnThoat.Text = "Thoát";
            this.btnThoat.UseVisualStyleBackColor = true;
            this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);
            // 
            // frmIndex
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(540, 360);
            this.Controls.Add(this.btnThoat);
            this.Controls.Add(this.btnDangXuat);
            this.Controls.Add(this.grpCongChucNang);
            this.Controls.Add(this.grpThongTin);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frmIndex";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "CỔNG CHÍNH - NGUYỄN VĂN COFFEE";
            this.Load += new System.EventHandler(this.frmIndex_Load);
            this.grpThongTin.ResumeLayout(false);
            this.grpCongChucNang.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.GroupBox grpThongTin;
        private System.Windows.Forms.Label lblXinChao;
        private System.Windows.Forms.Label lblTrangThaiCa;
        private System.Windows.Forms.GroupBox grpCongChucNang;
        private System.Windows.Forms.Button btnVaoPos;
        private System.Windows.Forms.Button btnVaoKho;
        private System.Windows.Forms.Button btnVaoAdmin;
        private System.Windows.Forms.Button btnQuanLyCa;
        private System.Windows.Forms.Button btnDangXuat;
        private System.Windows.Forms.Button btnThoat;
    }
}
