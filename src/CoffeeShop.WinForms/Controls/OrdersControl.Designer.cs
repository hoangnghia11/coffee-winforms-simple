#nullable disable

namespace CoffeeShop.WinForms.Controls
{
    partial class OrdersControl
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
            System.Windows.Forms.DataGridViewCellStyle gridHeaderStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle gridDefaultStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle gridAltStyle = new System.Windows.Forms.DataGridViewCellStyle();

            this._filterPanel = new System.Windows.Forms.Panel();
            this._flowFilter = new System.Windows.Forms.FlowLayoutPanel();
            this._lblFrom = new System.Windows.Forms.Label();
            this._dtStart = new System.Windows.Forms.DateTimePicker();
            this._lblTo = new System.Windows.Forms.Label();
            this._dtEnd = new System.Windows.Forms.DateTimePicker();
            this._txtSearch = new System.Windows.Forms.TextBox();
            this._btnFilter = new System.Windows.Forms.Button();
            this._btnDetail = new System.Windows.Forms.Button();
            this._btnCancelOrder = new System.Windows.Forms.Button();
            this._btnExport = new System.Windows.Forms.Button();
            this._gridCard = new System.Windows.Forms.Panel();
            this._grid = new System.Windows.Forms.DataGridView();
            this._colOrderCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colOrderDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colStaffName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colPayment = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colVoucher = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colFinalAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colCancelReason = new System.Windows.Forms.DataGridViewTextBoxColumn();

            this._filterPanel.SuspendLayout();
            this._flowFilter.SuspendLayout();
            this._gridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._grid)).BeginInit();
            this.SuspendLayout();

            // _filterPanel
            this._filterPanel.BackColor = System.Drawing.Color.White;
            this._filterPanel.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._filterPanel.Controls.Add(this._flowFilter);
            this._filterPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this._filterPanel.Location = new System.Drawing.Point(16, 16);
            this._filterPanel.Name = "_filterPanel";
            this._filterPanel.Padding = new System.Windows.Forms.Padding(12);
            this._filterPanel.Size = new System.Drawing.Size(1088, 62);
            this._filterPanel.TabIndex = 0;

            // _flowFilter
            this._flowFilter.Controls.Add(this._lblFrom);
            this._flowFilter.Controls.Add(this._dtStart);
            this._flowFilter.Controls.Add(this._lblTo);
            this._flowFilter.Controls.Add(this._dtEnd);
            this._flowFilter.Controls.Add(this._txtSearch);
            this._flowFilter.Controls.Add(this._btnFilter);
            this._flowFilter.Controls.Add(this._btnDetail);
            this._flowFilter.Controls.Add(this._btnCancelOrder);
            this._flowFilter.Controls.Add(this._btnExport);
            this._flowFilter.Dock = System.Windows.Forms.DockStyle.Fill;
            this._flowFilter.Location = new System.Drawing.Point(12, 12);
            this._flowFilter.Name = "_flowFilter";
            this._flowFilter.Size = new System.Drawing.Size(1064, 38);
            this._flowFilter.TabIndex = 0;
            this._flowFilter.WrapContents = false;

            // _lblFrom
            this._lblFrom.AutoSize = true;
            this._lblFrom.Location = new System.Drawing.Point(3, 0);
            this._lblFrom.Name = "_lblFrom";
            this._lblFrom.Padding = new System.Windows.Forms.Padding(0, 8, 4, 0);
            this._lblFrom.Size = new System.Drawing.Size(28, 23);
            this._lblFrom.TabIndex = 0;
            this._lblFrom.Text = "Từ:";

            // _dtStart
            this._dtStart.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this._dtStart.Location = new System.Drawing.Point(37, 3);
            this._dtStart.Name = "_dtStart";
            this._dtStart.Size = new System.Drawing.Size(104, 23);
            this._dtStart.TabIndex = 1;

            // _lblTo
            this._lblTo.AutoSize = true;
            this._lblTo.Location = new System.Drawing.Point(147, 0);
            this._lblTo.Name = "_lblTo";
            this._lblTo.Padding = new System.Windows.Forms.Padding(8, 8, 4, 0);
            this._lblTo.Size = new System.Drawing.Size(43, 23);
            this._lblTo.TabIndex = 2;
            this._lblTo.Text = "Đến:";

            // _dtEnd
            this._dtEnd.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this._dtEnd.Location = new System.Drawing.Point(196, 3);
            this._dtEnd.Name = "_dtEnd";
            this._dtEnd.Size = new System.Drawing.Size(104, 23);
            this._dtEnd.TabIndex = 3;

            // _txtSearch
            this._txtSearch.Location = new System.Drawing.Point(306, 3);
            this._txtSearch.Name = "_txtSearch";
            this._txtSearch.PlaceholderText = "Mã đơn hoặc nhân viên...";
            this._txtSearch.Size = new System.Drawing.Size(185, 23);
            this._txtSearch.TabIndex = 4;

            // _btnFilter
            this._btnFilter.BackColor = System.Drawing.Color.FromArgb(111, 78, 55);
            this._btnFilter.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnFilter.FlatAppearance.BorderSize = 0;
            this._btnFilter.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(90, 62, 43);
            this._btnFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnFilter.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnFilter.ForeColor = System.Drawing.Color.White;
            this._btnFilter.Location = new System.Drawing.Point(497, 3);
            this._btnFilter.Name = "_btnFilter";
            this._btnFilter.Size = new System.Drawing.Size(90, 32);
            this._btnFilter.TabIndex = 5;
            this._btnFilter.Text = "Tìm kiếm";
            this._btnFilter.UseMnemonic = false;
            this._btnFilter.UseVisualStyleBackColor = false;

            // _btnDetail
            this._btnDetail.BackColor = System.Drawing.Color.White;
            this._btnDetail.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnDetail.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 214, 204);
            this._btnDetail.FlatAppearance.BorderSize = 1;
            this._btnDetail.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(246, 242, 236);
            this._btnDetail.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnDetail.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnDetail.ForeColor = System.Drawing.Color.FromArgb(44, 30, 26);
            this._btnDetail.Location = new System.Drawing.Point(593, 3);
            this._btnDetail.Name = "_btnDetail";
            this._btnDetail.Size = new System.Drawing.Size(86, 32);
            this._btnDetail.TabIndex = 6;
            this._btnDetail.Text = "Chi tiết";
            this._btnDetail.UseMnemonic = false;
            this._btnDetail.UseVisualStyleBackColor = false;

            // _btnCancelOrder
            this._btnCancelOrder.BackColor = System.Drawing.Color.FromArgb(198, 40, 40);
            this._btnCancelOrder.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnCancelOrder.FlatAppearance.BorderSize = 0;
            this._btnCancelOrder.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(142, 0, 0);
            this._btnCancelOrder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnCancelOrder.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnCancelOrder.ForeColor = System.Drawing.Color.White;
            this._btnCancelOrder.Location = new System.Drawing.Point(685, 3);
            this._btnCancelOrder.Name = "_btnCancelOrder";
            this._btnCancelOrder.Size = new System.Drawing.Size(92, 32);
            this._btnCancelOrder.TabIndex = 7;
            this._btnCancelOrder.Text = "Hủy đơn";
            this._btnCancelOrder.UseMnemonic = false;
            this._btnCancelOrder.UseVisualStyleBackColor = false;

            // _btnExport
            this._btnExport.BackColor = System.Drawing.Color.White;
            this._btnExport.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnExport.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 214, 204);
            this._btnExport.FlatAppearance.BorderSize = 1;
            this._btnExport.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(246, 242, 236);
            this._btnExport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnExport.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnExport.ForeColor = System.Drawing.Color.FromArgb(44, 30, 26);
            this._btnExport.Location = new System.Drawing.Point(783, 3);
            this._btnExport.Name = "_btnExport";
            this._btnExport.Size = new System.Drawing.Size(92, 32);
            this._btnExport.TabIndex = 8;
            this._btnExport.Text = "Xuất CSV";
            this._btnExport.UseMnemonic = false;
            this._btnExport.UseVisualStyleBackColor = false;

            // _gridCard
            this._gridCard.BackColor = System.Drawing.Color.White;
            this._gridCard.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._gridCard.Controls.Add(this._grid);
            this._gridCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this._gridCard.Location = new System.Drawing.Point(16, 78);
            this._gridCard.Name = "_gridCard";
            this._gridCard.Padding = new System.Windows.Forms.Padding(14);
            this._gridCard.Size = new System.Drawing.Size(1088, 586);
            this._gridCard.TabIndex = 1;

            // _grid
            gridAltStyle.BackColor = System.Drawing.Color.White;
            gridAltStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            gridAltStyle.ForeColor = System.Drawing.Color.FromArgb(44, 30, 26);
            gridAltStyle.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            gridAltStyle.SelectionBackColor = System.Drawing.Color.FromArgb(239, 235, 233);
            gridAltStyle.SelectionForeColor = System.Drawing.Color.FromArgb(44, 30, 26);

            gridHeaderStyle.BackColor = System.Drawing.Color.FromArgb(246, 242, 236);
            gridHeaderStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            gridHeaderStyle.ForeColor = System.Drawing.Color.FromArgb(44, 30, 26);
            gridHeaderStyle.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            gridHeaderStyle.SelectionBackColor = System.Drawing.Color.FromArgb(246, 242, 236);
            gridHeaderStyle.SelectionForeColor = System.Drawing.Color.FromArgb(44, 30, 26);

            gridDefaultStyle.BackColor = System.Drawing.Color.White;
            gridDefaultStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            gridDefaultStyle.ForeColor = System.Drawing.Color.FromArgb(44, 30, 26);
            gridDefaultStyle.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            gridDefaultStyle.SelectionBackColor = System.Drawing.Color.FromArgb(239, 235, 233);
            gridDefaultStyle.SelectionForeColor = System.Drawing.Color.FromArgb(44, 30, 26);

            this._grid.AllowUserToAddRows = false;
            this._grid.AllowUserToDeleteRows = false;
            this._grid.AllowUserToResizeRows = false;
            this._grid.AlternatingRowsDefaultCellStyle = gridAltStyle;
            this._grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this._grid.BackgroundColor = System.Drawing.Color.White;
            this._grid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._grid.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this._grid.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this._grid.ColumnHeadersDefaultCellStyle = gridHeaderStyle;
            this._grid.ColumnHeadersHeight = 38;
            this._grid.Columns.Add(this._colOrderCode);
            this._grid.Columns.Add(this._colOrderDate);
            this._grid.Columns.Add(this._colStaffName);
            this._grid.Columns.Add(this._colPayment);
            this._grid.Columns.Add(this._colVoucher);
            this._grid.Columns.Add(this._colFinalAmount);
            this._grid.Columns.Add(this._colStatus);
            this._grid.Columns.Add(this._colCancelReason);
            this._grid.DefaultCellStyle = gridDefaultStyle;
            this._grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this._grid.EnableHeadersVisualStyles = false;
            this._grid.GridColor = System.Drawing.Color.FromArgb(224, 214, 204);
            this._grid.Location = new System.Drawing.Point(14, 14);
            this._grid.MultiSelect = false;
            this._grid.Name = "_grid";
            this._grid.ReadOnly = true;
            this._grid.RowHeadersVisible = false;
            this._grid.RowTemplate.Height = 36;
            this._grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this._grid.Size = new System.Drawing.Size(1060, 558);
            this._grid.TabIndex = 0;

            // _colOrderCode
            this._colOrderCode.HeaderText = "Mã đơn";
            this._colOrderCode.Name = "OrderCode";
            this._colOrderCode.ReadOnly = true;

            // _colOrderDate
            this._colOrderDate.HeaderText = "Thời gian";
            this._colOrderDate.Name = "OrderDate";
            this._colOrderDate.ReadOnly = true;

            // _colStaffName
            this._colStaffName.HeaderText = "Thu ngân";
            this._colStaffName.Name = "StaffName";
            this._colStaffName.ReadOnly = true;

            // _colPayment
            this._colPayment.HeaderText = "Thanh toán";
            this._colPayment.Name = "Payment";
            this._colPayment.ReadOnly = true;

            // _colVoucher
            this._colVoucher.HeaderText = "Voucher";
            this._colVoucher.Name = "Voucher";
            this._colVoucher.ReadOnly = true;

            // _colFinalAmount
            this._colFinalAmount.HeaderText = "Thực thu";
            this._colFinalAmount.Name = "FinalAmount";
            this._colFinalAmount.ReadOnly = true;

            // _colStatus
            this._colStatus.HeaderText = "Trạng thái";
            this._colStatus.Name = "Status";
            this._colStatus.ReadOnly = true;

            // _colCancelReason
            this._colCancelReason.HeaderText = "Ghi chú / Hủy";
            this._colCancelReason.Name = "CancelReason";
            this._colCancelReason.ReadOnly = true;

            // OrdersControl
            this.BackColor = System.Drawing.Color.FromArgb(246, 242, 236);
            this.Controls.Add(this._gridCard);
            this.Controls.Add(this._filterPanel);
            this.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Name = "OrdersControl";
            this.Padding = new System.Windows.Forms.Padding(16);
            this.Size = new System.Drawing.Size(1120, 680);

            this._filterPanel.ResumeLayout(false);
            this._flowFilter.ResumeLayout(false);
            this._flowFilter.PerformLayout();
            this._gridCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this._grid)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel _filterPanel;
        private System.Windows.Forms.FlowLayoutPanel _flowFilter;
        private System.Windows.Forms.Label _lblFrom;
        private System.Windows.Forms.DateTimePicker _dtStart;
        private System.Windows.Forms.Label _lblTo;
        private System.Windows.Forms.DateTimePicker _dtEnd;
        private System.Windows.Forms.TextBox _txtSearch;
        private System.Windows.Forms.Button _btnFilter;
        private System.Windows.Forms.Button _btnDetail;
        private System.Windows.Forms.Button _btnCancelOrder;
        private System.Windows.Forms.Button _btnExport;
        private System.Windows.Forms.Panel _gridCard;
        private System.Windows.Forms.DataGridView _grid;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colOrderCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colOrderDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colStaffName;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colPayment;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colVoucher;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colFinalAmount;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colCancelReason;
    }
}

#nullable restore
