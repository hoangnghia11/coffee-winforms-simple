namespace CoffeeShopWinForms
{
    partial class frmMoCa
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
            this.grpMoCa = new System.Windows.Forms.GroupBox();
            this.lblGoiY = new System.Windows.Forms.Label();
            this.txtTienDauCa = new System.Windows.Forms.TextBox();
            this.lblTienDauCa = new System.Windows.Forms.Label();
            this.lblCanhBaoCaCu = new System.Windows.Forms.Label();
            this.lblLoiChao = new System.Windows.Forms.Label();
            this.btnXacNhan = new System.Windows.Forms.Button();
            this.btnHuy = new System.Windows.Forms.Button();
            this.grpMoCa.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpMoCa
            // 
            this.grpMoCa.Controls.Add(this.lblGoiY);
            this.grpMoCa.Controls.Add(this.txtTienDauCa);
            this.grpMoCa.Controls.Add(this.lblTienDauCa);
            this.grpMoCa.Controls.Add(this.lblCanhBaoCaCu);
            this.grpMoCa.Controls.Add(this.lblLoiChao);
            this.grpMoCa.Location = new System.Drawing.Point(12, 12);
            this.grpMoCa.Name = "grpMoCa";
            this.grpMoCa.Size = new System.Drawing.Size(436, 174);
            this.grpMoCa.TabIndex = 0;
            this.grpMoCa.TabStop = false;
            this.grpMoCa.Text = "Thông tin mở ca làm việc";
            // 
            // lblGoiY
            // 
            this.lblGoiY.Location = new System.Drawing.Point(184, 140);
            this.lblGoiY.Name = "lblGoiY";
            this.lblGoiY.Size = new System.Drawing.Size(236, 16);
            this.lblGoiY.TabIndex = 4;
            this.lblGoiY.Text = "(Nhập 0 nếu đầu ca không có tiền sẵn)";
            // 
            // txtTienDauCa
            // 
            this.txtTienDauCa.Location = new System.Drawing.Point(184, 111);
            this.txtTienDauCa.Name = "txtTienDauCa";
            this.txtTienDauCa.Size = new System.Drawing.Size(236, 20);
            this.txtTienDauCa.TabIndex = 3;
            this.txtTienDauCa.Text = "0";
            // 
            // lblTienDauCa
            // 
            this.lblTienDauCa.Location = new System.Drawing.Point(16, 114);
            this.lblTienDauCa.Name = "lblTienDauCa";
            this.lblTienDauCa.Size = new System.Drawing.Size(160, 16);
            this.lblTienDauCa.TabIndex = 2;
            this.lblTienDauCa.Text = "Tiền mặt đầu ca (VNĐ):";
            // 
            // lblCanhBaoCaCu
            // 
            this.lblCanhBaoCaCu.Location = new System.Drawing.Point(16, 66);
            this.lblCanhBaoCaCu.Name = "lblCanhBaoCaCu";
            this.lblCanhBaoCaCu.Size = new System.Drawing.Size(404, 34);
            this.lblCanhBaoCaCu.TabIndex = 1;
            this.lblCanhBaoCaCu.Text = "Hiện chưa có ca làm việc nào đang mở.";
            // 
            // lblLoiChao
            // 
            this.lblLoiChao.Location = new System.Drawing.Point(16, 24);
            this.lblLoiChao.Name = "lblLoiChao";
            this.lblLoiChao.Size = new System.Drawing.Size(404, 34);
            this.lblLoiChao.TabIndex = 0;
            this.lblLoiChao.Text = "Chào bạn! Vui lòng kiểm đếm tiền mặt trong két để bắt đầu bán hàng.";
            this.lblLoiChao.Click += new System.EventHandler(this.lblLoiChao_Click);
            // 
            // btnXacNhan
            // 
            this.btnXacNhan.Location = new System.Drawing.Point(166, 198);
            this.btnXacNhan.Name = "btnXacNhan";
            this.btnXacNhan.Size = new System.Drawing.Size(168, 36);
            this.btnXacNhan.TabIndex = 1;
            this.btnXacNhan.Text = "Xác nhận && Mở bán";
            this.btnXacNhan.UseVisualStyleBackColor = true;
            this.btnXacNhan.Click += new System.EventHandler(this.btnXacNhan_Click);
            // 
            // btnHuy
            // 
            this.btnHuy.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnHuy.Location = new System.Drawing.Point(346, 198);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(102, 36);
            this.btnHuy.TabIndex = 2;
            this.btnHuy.Text = "Hủy";
            this.btnHuy.UseVisualStyleBackColor = true;
            this.btnHuy.Click += new System.EventHandler(this.btnHuy_Click);
            // 
            // frmMoCa
            // 
            this.AcceptButton = this.btnXacNhan;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnHuy;
            this.ClientSize = new System.Drawing.Size(460, 246);
            this.Controls.Add(this.btnHuy);
            this.Controls.Add(this.btnXacNhan);
            this.Controls.Add(this.grpMoCa);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmMoCa";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "BẮT ĐẦU CA LÀM VIỆC - NGUYỄN VĂN COFFEE";
            this.Load += new System.EventHandler(this.frmMoCa_Load);
            this.grpMoCa.ResumeLayout(false);
            this.grpMoCa.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpMoCa;
        private System.Windows.Forms.Label lblLoiChao;
        private System.Windows.Forms.Label lblCanhBaoCaCu;
        private System.Windows.Forms.Label lblTienDauCa;
        private System.Windows.Forms.TextBox txtTienDauCa;
        private System.Windows.Forms.Label lblGoiY;
        private System.Windows.Forms.Button btnXacNhan;
        private System.Windows.Forms.Button btnHuy;
    }
}
