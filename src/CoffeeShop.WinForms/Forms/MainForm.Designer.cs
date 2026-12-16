#nullable disable
namespace CoffeeShop.WinForms.Forms
{
    partial class MainForm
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
            this._sidebar = new System.Windows.Forms.Panel();
            this._navPanel = new System.Windows.Forms.FlowLayoutPanel();
            this._btnLogout = new System.Windows.Forms.Button();
            this._brandPanel = new System.Windows.Forms.Panel();
            this._lblSub = new System.Windows.Forms.Label();
            this._lblBrand = new System.Windows.Forms.Label();
            this._topBar = new System.Windows.Forms.Panel();
            this._rightTopFlow = new System.Windows.Forms.FlowLayoutPanel();
            this._btnShiftAction = new System.Windows.Forms.Button();
            this._btnCustomerDisplay = new System.Windows.Forms.Button();
            this._lblShiftBadge = new System.Windows.Forms.Label();
            this._lblUserBadge = new System.Windows.Forms.Label();
            this._lblPageTitle = new System.Windows.Forms.Label();
            this._contentHost = new System.Windows.Forms.Panel();
            this._sidebar.SuspendLayout();
            this._brandPanel.SuspendLayout();
            this._topBar.SuspendLayout();
            this._rightTopFlow.SuspendLayout();
            this.SuspendLayout();
            // 
            // _sidebar
            // 
            this._sidebar.BackColor = System.Drawing.Color.FromArgb(62, 39, 35);
            this._sidebar.Controls.Add(this._navPanel);
            this._sidebar.Controls.Add(this._btnLogout);
            this._sidebar.Controls.Add(this._brandPanel);
            this._sidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this._sidebar.Location = new System.Drawing.Point(0, 0);
            this._sidebar.Name = "_sidebar";
            this._sidebar.Padding = new System.Windows.Forms.Padding(10, 12, 10, 12);
            this._sidebar.Size = new System.Drawing.Size(230, 720);
            this._sidebar.TabIndex = 0;
            // 
            // _navPanel
            // 
            this._navPanel.AutoScroll = true;
            this._navPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this._navPanel.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this._navPanel.Location = new System.Drawing.Point(10, 94);
            this._navPanel.Name = "_navPanel";
            this._navPanel.Size = new System.Drawing.Size(210, 576);
            this._navPanel.TabIndex = 1;
            this._navPanel.WrapContents = false;
            // 
            // _btnLogout
            // 
            this._btnLogout.BackColor = System.Drawing.Color.FromArgb(78, 52, 46);
            this._btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnLogout.Dock = System.Windows.Forms.DockStyle.Bottom;
            this._btnLogout.FlatAppearance.BorderSize = 0;
            this._btnLogout.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(111, 78, 55);
            this._btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnLogout.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnLogout.ForeColor = System.Drawing.Color.FromArgb(215, 204, 200);
            this._btnLogout.Location = new System.Drawing.Point(10, 670);
            this._btnLogout.Name = "_btnLogout";
            this._btnLogout.Size = new System.Drawing.Size(210, 38);
            this._btnLogout.TabIndex = 2;
            this._btnLogout.Text = "Đăng xuất";
            this._btnLogout.UseMnemonic = false;
            this._btnLogout.UseVisualStyleBackColor = false;
            // 
            // _brandPanel
            // 
            this._brandPanel.Controls.Add(this._lblSub);
            this._brandPanel.Controls.Add(this._lblBrand);
            this._brandPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this._brandPanel.Location = new System.Drawing.Point(10, 12);
            this._brandPanel.Name = "_brandPanel";
            this._brandPanel.Size = new System.Drawing.Size(210, 82);
            this._brandPanel.TabIndex = 0;
            // 
            // _lblSub
            // 
            this._lblSub.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblSub.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular);
            this._lblSub.ForeColor = System.Drawing.Color.FromArgb(215, 204, 200);
            this._lblSub.Location = new System.Drawing.Point(0, 32);
            this._lblSub.Name = "_lblSub";
            this._lblSub.Size = new System.Drawing.Size(210, 22);
            this._lblSub.TabIndex = 1;
            this._lblSub.Text = "Quản trị viên";
            this._lblSub.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // _lblBrand
            // 
            this._lblBrand.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblBrand.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this._lblBrand.ForeColor = System.Drawing.Color.White;
            this._lblBrand.Location = new System.Drawing.Point(0, 0);
            this._lblBrand.Name = "_lblBrand";
            this._lblBrand.Size = new System.Drawing.Size(210, 32);
            this._lblBrand.TabIndex = 0;
            this._lblBrand.Text = "Coffee Shop";
            this._lblBrand.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // _topBar
            // 
            this._topBar.BackColor = System.Drawing.Color.White;
            this._topBar.Controls.Add(this._rightTopFlow);
            this._topBar.Controls.Add(this._lblPageTitle);
            this._topBar.Dock = System.Windows.Forms.DockStyle.Top;
            this._topBar.Location = new System.Drawing.Point(230, 0);
            this._topBar.Name = "_topBar";
            this._topBar.Padding = new System.Windows.Forms.Padding(16, 8, 16, 8);
            this._topBar.Size = new System.Drawing.Size(970, 58);
            this._topBar.TabIndex = 1;
            // 
            // _rightTopFlow
            // 
            this._rightTopFlow.Controls.Add(this._btnShiftAction);
            this._rightTopFlow.Controls.Add(this._btnCustomerDisplay);
            this._rightTopFlow.Controls.Add(this._lblShiftBadge);
            this._rightTopFlow.Controls.Add(this._lblUserBadge);
            this._rightTopFlow.Dock = System.Windows.Forms.DockStyle.Right;
            this._rightTopFlow.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this._rightTopFlow.Location = new System.Drawing.Point(334, 8);
            this._rightTopFlow.Name = "_rightTopFlow";
            this._rightTopFlow.Padding = new System.Windows.Forms.Padding(0, 2, 0, 0);
            this._rightTopFlow.Size = new System.Drawing.Size(620, 42);
            this._rightTopFlow.TabIndex = 1;
            this._rightTopFlow.WrapContents = false;
            // 
            // _btnShiftAction
            // 
            this._btnShiftAction.BackColor = System.Drawing.Color.FromArgb(111, 78, 55);
            this._btnShiftAction.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnShiftAction.FlatAppearance.BorderSize = 0;
            this._btnShiftAction.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(90, 62, 43);
            this._btnShiftAction.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnShiftAction.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnShiftAction.ForeColor = System.Drawing.Color.White;
            this._btnShiftAction.Location = new System.Drawing.Point(507, 5);
            this._btnShiftAction.Name = "_btnShiftAction";
            this._btnShiftAction.Size = new System.Drawing.Size(110, 34);
            this._btnShiftAction.TabIndex = 0;
            this._btnShiftAction.Text = "Mở ca";
            this._btnShiftAction.UseMnemonic = false;
            this._btnShiftAction.UseVisualStyleBackColor = false;
            // 
            // _btnCustomerDisplay
            // 
            this._btnCustomerDisplay.BackColor = System.Drawing.Color.White;
            this._btnCustomerDisplay.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnCustomerDisplay.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 214, 204);
            this._btnCustomerDisplay.FlatAppearance.BorderSize = 1;
            this._btnCustomerDisplay.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(246, 242, 236);
            this._btnCustomerDisplay.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnCustomerDisplay.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnCustomerDisplay.ForeColor = System.Drawing.Color.FromArgb(44, 30, 26);
            this._btnCustomerDisplay.Location = new System.Drawing.Point(360, 2);
            this._btnCustomerDisplay.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this._btnCustomerDisplay.Name = "_btnCustomerDisplay";
            this._btnCustomerDisplay.Size = new System.Drawing.Size(136, 34);
            this._btnCustomerDisplay.TabIndex = 1;
            this._btnCustomerDisplay.Text = "Màn hình khách";
            this._btnCustomerDisplay.UseMnemonic = false;
            this._btnCustomerDisplay.UseVisualStyleBackColor = false;
            // 
            // _lblShiftBadge
            // 
            this._lblShiftBadge.AutoSize = true;
            this._lblShiftBadge.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._lblShiftBadge.Location = new System.Drawing.Point(333, 2);
            this._lblShiftBadge.Name = "_lblShiftBadge";
            this._lblShiftBadge.Padding = new System.Windows.Forms.Padding(10, 8, 14, 0);
            this._lblShiftBadge.Size = new System.Drawing.Size(24, 25);
            this._lblShiftBadge.TabIndex = 2;
            // 
            // _lblUserBadge
            // 
            this._lblUserBadge.AutoSize = true;
            this._lblUserBadge.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this._lblUserBadge.ForeColor = System.Drawing.Color.FromArgb(122, 106, 99);
            this._lblUserBadge.Location = new System.Drawing.Point(252, 2);
            this._lblUserBadge.Name = "_lblUserBadge";
            this._lblUserBadge.Padding = new System.Windows.Forms.Padding(8, 8, 12, 0);
            this._lblUserBadge.Size = new System.Drawing.Size(75, 25);
            this._lblUserBadge.TabIndex = 3;
            this._lblUserBadge.Text = "Xin chào";
            // 
            // _lblPageTitle
            // 
            this._lblPageTitle.Dock = System.Windows.Forms.DockStyle.Left;
            this._lblPageTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this._lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(62, 39, 35);
            this._lblPageTitle.Location = new System.Drawing.Point(16, 8);
            this._lblPageTitle.Name = "_lblPageTitle";
            this._lblPageTitle.Size = new System.Drawing.Size(310, 42);
            this._lblPageTitle.TabIndex = 0;
            this._lblPageTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this._lblPageTitle.UseMnemonic = false;
            // 
            // _contentHost
            // 
            this._contentHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this._contentHost.Location = new System.Drawing.Point(230, 58);
            this._contentHost.Name = "_contentHost";
            this._contentHost.Size = new System.Drawing.Size(970, 662);
            this._contentHost.TabIndex = 2;
            // 
            // MainForm
            // 
            this.BackColor = System.Drawing.Color.FromArgb(246, 242, 236);
            this.ClientSize = new System.Drawing.Size(1200, 720);
            this.Controls.Add(this._contentHost);
            this.Controls.Add(this._topBar);
            this.Controls.Add(this._sidebar);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.MinimumSize = new System.Drawing.Size(1200, 720);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản lý Quán Cà Phê";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this._sidebar.ResumeLayout(false);
            this._brandPanel.ResumeLayout(false);
            this._topBar.ResumeLayout(false);
            this._rightTopFlow.ResumeLayout(false);
            this._rightTopFlow.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel _sidebar;
        private System.Windows.Forms.FlowLayoutPanel _navPanel;
        private System.Windows.Forms.Button _btnLogout;
        private System.Windows.Forms.Panel _brandPanel;
        private System.Windows.Forms.Label _lblSub;
        private System.Windows.Forms.Label _lblBrand;
        private System.Windows.Forms.Panel _topBar;
        private System.Windows.Forms.FlowLayoutPanel _rightTopFlow;
        private System.Windows.Forms.Button _btnShiftAction;
        private System.Windows.Forms.Button _btnCustomerDisplay;
        private System.Windows.Forms.Label _lblShiftBadge;
        private System.Windows.Forms.Label _lblUserBadge;
        private System.Windows.Forms.Label _lblPageTitle;
        private System.Windows.Forms.Panel _contentHost;
    }
}
#nullable restore
