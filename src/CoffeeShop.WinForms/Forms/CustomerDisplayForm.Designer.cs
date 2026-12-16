#nullable disable
namespace CoffeeShop.WinForms.Forms
{
    partial class CustomerDisplayForm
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
            this.components = new System.ComponentModel.Container();
            this._successResetTimer = new System.Windows.Forms.Timer(this.components);
            this._split = new System.Windows.Forms.SplitContainer();
            this._leftPanel = new System.Windows.Forms.Panel();
            this._lblStateDetail = new System.Windows.Forms.Label();
            this._picQr = new System.Windows.Forms.PictureBox();
            this._lblStateTitle = new System.Windows.Forms.Label();
            this._picLogo = new System.Windows.Forms.PictureBox();
            this._rightPanel = new System.Windows.Forms.Panel();
            this._cartBody = new System.Windows.Forms.FlowLayoutPanel();
            this._footer = new System.Windows.Forms.Panel();
            this._lblTotal = new System.Windows.Forms.Label();
            this._lblDiscount = new System.Windows.Forms.Label();
            this._lblSubtotal = new System.Windows.Forms.Label();
            this._header = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this._split)).BeginInit();
            this._split.Panel1.SuspendLayout();
            this._split.Panel2.SuspendLayout();
            this._split.SuspendLayout();
            this._leftPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._picQr)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._picLogo)).BeginInit();
            this._rightPanel.SuspendLayout();
            this._footer.SuspendLayout();
            this.SuspendLayout();
            // 
            // _successResetTimer
            // 
            this._successResetTimer.Interval = 5000;
            // 
            // _split
            // 
            this._split.Dock = System.Windows.Forms.DockStyle.Fill;
            this._split.Location = new System.Drawing.Point(0, 0);
            this._split.Name = "_split";
            this._split.Panel1.Controls.Add(this._leftPanel);
            this._split.Panel2.Controls.Add(this._rightPanel);
            this._split.Size = new System.Drawing.Size(944, 581);
            this._split.SplitterDistance = 519;
            this._split.TabIndex = 0;
            // 
            // _leftPanel
            // 
            this._leftPanel.BackColor = System.Drawing.Color.White;
            this._leftPanel.Controls.Add(this._lblStateDetail);
            this._leftPanel.Controls.Add(this._picQr);
            this._leftPanel.Controls.Add(this._lblStateTitle);
            this._leftPanel.Controls.Add(this._picLogo);
            this._leftPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this._leftPanel.Location = new System.Drawing.Point(0, 0);
            this._leftPanel.Name = "_leftPanel";
            this._leftPanel.Padding = new System.Windows.Forms.Padding(24);
            this._leftPanel.Size = new System.Drawing.Size(519, 581);
            this._leftPanel.TabIndex = 0;
            // 
            // _lblStateDetail
            // 
            this._lblStateDetail.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblStateDetail.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular);
            this._lblStateDetail.ForeColor = System.Drawing.Color.FromArgb(122, 106, 99);
            this._lblStateDetail.Location = new System.Drawing.Point(24, 450);
            this._lblStateDetail.Name = "_lblStateDetail";
            this._lblStateDetail.Size = new System.Drawing.Size(471, 107);
            this._lblStateDetail.TabIndex = 3;
            this._lblStateDetail.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // _picQr
            // 
            this._picQr.Dock = System.Windows.Forms.DockStyle.Top;
            this._picQr.Location = new System.Drawing.Point(24, 200);
            this._picQr.Name = "_picQr";
            this._picQr.Padding = new System.Windows.Forms.Padding(8);
            this._picQr.Size = new System.Drawing.Size(471, 250);
            this._picQr.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this._picQr.TabIndex = 2;
            this._picQr.TabStop = false;
            this._picQr.Visible = false;
            // 
            // _lblStateTitle
            // 
            this._lblStateTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblStateTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this._lblStateTitle.ForeColor = System.Drawing.Color.FromArgb(62, 39, 35);
            this._lblStateTitle.Location = new System.Drawing.Point(24, 144);
            this._lblStateTitle.Name = "_lblStateTitle";
            this._lblStateTitle.Size = new System.Drawing.Size(471, 56);
            this._lblStateTitle.TabIndex = 1;
            this._lblStateTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // _picLogo
            // 
            this._picLogo.Dock = System.Windows.Forms.DockStyle.Top;
            this._picLogo.Location = new System.Drawing.Point(24, 24);
            this._picLogo.Name = "_picLogo";
            this._picLogo.Size = new System.Drawing.Size(471, 120);
            this._picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this._picLogo.TabIndex = 0;
            this._picLogo.TabStop = false;
            // 
            // _rightPanel
            // 
            this._rightPanel.BackColor = System.Drawing.Color.White;
            this._rightPanel.Controls.Add(this._cartBody);
            this._rightPanel.Controls.Add(this._footer);
            this._rightPanel.Controls.Add(this._header);
            this._rightPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this._rightPanel.Location = new System.Drawing.Point(0, 0);
            this._rightPanel.Name = "_rightPanel";
            this._rightPanel.Size = new System.Drawing.Size(421, 581);
            this._rightPanel.TabIndex = 0;
            // 
            // _cartBody
            // 
            this._cartBody.AutoScroll = true;
            this._cartBody.BackColor = System.Drawing.Color.White;
            this._cartBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this._cartBody.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this._cartBody.Location = new System.Drawing.Point(0, 46);
            this._cartBody.Name = "_cartBody";
            this._cartBody.Padding = new System.Windows.Forms.Padding(8);
            this._cartBody.Size = new System.Drawing.Size(421, 415);
            this._cartBody.TabIndex = 1;
            this._cartBody.WrapContents = false;
            // 
            // _footer
            // 
            this._footer.BackColor = System.Drawing.Color.FromArgb(246, 242, 236);
            this._footer.Controls.Add(this._lblTotal);
            this._footer.Controls.Add(this._lblDiscount);
            this._footer.Controls.Add(this._lblSubtotal);
            this._footer.Dock = System.Windows.Forms.DockStyle.Bottom;
            this._footer.Location = new System.Drawing.Point(0, 461);
            this._footer.Name = "_footer";
            this._footer.Padding = new System.Windows.Forms.Padding(14);
            this._footer.Size = new System.Drawing.Size(421, 120);
            this._footer.TabIndex = 2;
            // 
            // _lblTotal
            // 
            this._lblTotal.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblTotal.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this._lblTotal.ForeColor = System.Drawing.Color.FromArgb(198, 40, 40);
            this._lblTotal.Location = new System.Drawing.Point(14, 62);
            this._lblTotal.Name = "_lblTotal";
            this._lblTotal.Size = new System.Drawing.Size(393, 44);
            this._lblTotal.TabIndex = 2;
            this._lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // _lblDiscount
            // 
            this._lblDiscount.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblDiscount.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._lblDiscount.ForeColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this._lblDiscount.Location = new System.Drawing.Point(14, 38);
            this._lblDiscount.Name = "_lblDiscount";
            this._lblDiscount.Size = new System.Drawing.Size(393, 24);
            this._lblDiscount.TabIndex = 1;
            // 
            // _lblSubtotal
            // 
            this._lblSubtotal.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblSubtotal.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this._lblSubtotal.Location = new System.Drawing.Point(14, 14);
            this._lblSubtotal.Name = "_lblSubtotal";
            this._lblSubtotal.Size = new System.Drawing.Size(393, 24);
            this._lblSubtotal.TabIndex = 0;
            // 
            // _header
            // 
            this._header.BackColor = System.Drawing.Color.FromArgb(62, 39, 35);
            this._header.Dock = System.Windows.Forms.DockStyle.Top;
            this._header.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold);
            this._header.ForeColor = System.Drawing.Color.White;
            this._header.Location = new System.Drawing.Point(0, 0);
            this._header.Name = "_header";
            this._header.Size = new System.Drawing.Size(421, 46);
            this._header.TabIndex = 0;
            this._header.Text = "  THÔNG TIN ĐƠN HÀNG (F11: Toàn màn hình)";
            this._header.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // CustomerDisplayForm
            // 
            this.BackColor = System.Drawing.Color.FromArgb(246, 242, 236);
            this.ClientSize = new System.Drawing.Size(944, 581);
            this.Controls.Add(this._split);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.KeyPreview = true;
            this.MinimumSize = new System.Drawing.Size(760, 480);
            this.Name = "CustomerDisplayForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Màn hình Khách hàng";
            this._split.Panel1.ResumeLayout(false);
            this._split.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this._split)).EndInit();
            this._split.ResumeLayout(false);
            this._leftPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this._picQr)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._picLogo)).EndInit();
            this._rightPanel.ResumeLayout(false);
            this._footer.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Timer _successResetTimer;
        private System.Windows.Forms.SplitContainer _split;
        private System.Windows.Forms.Panel _leftPanel;
        private System.Windows.Forms.Label _lblStateDetail;
        private System.Windows.Forms.PictureBox _picQr;
        private System.Windows.Forms.Label _lblStateTitle;
        private System.Windows.Forms.PictureBox _picLogo;
        private System.Windows.Forms.Panel _rightPanel;
        private System.Windows.Forms.FlowLayoutPanel _cartBody;
        private System.Windows.Forms.Panel _footer;
        private System.Windows.Forms.Label _lblTotal;
        private System.Windows.Forms.Label _lblDiscount;
        private System.Windows.Forms.Label _lblSubtotal;
        private System.Windows.Forms.Label _header;
    }
}
#nullable restore
