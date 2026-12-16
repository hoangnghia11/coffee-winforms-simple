#nullable disable
namespace CoffeeShop.WinForms.Forms
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;

        partial void DisposeCustomResources();

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                DisposeCustomResources();
                if (components != null)
                {
                    components.Dispose();
                }
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this._picLogo = new System.Windows.Forms.PictureBox();
            this._lblTitle = new System.Windows.Forms.Label();
            this._lblSubtitle = new System.Windows.Forms.Label();
            this._lblUser = new System.Windows.Forms.Label();
            this._txtUsername = new System.Windows.Forms.TextBox();
            this._lblPass = new System.Windows.Forms.Label();
            this._txtPassword = new System.Windows.Forms.TextBox();
            this._lblError = new System.Windows.Forms.Label();
            this._btnLogin = new System.Windows.Forms.Button();
            this._lblHint = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this._picLogo)).BeginInit();
            this.SuspendLayout();
            // 
            // _picLogo
            // 
            this._picLogo.Location = new System.Drawing.Point(158, 22);
            this._picLogo.Name = "_picLogo";
            this._picLogo.Size = new System.Drawing.Size(64, 64);
            this._picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this._picLogo.TabIndex = 0;
            this._picLogo.TabStop = false;
            // 
            // _lblTitle
            // 
            this._lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this._lblTitle.ForeColor = System.Drawing.Color.FromArgb(62, 39, 35);
            this._lblTitle.Location = new System.Drawing.Point(20, 92);
            this._lblTitle.Name = "_lblTitle";
            this._lblTitle.Size = new System.Drawing.Size(340, 32);
            this._lblTitle.TabIndex = 1;
            this._lblTitle.Text = "COFFEE SHOP";
            this._lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // _lblSubtitle
            // 
            this._lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular);
            this._lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(122, 106, 99);
            this._lblSubtitle.Location = new System.Drawing.Point(20, 124);
            this._lblSubtitle.Name = "_lblSubtitle";
            this._lblSubtitle.Size = new System.Drawing.Size(340, 20);
            this._lblSubtitle.TabIndex = 2;
            this._lblSubtitle.Text = "Hệ thống quản lý quán cà phê";
            this._lblSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this._lblSubtitle.UseMnemonic = false;
            // 
            // _lblUser
            // 
            this._lblUser.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._lblUser.ForeColor = System.Drawing.Color.FromArgb(44, 30, 26);
            this._lblUser.Location = new System.Drawing.Point(30, 158);
            this._lblUser.Name = "_lblUser";
            this._lblUser.Size = new System.Drawing.Size(320, 20);
            this._lblUser.TabIndex = 3;
            this._lblUser.Text = "Tên đăng nhập";
            // 
            // _txtUsername
            // 
            this._txtUsername.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this._txtUsername.Location = new System.Drawing.Point(30, 181);
            this._txtUsername.Name = "_txtUsername";
            this._txtUsername.Size = new System.Drawing.Size(320, 30);
            this._txtUsername.TabIndex = 4;
            // 
            // _lblPass
            // 
            this._lblPass.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._lblPass.ForeColor = System.Drawing.Color.FromArgb(44, 30, 26);
            this._lblPass.Location = new System.Drawing.Point(30, 221);
            this._lblPass.Name = "_lblPass";
            this._lblPass.Size = new System.Drawing.Size(320, 20);
            this._lblPass.TabIndex = 5;
            this._lblPass.Text = "Mật khẩu";
            // 
            // _txtPassword
            // 
            this._txtPassword.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this._txtPassword.Location = new System.Drawing.Point(30, 244);
            this._txtPassword.Name = "_txtPassword";
            this._txtPassword.Size = new System.Drawing.Size(320, 30);
            this._txtPassword.TabIndex = 6;
            this._txtPassword.UseSystemPasswordChar = true;
            // 
            // _lblError
            // 
            this._lblError.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular);
            this._lblError.ForeColor = System.Drawing.Color.FromArgb(198, 40, 40);
            this._lblError.Location = new System.Drawing.Point(30, 280);
            this._lblError.Name = "_lblError";
            this._lblError.Size = new System.Drawing.Size(320, 34);
            this._lblError.TabIndex = 7;
            this._lblError.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // _btnLogin
            // 
            this._btnLogin.BackColor = System.Drawing.Color.FromArgb(111, 78, 55);
            this._btnLogin.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnLogin.FlatAppearance.BorderSize = 0;
            this._btnLogin.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(90, 62, 43);
            this._btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnLogin.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnLogin.ForeColor = System.Drawing.Color.White;
            this._btnLogin.Location = new System.Drawing.Point(30, 320);
            this._btnLogin.Name = "_btnLogin";
            this._btnLogin.Size = new System.Drawing.Size(320, 42);
            this._btnLogin.TabIndex = 8;
            this._btnLogin.Text = "Đăng nhập";
            this._btnLogin.UseMnemonic = false;
            this._btnLogin.UseVisualStyleBackColor = false;
            // 
            // _lblHint
            // 
            this._lblHint.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Regular);
            this._lblHint.ForeColor = System.Drawing.Color.FromArgb(122, 106, 99);
            this._lblHint.Location = new System.Drawing.Point(16, 378);
            this._lblHint.Name = "_lblHint";
            this._lblHint.Size = new System.Drawing.Size(348, 24);
            this._lblHint.TabIndex = 9;
            this._lblHint.Text = "Tài khoản mặc định: admin / staff / thukho  |  MK: 123456";
            this._lblHint.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // LoginForm
            // 
            this.AcceptButton = this._btnLogin;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(380, 420);
            this.Controls.Add(this._picLogo);
            this.Controls.Add(this._lblTitle);
            this.Controls.Add(this._lblSubtitle);
            this.Controls.Add(this._lblUser);
            this.Controls.Add(this._txtUsername);
            this.Controls.Add(this._lblPass);
            this.Controls.Add(this._txtPassword);
            this.Controls.Add(this._lblError);
            this.Controls.Add(this._btnLogin);
            this.Controls.Add(this._lblHint);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "LoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Đăng nhập";
            ((System.ComponentModel.ISupportInitialize)(this._picLogo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.PictureBox _picLogo;
        private System.Windows.Forms.Label _lblTitle;
        private System.Windows.Forms.Label _lblSubtitle;
        private System.Windows.Forms.Label _lblUser;
        private System.Windows.Forms.TextBox _txtUsername;
        private System.Windows.Forms.Label _lblPass;
        private System.Windows.Forms.TextBox _txtPassword;
        private System.Windows.Forms.Label _lblError;
        private System.Windows.Forms.Button _btnLogin;
        private System.Windows.Forms.Label _lblHint;
    }
}
#nullable restore
