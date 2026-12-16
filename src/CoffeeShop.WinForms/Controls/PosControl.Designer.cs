#nullable disable

namespace CoffeeShop.WinForms.Controls
{
    partial class PosControl
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        partial void DisposeCustomResources();

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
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

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this._split = new System.Windows.Forms.SplitContainer();
            this._leftPanel = new System.Windows.Forms.Panel();
            this._productGrid = new System.Windows.Forms.FlowLayoutPanel();
            this._filterBar = new System.Windows.Forms.Panel();
            this._searchRow = new System.Windows.Forms.Panel();
            this._txtSearch = new System.Windows.Forms.TextBox();
            this._btnCustScreen = new System.Windows.Forms.Button();
            this._categoryBar = new System.Windows.Forms.FlowLayoutPanel();
            this._rightPanel = new System.Windows.Forms.Panel();
            this._cartListPanel = new System.Windows.Forms.FlowLayoutPanel();
            this._footer = new System.Windows.Forms.Panel();
            this._btnCheckout = new System.Windows.Forms.Button();
            this._lblFinal = new System.Windows.Forms.Label();
            this._lblDiscount = new System.Windows.Forms.Label();
            this._lblSubtotal = new System.Windows.Forms.Label();
            this._lblVoucherStatus = new System.Windows.Forms.Label();
            this._voucherRow = new System.Windows.Forms.Panel();
            this._txtVoucher = new System.Windows.Forms.TextBox();
            this._btnApplyVoucher = new System.Windows.Forms.Button();
            this._cartHeaderRow = new System.Windows.Forms.Panel();
            this._lblCartTitle = new System.Windows.Forms.Label();
            this._btnClearAll = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this._split)).BeginInit();
            this._split.Panel1.SuspendLayout();
            this._split.Panel2.SuspendLayout();
            this._split.SuspendLayout();
            this._leftPanel.SuspendLayout();
            this._filterBar.SuspendLayout();
            this._searchRow.SuspendLayout();
            this._rightPanel.SuspendLayout();
            this._footer.SuspendLayout();
            this._voucherRow.SuspendLayout();
            this._cartHeaderRow.SuspendLayout();
            this.SuspendLayout();
            // 
            // _split
            // 
            this._split.Dock = System.Windows.Forms.DockStyle.Fill;
            this._split.Location = new System.Drawing.Point(12, 12);
            this._split.Name = "_split";
            // 
            // _split.Panel1
            // 
            this._split.Panel1.Controls.Add(this._leftPanel);
            this._split.Panel1MinSize = 0;
            // 
            // _split.Panel2
            // 
            this._split.Panel2.Controls.Add(this._rightPanel);
            this._split.Panel2MinSize = 0;
            this._split.Size = new System.Drawing.Size(1160, 680);
            this._split.SplitterDistance = 740;
            this._split.TabIndex = 0;
            // 
            // _leftPanel
            // 
            this._leftPanel.Controls.Add(this._productGrid);
            this._leftPanel.Controls.Add(this._filterBar);
            this._leftPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this._leftPanel.Location = new System.Drawing.Point(0, 0);
            this._leftPanel.Name = "_leftPanel";
            this._leftPanel.Padding = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this._leftPanel.Size = new System.Drawing.Size(740, 680);
            this._leftPanel.TabIndex = 0;
            // 
            // _productGrid
            // 
            this._productGrid.AutoScroll = true;
            this._productGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this._productGrid.Location = new System.Drawing.Point(0, 86);
            this._productGrid.Name = "_productGrid";
            this._productGrid.Padding = new System.Windows.Forms.Padding(2);
            this._productGrid.Size = new System.Drawing.Size(732, 594);
            this._productGrid.TabIndex = 0;
            // 
            // _filterBar
            // 
            this._filterBar.Controls.Add(this._searchRow);
            this._filterBar.Controls.Add(this._categoryBar);
            this._filterBar.Dock = System.Windows.Forms.DockStyle.Top;
            this._filterBar.Location = new System.Drawing.Point(0, 0);
            this._filterBar.Name = "_filterBar";
            this._filterBar.Size = new System.Drawing.Size(732, 86);
            this._filterBar.TabIndex = 1;
            // 
            // _searchRow
            // 
            this._searchRow.Controls.Add(this._txtSearch);
            this._searchRow.Controls.Add(this._btnCustScreen);
            this._searchRow.Dock = System.Windows.Forms.DockStyle.Bottom;
            this._searchRow.Location = new System.Drawing.Point(0, 50);
            this._searchRow.Name = "_searchRow";
            this._searchRow.Size = new System.Drawing.Size(732, 36);
            this._searchRow.TabIndex = 1;
            // 
            // _txtSearch
            // 
            this._txtSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this._txtSearch.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this._txtSearch.Location = new System.Drawing.Point(0, 0);
            this._txtSearch.Name = "_txtSearch";
            this._txtSearch.PlaceholderText = "Tìm nhanh tên món...";
            this._txtSearch.Size = new System.Drawing.Size(596, 26);
            this._txtSearch.TabIndex = 0;
            // 
            // _btnCustScreen
            // 
            this._btnCustScreen.BackColor = System.Drawing.Color.White;
            this._btnCustScreen.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnCustScreen.Dock = System.Windows.Forms.DockStyle.Right;
            this._btnCustScreen.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 214, 204);
            this._btnCustScreen.FlatAppearance.BorderSize = 1;
            this._btnCustScreen.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(246, 242, 236);
            this._btnCustScreen.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnCustScreen.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnCustScreen.ForeColor = System.Drawing.Color.FromArgb(44, 30, 26);
            this._btnCustScreen.Location = new System.Drawing.Point(596, 0);
            this._btnCustScreen.Name = "_btnCustScreen";
            this._btnCustScreen.Size = new System.Drawing.Size(136, 32);
            this._btnCustScreen.TabIndex = 1;
            this._btnCustScreen.Text = "Màn hình khách";
            this._btnCustScreen.UseMnemonic = false;
            this._btnCustScreen.UseVisualStyleBackColor = false;
            // 
            // _categoryBar
            // 
            this._categoryBar.AutoScroll = true;
            this._categoryBar.Dock = System.Windows.Forms.DockStyle.Top;
            this._categoryBar.Location = new System.Drawing.Point(0, 0);
            this._categoryBar.Name = "_categoryBar";
            this._categoryBar.Size = new System.Drawing.Size(732, 44);
            this._categoryBar.TabIndex = 0;
            this._categoryBar.WrapContents = false;
            // 
            // _rightPanel
            // 
            this._rightPanel.BackColor = System.Drawing.Color.White;
            this._rightPanel.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._rightPanel.Controls.Add(this._cartListPanel);
            this._rightPanel.Controls.Add(this._footer);
            this._rightPanel.Controls.Add(this._cartHeaderRow);
            this._rightPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this._rightPanel.Location = new System.Drawing.Point(0, 0);
            this._rightPanel.Name = "_rightPanel";
            this._rightPanel.Padding = new System.Windows.Forms.Padding(12);
            this._rightPanel.Size = new System.Drawing.Size(416, 680);
            this._rightPanel.TabIndex = 0;
            // 
            // _cartListPanel
            // 
            this._cartListPanel.AutoScroll = true;
            this._cartListPanel.BackColor = System.Drawing.Color.FromArgb(246, 242, 236);
            this._cartListPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this._cartListPanel.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this._cartListPanel.Location = new System.Drawing.Point(12, 48);
            this._cartListPanel.Name = "_cartListPanel";
            this._cartListPanel.Padding = new System.Windows.Forms.Padding(6);
            this._cartListPanel.Size = new System.Drawing.Size(392, 404);
            this._cartListPanel.TabIndex = 0;
            this._cartListPanel.WrapContents = false;
            // 
            // _footer
            // 
            this._footer.Controls.Add(this._btnCheckout);
            this._footer.Controls.Add(this._lblFinal);
            this._footer.Controls.Add(this._lblDiscount);
            this._footer.Controls.Add(this._lblSubtotal);
            this._footer.Controls.Add(this._lblVoucherStatus);
            this._footer.Controls.Add(this._voucherRow);
            this._footer.Dock = System.Windows.Forms.DockStyle.Bottom;
            this._footer.Location = new System.Drawing.Point(12, 452);
            this._footer.Name = "_footer";
            this._footer.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this._footer.Size = new System.Drawing.Size(392, 216);
            this._footer.TabIndex = 1;
            // 
            // _btnCheckout
            // 
            this._btnCheckout.BackColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this._btnCheckout.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnCheckout.Dock = System.Windows.Forms.DockStyle.Bottom;
            this._btnCheckout.FlatAppearance.BorderSize = 0;
            this._btnCheckout.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(27, 94, 32);
            this._btnCheckout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnCheckout.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this._btnCheckout.ForeColor = System.Drawing.Color.White;
            this._btnCheckout.Location = new System.Drawing.Point(0, 172);
            this._btnCheckout.Name = "_btnCheckout";
            this._btnCheckout.Size = new System.Drawing.Size(392, 44);
            this._btnCheckout.TabIndex = 5;
            this._btnCheckout.Text = "THANH TOÁN ĐƠN";
            this._btnCheckout.UseMnemonic = false;
            this._btnCheckout.UseVisualStyleBackColor = false;
            // 
            // _lblFinal
            // 
            this._lblFinal.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblFinal.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this._lblFinal.ForeColor = System.Drawing.Color.FromArgb(198, 40, 40);
            this._lblFinal.Location = new System.Drawing.Point(0, 112);
            this._lblFinal.Name = "_lblFinal";
            this._lblFinal.Size = new System.Drawing.Size(392, 36);
            this._lblFinal.TabIndex = 4;
            this._lblFinal.Text = "TỔNG CỘNG: 0 đ";
            // 
            // _lblDiscount
            // 
            this._lblDiscount.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblDiscount.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._lblDiscount.ForeColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this._lblDiscount.Location = new System.Drawing.Point(0, 88);
            this._lblDiscount.Name = "_lblDiscount";
            this._lblDiscount.Size = new System.Drawing.Size(392, 24);
            this._lblDiscount.TabIndex = 3;
            this._lblDiscount.Text = "Giảm giá: 0 đ";
            // 
            // _lblSubtotal
            // 
            this._lblSubtotal.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblSubtotal.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this._lblSubtotal.Location = new System.Drawing.Point(0, 64);
            this._lblSubtotal.Name = "_lblSubtotal";
            this._lblSubtotal.Size = new System.Drawing.Size(392, 24);
            this._lblSubtotal.TabIndex = 2;
            this._lblSubtotal.Text = "Tạm tính: 0 đ";
            // 
            // _lblVoucherStatus
            // 
            this._lblVoucherStatus.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblVoucherStatus.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular);
            this._lblVoucherStatus.ForeColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this._lblVoucherStatus.Location = new System.Drawing.Point(0, 42);
            this._lblVoucherStatus.Name = "_lblVoucherStatus";
            this._lblVoucherStatus.Size = new System.Drawing.Size(392, 22);
            this._lblVoucherStatus.TabIndex = 1;
            // 
            // _voucherRow
            // 
            this._voucherRow.Controls.Add(this._txtVoucher);
            this._voucherRow.Controls.Add(this._btnApplyVoucher);
            this._voucherRow.Dock = System.Windows.Forms.DockStyle.Top;
            this._voucherRow.Location = new System.Drawing.Point(0, 8);
            this._voucherRow.Name = "_voucherRow";
            this._voucherRow.Size = new System.Drawing.Size(392, 34);
            this._voucherRow.TabIndex = 0;
            // 
            // _txtVoucher
            // 
            this._txtVoucher.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this._txtVoucher.Dock = System.Windows.Forms.DockStyle.Fill;
            this._txtVoucher.Location = new System.Drawing.Point(0, 0);
            this._txtVoucher.Name = "_txtVoucher";
            this._txtVoucher.PlaceholderText = "Mã giảm giá (VD: WELCOME, VIP20...)";
            this._txtVoucher.Size = new System.Drawing.Size(302, 23);
            this._txtVoucher.TabIndex = 0;
            // 
            // _btnApplyVoucher
            // 
            this._btnApplyVoucher.BackColor = System.Drawing.Color.FromArgb(111, 78, 55);
            this._btnApplyVoucher.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnApplyVoucher.Dock = System.Windows.Forms.DockStyle.Right;
            this._btnApplyVoucher.FlatAppearance.BorderSize = 0;
            this._btnApplyVoucher.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(90, 62, 43);
            this._btnApplyVoucher.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnApplyVoucher.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnApplyVoucher.ForeColor = System.Drawing.Color.White;
            this._btnApplyVoucher.Location = new System.Drawing.Point(302, 0);
            this._btnApplyVoucher.Name = "_btnApplyVoucher";
            this._btnApplyVoucher.Size = new System.Drawing.Size(90, 30);
            this._btnApplyVoucher.TabIndex = 1;
            this._btnApplyVoucher.Text = "Áp dụng";
            this._btnApplyVoucher.UseMnemonic = false;
            this._btnApplyVoucher.UseVisualStyleBackColor = false;
            // 
            // _cartHeaderRow
            // 
            this._cartHeaderRow.Controls.Add(this._lblCartTitle);
            this._cartHeaderRow.Controls.Add(this._btnClearAll);
            this._cartHeaderRow.Dock = System.Windows.Forms.DockStyle.Top;
            this._cartHeaderRow.Location = new System.Drawing.Point(12, 12);
            this._cartHeaderRow.Name = "_cartHeaderRow";
            this._cartHeaderRow.Size = new System.Drawing.Size(392, 36);
            this._cartHeaderRow.TabIndex = 2;
            // 
            // _lblCartTitle
            // 
            this._lblCartTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblCartTitle.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold);
            this._lblCartTitle.ForeColor = System.Drawing.Color.FromArgb(62, 39, 35);
            this._lblCartTitle.Location = new System.Drawing.Point(0, 0);
            this._lblCartTitle.Name = "_lblCartTitle";
            this._lblCartTitle.Size = new System.Drawing.Size(308, 36);
            this._lblCartTitle.TabIndex = 0;
            this._lblCartTitle.Text = "GIỎ HÀNG HIỆN TẠI";
            this._lblCartTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // _btnClearAll
            // 
            this._btnClearAll.BackColor = System.Drawing.Color.White;
            this._btnClearAll.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnClearAll.Dock = System.Windows.Forms.DockStyle.Right;
            this._btnClearAll.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 214, 204);
            this._btnClearAll.FlatAppearance.BorderSize = 1;
            this._btnClearAll.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(246, 242, 236);
            this._btnClearAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnClearAll.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnClearAll.ForeColor = System.Drawing.Color.FromArgb(44, 30, 26);
            this._btnClearAll.Location = new System.Drawing.Point(308, 0);
            this._btnClearAll.Name = "_btnClearAll";
            this._btnClearAll.Size = new System.Drawing.Size(84, 28);
            this._btnClearAll.TabIndex = 1;
            this._btnClearAll.Text = "Xóa hết";
            this._btnClearAll.UseMnemonic = false;
            this._btnClearAll.UseVisualStyleBackColor = false;
            // 
            // PosControl
            // 
            this.BackColor = System.Drawing.Color.FromArgb(246, 242, 236);
            this.Controls.Add(this._split);
            this.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Name = "PosControl";
            this.Padding = new System.Windows.Forms.Padding(12);
            this.Size = new System.Drawing.Size(1160, 680);
            this._searchRow.ResumeLayout(false);
            this._searchRow.PerformLayout();
            this._filterBar.ResumeLayout(false);
            this._leftPanel.ResumeLayout(false);
            this._split.Panel1.ResumeLayout(false);
            this._cartHeaderRow.ResumeLayout(false);
            this._voucherRow.ResumeLayout(false);
            this._voucherRow.PerformLayout();
            this._footer.ResumeLayout(false);
            this._rightPanel.ResumeLayout(false);
            this._split.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this._split)).EndInit();
            this._split.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.SplitContainer _split;
        private System.Windows.Forms.Panel _leftPanel;
        private System.Windows.Forms.FlowLayoutPanel _productGrid;
        private System.Windows.Forms.Panel _filterBar;
        private System.Windows.Forms.Panel _searchRow;
        private System.Windows.Forms.TextBox _txtSearch;
        private System.Windows.Forms.Button _btnCustScreen;
        private System.Windows.Forms.FlowLayoutPanel _categoryBar;
        private System.Windows.Forms.Panel _rightPanel;
        private System.Windows.Forms.FlowLayoutPanel _cartListPanel;
        private System.Windows.Forms.Panel _footer;
        private System.Windows.Forms.Button _btnCheckout;
        private System.Windows.Forms.Label _lblFinal;
        private System.Windows.Forms.Label _lblDiscount;
        private System.Windows.Forms.Label _lblSubtotal;
        private System.Windows.Forms.Label _lblVoucherStatus;
        private System.Windows.Forms.Panel _voucherRow;
        private System.Windows.Forms.TextBox _txtVoucher;
        private System.Windows.Forms.Button _btnApplyVoucher;
        private System.Windows.Forms.Panel _cartHeaderRow;
        private System.Windows.Forms.Label _lblCartTitle;
        private System.Windows.Forms.Button _btnClearAll;
    }
}

#nullable restore
