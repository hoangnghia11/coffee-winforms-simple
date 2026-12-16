#nullable disable

namespace CoffeeShop.WinForms.Forms
{
    partial class UserEditorDialog
    {
        private System.ComponentModel.IContainer components = null;

        partial void DisposeCustomResources();

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (components != null)
                {
                    components.Dispose();
                }
                DisposeCustomResources();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this._lblFullName = new System.Windows.Forms.Label();
            this._txtFullName = new System.Windows.Forms.TextBox();
            this._lblUsername = new System.Windows.Forms.Label();
            this._txtUsername = new System.Windows.Forms.TextBox();
            this._lblPassword = new System.Windows.Forms.Label();
            this._txtPassword = new System.Windows.Forms.TextBox();
            this._lblRole = new System.Windows.Forms.Label();
            this._cboRole = new System.Windows.Forms.ComboBox();
            this._chkActive = new System.Windows.Forms.CheckBox();
            this._btnCancel = new System.Windows.Forms.Button();
            this._btnSave = new System.Windows.Forms.Button();
            this.SuspendLayout();
            //
            // _lblFullName
            //
            this._lblFullName.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._lblFullName.Location = new System.Drawing.Point(20, 16);
            this._lblFullName.Name = "_lblFullName";
            this._lblFullName.Size = new System.Drawing.Size(380, 20);
            this._lblFullName.TabIndex = 0;
            this._lblFullName.Text = "Họ và tên *";
            //
            // _txtFullName
            //
            this._txtFullName.Location = new System.Drawing.Point(20, 38);
            this._txtFullName.Name = "_txtFullName";
            this._txtFullName.Size = new System.Drawing.Size(380, 28);
            this._txtFullName.TabIndex = 1;
            //
            // _lblUsername
            //
            this._lblUsername.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._lblUsername.Location = new System.Drawing.Point(20, 76);
            this._lblUsername.Name = "_lblUsername";
            this._lblUsername.Size = new System.Drawing.Size(380, 20);
            this._lblUsername.TabIndex = 2;
            this._lblUsername.Text = "Tên đăng nhập *";
            //
            // _txtUsername
            //
            this._txtUsername.Location = new System.Drawing.Point(20, 98);
            this._txtUsername.Name = "_txtUsername";
            this._txtUsername.Size = new System.Drawing.Size(380, 28);
            this._txtUsername.TabIndex = 3;
            //
            // _lblPassword
            //
            this._lblPassword.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._lblPassword.Location = new System.Drawing.Point(20, 136);
            this._lblPassword.Name = "_lblPassword";
            this._lblPassword.Size = new System.Drawing.Size(380, 20);
            this._lblPassword.TabIndex = 4;
            this._lblPassword.Text = "Mật khẩu *";
            //
            // _txtPassword
            //
            this._txtPassword.Location = new System.Drawing.Point(20, 158);
            this._txtPassword.Name = "_txtPassword";
            this._txtPassword.Size = new System.Drawing.Size(380, 28);
            this._txtPassword.TabIndex = 5;
            this._txtPassword.UseSystemPasswordChar = true;
            //
            // _lblRole
            //
            this._lblRole.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._lblRole.Location = new System.Drawing.Point(20, 196);
            this._lblRole.Name = "_lblRole";
            this._lblRole.Size = new System.Drawing.Size(380, 20);
            this._lblRole.TabIndex = 6;
            this._lblRole.Text = "Vai trò *";
            //
            // _cboRole
            //
            this._cboRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cboRole.FormattingEnabled = true;
            this._cboRole.Location = new System.Drawing.Point(20, 218);
            this._cboRole.Name = "_cboRole";
            this._cboRole.Size = new System.Drawing.Size(380, 28);
            this._cboRole.TabIndex = 7;
            //
            // _chkActive
            //
            this._chkActive.Checked = true;
            this._chkActive.CheckState = System.Windows.Forms.CheckState.Checked;
            this._chkActive.Location = new System.Drawing.Point(20, 260);
            this._chkActive.Name = "_chkActive";
            this._chkActive.Size = new System.Drawing.Size(380, 24);
            this._chkActive.TabIndex = 8;
            this._chkActive.Text = "Tài khoản đang hoạt động (Cho phép đăng nhập)";
            this._chkActive.UseVisualStyleBackColor = true;
            //
            // _btnCancel
            //
            this._btnCancel.BackColor = System.Drawing.Color.White;
            this._btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnCancel.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 214, 204);
            this._btnCancel.FlatAppearance.BorderSize = 1;
            this._btnCancel.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(246, 242, 236);
            this._btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnCancel.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnCancel.ForeColor = System.Drawing.Color.FromArgb(44, 30, 26);
            this._btnCancel.Location = new System.Drawing.Point(188, 302);
            this._btnCancel.Name = "_btnCancel";
            this._btnCancel.Size = new System.Drawing.Size(100, 36);
            this._btnCancel.TabIndex = 9;
            this._btnCancel.Text = "Hủy";
            this._btnCancel.UseMnemonic = false;
            this._btnCancel.UseVisualStyleBackColor = false;
            //
            // _btnSave
            //
            this._btnSave.BackColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this._btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnSave.FlatAppearance.BorderSize = 0;
            this._btnSave.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(27, 94, 32);
            this._btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnSave.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnSave.ForeColor = System.Drawing.Color.White;
            this._btnSave.Location = new System.Drawing.Point(296, 302);
            this._btnSave.Name = "_btnSave";
            this._btnSave.Size = new System.Drawing.Size(120, 36);
            this._btnSave.TabIndex = 10;
            this._btnSave.Text = "Lưu tài khoản";
            this._btnSave.UseMnemonic = false;
            this._btnSave.UseVisualStyleBackColor = false;
            //
            // UserEditorDialog
            //
            this.AcceptButton = this._btnSave;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(420, 355);
            this.Controls.Add(this._lblFullName);
            this.Controls.Add(this._txtFullName);
            this.Controls.Add(this._lblUsername);
            this.Controls.Add(this._txtUsername);
            this.Controls.Add(this._lblPassword);
            this.Controls.Add(this._txtPassword);
            this.Controls.Add(this._lblRole);
            this.Controls.Add(this._cboRole);
            this.Controls.Add(this._chkActive);
            this.Controls.Add(this._btnCancel);
            this.Controls.Add(this._btnSave);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "UserEditorDialog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Thêm nhân viên mới";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label _lblFullName;
        private System.Windows.Forms.TextBox _txtFullName;
        private System.Windows.Forms.Label _lblUsername;
        private System.Windows.Forms.TextBox _txtUsername;
        private System.Windows.Forms.Label _lblPassword;
        private System.Windows.Forms.TextBox _txtPassword;
        private System.Windows.Forms.Label _lblRole;
        private System.Windows.Forms.ComboBox _cboRole;
        private System.Windows.Forms.CheckBox _chkActive;
        private System.Windows.Forms.Button _btnCancel;
        private System.Windows.Forms.Button _btnSave;
    }
}

#nullable restore
