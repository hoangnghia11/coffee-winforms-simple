#nullable disable

namespace CoffeeShop.WinForms.Forms
{
    partial class OrderDetailDialog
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this._infoPanel = new System.Windows.Forms.Panel();
            this._lblInfo = new System.Windows.Forms.Label();
            this._grid = new System.Windows.Forms.DataGridView();
            this._colProductName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colQuantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colUnitPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colLineTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colNote = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._footer = new System.Windows.Forms.Panel();
            this._lblTotals = new System.Windows.Forms.Label();
            this._btnPrint = new System.Windows.Forms.Button();
            this._spacer = new System.Windows.Forms.Panel();
            this._btnClose = new System.Windows.Forms.Button();
            this._infoPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._grid)).BeginInit();
            this._footer.SuspendLayout();
            this.SuspendLayout();
            //
            // _infoPanel
            //
            this._infoPanel.BackColor = System.Drawing.Color.FromArgb(246, 242, 236);
            this._infoPanel.Controls.Add(this._lblInfo);
            this._infoPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this._infoPanel.Location = new System.Drawing.Point(0, 0);
            this._infoPanel.Name = "_infoPanel";
            this._infoPanel.Padding = new System.Windows.Forms.Padding(16);
            this._infoPanel.Size = new System.Drawing.Size(640, 115);
            this._infoPanel.TabIndex = 0;
            //
            // _lblInfo
            //
            this._lblInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblInfo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this._lblInfo.Location = new System.Drawing.Point(16, 16);
            this._lblInfo.Name = "_lblInfo";
            this._lblInfo.Size = new System.Drawing.Size(608, 83);
            this._lblInfo.TabIndex = 0;
            //
            // _grid
            //
            this._grid.AllowUserToAddRows = false;
            this._grid.AllowUserToDeleteRows = false;
            this._grid.AllowUserToResizeRows = false;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(44, 30, 26);
            dataGridViewCellStyle3.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(239, 235, 233);
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(44, 30, 26);
            this._grid.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle3;
            this._grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this._grid.BackgroundColor = System.Drawing.Color.White;
            this._grid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._grid.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this._grid.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(246, 242, 236);
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(44, 30, 26);
            dataGridViewCellStyle1.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(246, 242, 236);
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(44, 30, 26);
            this._grid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this._grid.ColumnHeadersHeight = 38;
            this._grid.Columns.Add(this._colProductName);
            this._grid.Columns.Add(this._colQuantity);
            this._grid.Columns.Add(this._colUnitPrice);
            this._grid.Columns.Add(this._colLineTotal);
            this._grid.Columns.Add(this._colNote);
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(44, 30, 26);
            dataGridViewCellStyle2.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(239, 235, 233);
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(44, 30, 26);
            this._grid.DefaultCellStyle = dataGridViewCellStyle2;
            this._grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this._grid.EnableHeadersVisualStyles = false;
            this._grid.GridColor = System.Drawing.Color.FromArgb(224, 214, 204);
            this._grid.Location = new System.Drawing.Point(0, 115);
            this._grid.MultiSelect = false;
            this._grid.Name = "_grid";
            this._grid.ReadOnly = true;
            this._grid.RowHeadersVisible = false;
            this._grid.RowTemplate.Height = 36;
            this._grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this._grid.Size = new System.Drawing.Size(640, 297);
            this._grid.TabIndex = 1;
            //
            // _colProductName
            //
            this._colProductName.HeaderText = "Tên món";
            this._colProductName.Name = "ProductName";
            this._colProductName.ReadOnly = true;
            //
            // _colQuantity
            //
            this._colQuantity.FillWeight = 40F;
            this._colQuantity.HeaderText = "SL";
            this._colQuantity.Name = "Quantity";
            this._colQuantity.ReadOnly = true;
            //
            // _colUnitPrice
            //
            this._colUnitPrice.FillWeight = 75F;
            this._colUnitPrice.HeaderText = "Đơn giá";
            this._colUnitPrice.Name = "UnitPrice";
            this._colUnitPrice.ReadOnly = true;
            //
            // _colLineTotal
            //
            this._colLineTotal.FillWeight = 85F;
            this._colLineTotal.HeaderText = "Thành tiền";
            this._colLineTotal.Name = "LineTotal";
            this._colLineTotal.ReadOnly = true;
            //
            // _colNote
            //
            this._colNote.HeaderText = "Ghi chú";
            this._colNote.Name = "Note";
            this._colNote.ReadOnly = true;
            //
            // _footer
            //
            this._footer.BackColor = System.Drawing.Color.White;
            this._footer.Controls.Add(this._lblTotals);
            this._footer.Controls.Add(this._btnPrint);
            this._footer.Controls.Add(this._spacer);
            this._footer.Controls.Add(this._btnClose);
            this._footer.Dock = System.Windows.Forms.DockStyle.Bottom;
            this._footer.Location = new System.Drawing.Point(0, 412);
            this._footer.Name = "_footer";
            this._footer.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this._footer.Size = new System.Drawing.Size(640, 68);
            this._footer.TabIndex = 2;
            //
            // _lblTotals
            //
            this._lblTotals.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblTotals.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._lblTotals.ForeColor = System.Drawing.Color.FromArgb(62, 39, 35);
            this._lblTotals.Location = new System.Drawing.Point(16, 12);
            this._lblTotals.Name = "_lblTotals";
            this._lblTotals.Size = new System.Drawing.Size(388, 44);
            this._lblTotals.TabIndex = 0;
            this._lblTotals.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // _btnPrint
            //
            this._btnPrint.BackColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this._btnPrint.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnPrint.Dock = System.Windows.Forms.DockStyle.Right;
            this._btnPrint.FlatAppearance.BorderSize = 0;
            this._btnPrint.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(27, 94, 32);
            this._btnPrint.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnPrint.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnPrint.ForeColor = System.Drawing.Color.White;
            this._btnPrint.Location = new System.Drawing.Point(404, 12);
            this._btnPrint.Name = "_btnPrint";
            this._btnPrint.Size = new System.Drawing.Size(112, 44);
            this._btnPrint.TabIndex = 1;
            this._btnPrint.Text = "In hóa đơn";
            this._btnPrint.UseMnemonic = false;
            this._btnPrint.UseVisualStyleBackColor = false;
            //
            // _spacer
            //
            this._spacer.Dock = System.Windows.Forms.DockStyle.Right;
            this._spacer.Location = new System.Drawing.Point(516, 12);
            this._spacer.Name = "_spacer";
            this._spacer.Size = new System.Drawing.Size(8, 44);
            this._spacer.TabIndex = 2;
            //
            // _btnClose
            //
            this._btnClose.BackColor = System.Drawing.Color.FromArgb(111, 78, 55);
            this._btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnClose.Dock = System.Windows.Forms.DockStyle.Right;
            this._btnClose.FlatAppearance.BorderSize = 0;
            this._btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(90, 62, 43);
            this._btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnClose.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnClose.ForeColor = System.Drawing.Color.White;
            this._btnClose.Location = new System.Drawing.Point(524, 12);
            this._btnClose.Name = "_btnClose";
            this._btnClose.Size = new System.Drawing.Size(100, 44);
            this._btnClose.TabIndex = 3;
            this._btnClose.Text = "Đóng";
            this._btnClose.UseMnemonic = false;
            this._btnClose.UseVisualStyleBackColor = false;
            //
            // OrderDetailDialog
            //
            this.AcceptButton = this._btnClose;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(640, 480);
            this.Controls.Add(this._grid);
            this.Controls.Add(this._footer);
            this.Controls.Add(this._infoPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "OrderDetailDialog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Chi tiết đơn hàng";
            this._infoPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this._grid)).EndInit();
            this._footer.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel _infoPanel;
        private System.Windows.Forms.Label _lblInfo;
        private System.Windows.Forms.DataGridView _grid;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colProductName;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colQuantity;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colUnitPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colLineTotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colNote;
        private System.Windows.Forms.Panel _footer;
        private System.Windows.Forms.Label _lblTotals;
        private System.Windows.Forms.Button _btnPrint;
        private System.Windows.Forms.Panel _spacer;
        private System.Windows.Forms.Button _btnClose;
    }
}

#nullable restore
