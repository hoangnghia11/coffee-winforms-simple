#nullable disable

namespace CoffeeShop.WinForms.Controls
{
    partial class VouchersControl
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

            this._topPanel = new System.Windows.Forms.Panel();
            this._flowTop = new System.Windows.Forms.FlowLayoutPanel();
            this._btnAdd = new System.Windows.Forms.Button();
            this._btnToggle = new System.Windows.Forms.Button();
            this._btnDelete = new System.Windows.Forms.Button();
            this._gridCard = new System.Windows.Forms.Panel();
            this._grid = new System.Windows.Forms.DataGridView();
            this._colCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colDiscount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colMinOrder = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colExpiresAt = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colDescription = new System.Windows.Forms.DataGridViewTextBoxColumn();

            this._topPanel.SuspendLayout();
            this._flowTop.SuspendLayout();
            this._gridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._grid)).BeginInit();
            this.SuspendLayout();

            // _topPanel
            this._topPanel.BackColor = System.Drawing.Color.White;
            this._topPanel.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._topPanel.Controls.Add(this._flowTop);
            this._topPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this._topPanel.Location = new System.Drawing.Point(16, 16);
            this._topPanel.Name = "_topPanel";
            this._topPanel.Padding = new System.Windows.Forms.Padding(10);
            this._topPanel.Size = new System.Drawing.Size(1088, 58);
            this._topPanel.TabIndex = 0;

            // _flowTop
            this._flowTop.Controls.Add(this._btnAdd);
            this._flowTop.Controls.Add(this._btnToggle);
            this._flowTop.Controls.Add(this._btnDelete);
            this._flowTop.Dock = System.Windows.Forms.DockStyle.Fill;
            this._flowTop.Location = new System.Drawing.Point(10, 10);
            this._flowTop.Name = "_flowTop";
            this._flowTop.Size = new System.Drawing.Size(1068, 38);
            this._flowTop.TabIndex = 0;

            // _btnAdd
            this._btnAdd.BackColor = System.Drawing.Color.FromArgb(111, 78, 55);
            this._btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnAdd.FlatAppearance.BorderSize = 0;
            this._btnAdd.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(90, 62, 43);
            this._btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnAdd.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnAdd.ForeColor = System.Drawing.Color.White;
            this._btnAdd.Location = new System.Drawing.Point(3, 3);
            this._btnAdd.Name = "_btnAdd";
            this._btnAdd.Size = new System.Drawing.Size(115, 32);
            this._btnAdd.TabIndex = 0;
            this._btnAdd.Text = "+ Thêm mã";
            this._btnAdd.UseMnemonic = false;
            this._btnAdd.UseVisualStyleBackColor = false;

            // _btnToggle
            this._btnToggle.BackColor = System.Drawing.Color.White;
            this._btnToggle.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnToggle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 214, 204);
            this._btnToggle.FlatAppearance.BorderSize = 1;
            this._btnToggle.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(246, 242, 236);
            this._btnToggle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnToggle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnToggle.ForeColor = System.Drawing.Color.FromArgb(44, 30, 26);
            this._btnToggle.Location = new System.Drawing.Point(124, 3);
            this._btnToggle.Name = "_btnToggle";
            this._btnToggle.Size = new System.Drawing.Size(100, 32);
            this._btnToggle.TabIndex = 1;
            this._btnToggle.Text = "Bật / Tắt";
            this._btnToggle.UseMnemonic = false;
            this._btnToggle.UseVisualStyleBackColor = false;

            // _btnDelete
            this._btnDelete.BackColor = System.Drawing.Color.FromArgb(198, 40, 40);
            this._btnDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnDelete.FlatAppearance.BorderSize = 0;
            this._btnDelete.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(142, 0, 0);
            this._btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnDelete.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnDelete.ForeColor = System.Drawing.Color.White;
            this._btnDelete.Location = new System.Drawing.Point(230, 3);
            this._btnDelete.Name = "_btnDelete";
            this._btnDelete.Size = new System.Drawing.Size(96, 32);
            this._btnDelete.TabIndex = 2;
            this._btnDelete.Text = "Xóa mã";
            this._btnDelete.UseMnemonic = false;
            this._btnDelete.UseVisualStyleBackColor = false;

            // _gridCard
            this._gridCard.BackColor = System.Drawing.Color.White;
            this._gridCard.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._gridCard.Controls.Add(this._grid);
            this._gridCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this._gridCard.Location = new System.Drawing.Point(16, 74);
            this._gridCard.Name = "_gridCard";
            this._gridCard.Padding = new System.Windows.Forms.Padding(14);
            this._gridCard.Size = new System.Drawing.Size(1088, 590);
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
            this._grid.Columns.Add(this._colCode);
            this._grid.Columns.Add(this._colDiscount);
            this._grid.Columns.Add(this._colMinOrder);
            this._grid.Columns.Add(this._colExpiresAt);
            this._grid.Columns.Add(this._colStatus);
            this._grid.Columns.Add(this._colDescription);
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
            this._grid.Size = new System.Drawing.Size(1060, 562);
            this._grid.TabIndex = 0;

            // _colCode
            this._colCode.HeaderText = "Mã Voucher";
            this._colCode.Name = "Code";
            this._colCode.ReadOnly = true;

            // _colDiscount
            this._colDiscount.HeaderText = "Giảm (%)";
            this._colDiscount.Name = "Discount";
            this._colDiscount.ReadOnly = true;

            // _colMinOrder
            this._colMinOrder.HeaderText = "Đơn tối thiểu";
            this._colMinOrder.Name = "MinOrder";
            this._colMinOrder.ReadOnly = true;

            // _colExpiresAt
            this._colExpiresAt.HeaderText = "Hạn sử dụng";
            this._colExpiresAt.Name = "ExpiresAt";
            this._colExpiresAt.ReadOnly = true;

            // _colStatus
            this._colStatus.HeaderText = "Trạng thái";
            this._colStatus.Name = "Status";
            this._colStatus.ReadOnly = true;

            // _colDescription
            this._colDescription.HeaderText = "Mô tả";
            this._colDescription.Name = "Description";
            this._colDescription.ReadOnly = true;

            // VouchersControl
            this.BackColor = System.Drawing.Color.FromArgb(246, 242, 236);
            this.Controls.Add(this._gridCard);
            this.Controls.Add(this._topPanel);
            this.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Name = "VouchersControl";
            this.Padding = new System.Windows.Forms.Padding(16);
            this.Size = new System.Drawing.Size(1120, 680);

            this._topPanel.ResumeLayout(false);
            this._flowTop.ResumeLayout(false);
            this._gridCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this._grid)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel _topPanel;
        private System.Windows.Forms.FlowLayoutPanel _flowTop;
        private System.Windows.Forms.Button _btnAdd;
        private System.Windows.Forms.Button _btnToggle;
        private System.Windows.Forms.Button _btnDelete;
        private System.Windows.Forms.Panel _gridCard;
        private System.Windows.Forms.DataGridView _grid;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colDiscount;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colMinOrder;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colExpiresAt;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colDescription;
    }
}

#nullable restore
