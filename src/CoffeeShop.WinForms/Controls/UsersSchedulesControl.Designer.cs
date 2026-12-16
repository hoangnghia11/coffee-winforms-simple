#nullable disable

namespace CoffeeShop.WinForms.Controls
{
    partial class UsersSchedulesControl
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
            System.Windows.Forms.DataGridViewCellStyle userHeaderStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle userDefaultStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle userAltStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle schedHeaderStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle schedDefaultStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle schedAltStyle = new System.Windows.Forms.DataGridViewCellStyle();

            this._tabs = new System.Windows.Forms.TabControl();
            this._tabUsers = new System.Windows.Forms.TabPage();
            this._userBar = new System.Windows.Forms.Panel();
            this._flowUserBar = new System.Windows.Forms.FlowLayoutPanel();
            this._txtSearchUser = new System.Windows.Forms.TextBox();
            this._btnAddUser = new System.Windows.Forms.Button();
            this._btnEditUser = new System.Windows.Forms.Button();
            this._userGridCard = new System.Windows.Forms.Panel();
            this._userGrid = new System.Windows.Forms.DataGridView();
            this._colUserId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colUserFullName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colUserUsername = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colUserRole = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colUserStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._tabSchedules = new System.Windows.Forms.TabPage();
            this._topStack = new System.Windows.Forms.Panel();
            this._filterBar = new System.Windows.Forms.Panel();
            this._flowScheduleFilter = new System.Windows.Forms.FlowLayoutPanel();
            this._lblStartDate = new System.Windows.Forms.Label();
            this._dtStart = new System.Windows.Forms.DateTimePicker();
            this._lblEndDate = new System.Windows.Forms.Label();
            this._dtEnd = new System.Windows.Forms.DateTimePicker();
            this._btnLoadSchedules = new System.Windows.Forms.Button();
            this._btnDeleteSchedule = new System.Windows.Forms.Button();
            this._addBar = new System.Windows.Forms.Panel();
            this._flowScheduleAdd = new System.Windows.Forms.FlowLayoutPanel();
            this._lblAssignUser = new System.Windows.Forms.Label();
            this._cboAssignUser = new System.Windows.Forms.ComboBox();
            this._lblAssignDate = new System.Windows.Forms.Label();
            this._dtAssignDate = new System.Windows.Forms.DateTimePicker();
            this._cboAssignShift = new System.Windows.Forms.ComboBox();
            this._btnAssignSchedule = new System.Windows.Forms.Button();
            this._scheduleGridCard = new System.Windows.Forms.Panel();
            this._scheduleGrid = new System.Windows.Forms.DataGridView();
            this._colSchedDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colSchedDayName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colSchedShift = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colSchedStaff = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._colSchedRole = new System.Windows.Forms.DataGridViewTextBoxColumn();

            this._tabs.SuspendLayout();
            this._tabUsers.SuspendLayout();
            this._userBar.SuspendLayout();
            this._flowUserBar.SuspendLayout();
            this._userGridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._userGrid)).BeginInit();
            this._tabSchedules.SuspendLayout();
            this._topStack.SuspendLayout();
            this._filterBar.SuspendLayout();
            this._flowScheduleFilter.SuspendLayout();
            this._addBar.SuspendLayout();
            this._flowScheduleAdd.SuspendLayout();
            this._scheduleGridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._scheduleGrid)).BeginInit();
            this.SuspendLayout();

            // _tabs
            this._tabs.Controls.Add(this._tabUsers);
            this._tabs.Controls.Add(this._tabSchedules);
            this._tabs.Dock = System.Windows.Forms.DockStyle.Fill;
            this._tabs.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._tabs.Location = new System.Drawing.Point(16, 16);
            this._tabs.Name = "_tabs";
            this._tabs.SelectedIndex = 0;
            this._tabs.Size = new System.Drawing.Size(1088, 648);
            this._tabs.TabIndex = 0;

            // _tabUsers
            this._tabUsers.BackColor = System.Drawing.Color.FromArgb(246, 242, 236);
            this._tabUsers.Controls.Add(this._userGridCard);
            this._tabUsers.Controls.Add(this._userBar);
            this._tabUsers.Location = new System.Drawing.Point(4, 25);
            this._tabUsers.Name = "_tabUsers";
            this._tabUsers.Padding = new System.Windows.Forms.Padding(8);
            this._tabUsers.Size = new System.Drawing.Size(1080, 619);
            this._tabUsers.TabIndex = 0;
            this._tabUsers.Text = "Tài khoản nhân sự";

            // _userBar
            this._userBar.BackColor = System.Drawing.Color.White;
            this._userBar.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._userBar.Controls.Add(this._flowUserBar);
            this._userBar.Dock = System.Windows.Forms.DockStyle.Top;
            this._userBar.Location = new System.Drawing.Point(8, 8);
            this._userBar.Name = "_userBar";
            this._userBar.Padding = new System.Windows.Forms.Padding(10);
            this._userBar.Size = new System.Drawing.Size(1064, 58);
            this._userBar.TabIndex = 0;

            // _flowUserBar
            this._flowUserBar.Controls.Add(this._txtSearchUser);
            this._flowUserBar.Controls.Add(this._btnAddUser);
            this._flowUserBar.Controls.Add(this._btnEditUser);
            this._flowUserBar.Dock = System.Windows.Forms.DockStyle.Fill;
            this._flowUserBar.Location = new System.Drawing.Point(10, 10);
            this._flowUserBar.Name = "_flowUserBar";
            this._flowUserBar.Size = new System.Drawing.Size(1044, 38);
            this._flowUserBar.TabIndex = 0;

            // _txtSearchUser
            this._txtSearchUser.Location = new System.Drawing.Point(3, 3);
            this._txtSearchUser.Name = "_txtSearchUser";
            this._txtSearchUser.PlaceholderText = "Tìm họ tên hoặc username...";
            this._txtSearchUser.Size = new System.Drawing.Size(220, 23);
            this._txtSearchUser.TabIndex = 0;

            // _btnAddUser
            this._btnAddUser.BackColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this._btnAddUser.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnAddUser.FlatAppearance.BorderSize = 0;
            this._btnAddUser.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(27, 94, 32);
            this._btnAddUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnAddUser.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnAddUser.ForeColor = System.Drawing.Color.White;
            this._btnAddUser.Location = new System.Drawing.Point(229, 3);
            this._btnAddUser.Name = "_btnAddUser";
            this._btnAddUser.Size = new System.Drawing.Size(145, 32);
            this._btnAddUser.TabIndex = 1;
            this._btnAddUser.Text = "+ Thêm nhân viên";
            this._btnAddUser.UseMnemonic = false;
            this._btnAddUser.UseVisualStyleBackColor = false;

            // _btnEditUser
            this._btnEditUser.BackColor = System.Drawing.Color.FromArgb(111, 78, 55);
            this._btnEditUser.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnEditUser.FlatAppearance.BorderSize = 0;
            this._btnEditUser.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(90, 62, 43);
            this._btnEditUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnEditUser.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnEditUser.ForeColor = System.Drawing.Color.White;
            this._btnEditUser.Location = new System.Drawing.Point(380, 3);
            this._btnEditUser.Name = "_btnEditUser";
            this._btnEditUser.Size = new System.Drawing.Size(150, 32);
            this._btnEditUser.TabIndex = 2;
            this._btnEditUser.Text = "Sửa / Đổi mật khẩu";
            this._btnEditUser.UseMnemonic = false;
            this._btnEditUser.UseVisualStyleBackColor = false;

            // _userGridCard
            this._userGridCard.BackColor = System.Drawing.Color.White;
            this._userGridCard.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._userGridCard.Controls.Add(this._userGrid);
            this._userGridCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this._userGridCard.Location = new System.Drawing.Point(8, 66);
            this._userGridCard.Name = "_userGridCard";
            this._userGridCard.Padding = new System.Windows.Forms.Padding(14);
            this._userGridCard.Size = new System.Drawing.Size(1064, 545);
            this._userGridCard.TabIndex = 1;

            // _userGrid
            userAltStyle.BackColor = System.Drawing.Color.White;
            userAltStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            userAltStyle.ForeColor = System.Drawing.Color.FromArgb(44, 30, 26);
            userAltStyle.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            userAltStyle.SelectionBackColor = System.Drawing.Color.FromArgb(239, 235, 233);
            userAltStyle.SelectionForeColor = System.Drawing.Color.FromArgb(44, 30, 26);

            userHeaderStyle.BackColor = System.Drawing.Color.FromArgb(246, 242, 236);
            userHeaderStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            userHeaderStyle.ForeColor = System.Drawing.Color.FromArgb(44, 30, 26);
            userHeaderStyle.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            userHeaderStyle.SelectionBackColor = System.Drawing.Color.FromArgb(246, 242, 236);
            userHeaderStyle.SelectionForeColor = System.Drawing.Color.FromArgb(44, 30, 26);

            userDefaultStyle.BackColor = System.Drawing.Color.White;
            userDefaultStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            userDefaultStyle.ForeColor = System.Drawing.Color.FromArgb(44, 30, 26);
            userDefaultStyle.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            userDefaultStyle.SelectionBackColor = System.Drawing.Color.FromArgb(239, 235, 233);
            userDefaultStyle.SelectionForeColor = System.Drawing.Color.FromArgb(44, 30, 26);

            this._userGrid.AllowUserToAddRows = false;
            this._userGrid.AllowUserToDeleteRows = false;
            this._userGrid.AllowUserToResizeRows = false;
            this._userGrid.AlternatingRowsDefaultCellStyle = userAltStyle;
            this._userGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this._userGrid.BackgroundColor = System.Drawing.Color.White;
            this._userGrid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._userGrid.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this._userGrid.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this._userGrid.ColumnHeadersDefaultCellStyle = userHeaderStyle;
            this._userGrid.ColumnHeadersHeight = 38;
            this._userGrid.Columns.Add(this._colUserId);
            this._userGrid.Columns.Add(this._colUserFullName);
            this._userGrid.Columns.Add(this._colUserUsername);
            this._userGrid.Columns.Add(this._colUserRole);
            this._userGrid.Columns.Add(this._colUserStatus);
            this._userGrid.DefaultCellStyle = userDefaultStyle;
            this._userGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this._userGrid.EnableHeadersVisualStyles = false;
            this._userGrid.GridColor = System.Drawing.Color.FromArgb(224, 214, 204);
            this._userGrid.Location = new System.Drawing.Point(14, 14);
            this._userGrid.MultiSelect = false;
            this._userGrid.Name = "_userGrid";
            this._userGrid.ReadOnly = true;
            this._userGrid.RowHeadersVisible = false;
            this._userGrid.RowTemplate.Height = 36;
            this._userGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this._userGrid.Size = new System.Drawing.Size(1036, 517);
            this._userGrid.TabIndex = 0;

            // _colUserId
            this._colUserId.FillWeight = 35F;
            this._colUserId.HeaderText = "ID";
            this._colUserId.Name = "Id";
            this._colUserId.ReadOnly = true;

            // _colUserFullName
            this._colUserFullName.HeaderText = "Họ và tên";
            this._colUserFullName.Name = "FullName";
            this._colUserFullName.ReadOnly = true;

            // _colUserUsername
            this._colUserUsername.HeaderText = "Tên đăng nhập";
            this._colUserUsername.Name = "Username";
            this._colUserUsername.ReadOnly = true;

            // _colUserRole
            this._colUserRole.HeaderText = "Vai trò";
            this._colUserRole.Name = "Role";
            this._colUserRole.ReadOnly = true;

            // _colUserStatus
            this._colUserStatus.HeaderText = "Trạng thái";
            this._colUserStatus.Name = "Status";
            this._colUserStatus.ReadOnly = true;

            // _tabSchedules
            this._tabSchedules.BackColor = System.Drawing.Color.FromArgb(246, 242, 236);
            this._tabSchedules.Controls.Add(this._scheduleGridCard);
            this._tabSchedules.Controls.Add(this._topStack);
            this._tabSchedules.Location = new System.Drawing.Point(4, 25);
            this._tabSchedules.Name = "_tabSchedules";
            this._tabSchedules.Padding = new System.Windows.Forms.Padding(8);
            this._tabSchedules.Size = new System.Drawing.Size(1080, 619);
            this._tabSchedules.TabIndex = 1;
            this._tabSchedules.Text = "Phân ca làm việc";

            // _topStack
            this._topStack.Controls.Add(this._addBar);
            this._topStack.Controls.Add(this._filterBar);
            this._topStack.Dock = System.Windows.Forms.DockStyle.Top;
            this._topStack.Location = new System.Drawing.Point(8, 8);
            this._topStack.Name = "_topStack";
            this._topStack.Size = new System.Drawing.Size(1064, 122);
            this._topStack.TabIndex = 0;

            // _filterBar
            this._filterBar.BackColor = System.Drawing.Color.White;
            this._filterBar.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._filterBar.Controls.Add(this._flowScheduleFilter);
            this._filterBar.Dock = System.Windows.Forms.DockStyle.Top;
            this._filterBar.Location = new System.Drawing.Point(0, 0);
            this._filterBar.Name = "_filterBar";
            this._filterBar.Padding = new System.Windows.Forms.Padding(8);
            this._filterBar.Size = new System.Drawing.Size(1064, 56);
            this._filterBar.TabIndex = 0;

            // _flowScheduleFilter
            this._flowScheduleFilter.Controls.Add(this._lblStartDate);
            this._flowScheduleFilter.Controls.Add(this._dtStart);
            this._flowScheduleFilter.Controls.Add(this._lblEndDate);
            this._flowScheduleFilter.Controls.Add(this._dtEnd);
            this._flowScheduleFilter.Controls.Add(this._btnLoadSchedules);
            this._flowScheduleFilter.Controls.Add(this._btnDeleteSchedule);
            this._flowScheduleFilter.Dock = System.Windows.Forms.DockStyle.Fill;
            this._flowScheduleFilter.Location = new System.Drawing.Point(8, 8);
            this._flowScheduleFilter.Name = "_flowScheduleFilter";
            this._flowScheduleFilter.Size = new System.Drawing.Size(1048, 40);
            this._flowScheduleFilter.TabIndex = 0;
            this._flowScheduleFilter.WrapContents = false;

            // _lblStartDate
            this._lblStartDate.AutoSize = true;
            this._lblStartDate.Location = new System.Drawing.Point(3, 0);
            this._lblStartDate.Name = "_lblStartDate";
            this._lblStartDate.Padding = new System.Windows.Forms.Padding(0, 8, 4, 0);
            this._lblStartDate.Size = new System.Drawing.Size(60, 23);
            this._lblStartDate.TabIndex = 0;
            this._lblStartDate.Text = "Từ ngày:";

            // _dtStart
            this._dtStart.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this._dtStart.Location = new System.Drawing.Point(69, 3);
            this._dtStart.Name = "_dtStart";
            this._dtStart.Size = new System.Drawing.Size(115, 23);
            this._dtStart.TabIndex = 1;

            // _lblEndDate
            this._lblEndDate.AutoSize = true;
            this._lblEndDate.Location = new System.Drawing.Point(190, 0);
            this._lblEndDate.Name = "_lblEndDate";
            this._lblEndDate.Padding = new System.Windows.Forms.Padding(8, 8, 4, 0);
            this._lblEndDate.Size = new System.Drawing.Size(75, 23);
            this._lblEndDate.TabIndex = 2;
            this._lblEndDate.Text = "Đến ngày:";

            // _dtEnd
            this._dtEnd.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this._dtEnd.Location = new System.Drawing.Point(271, 3);
            this._dtEnd.Name = "_dtEnd";
            this._dtEnd.Size = new System.Drawing.Size(115, 23);
            this._dtEnd.TabIndex = 3;

            // _btnLoadSchedules
            this._btnLoadSchedules.BackColor = System.Drawing.Color.FromArgb(111, 78, 55);
            this._btnLoadSchedules.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnLoadSchedules.FlatAppearance.BorderSize = 0;
            this._btnLoadSchedules.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(90, 62, 43);
            this._btnLoadSchedules.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnLoadSchedules.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnLoadSchedules.ForeColor = System.Drawing.Color.White;
            this._btnLoadSchedules.Location = new System.Drawing.Point(392, 3);
            this._btnLoadSchedules.Name = "_btnLoadSchedules";
            this._btnLoadSchedules.Size = new System.Drawing.Size(100, 32);
            this._btnLoadSchedules.TabIndex = 4;
            this._btnLoadSchedules.Text = "Xem lịch";
            this._btnLoadSchedules.UseMnemonic = false;
            this._btnLoadSchedules.UseVisualStyleBackColor = false;

            // _btnDeleteSchedule
            this._btnDeleteSchedule.BackColor = System.Drawing.Color.FromArgb(198, 40, 40);
            this._btnDeleteSchedule.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnDeleteSchedule.FlatAppearance.BorderSize = 0;
            this._btnDeleteSchedule.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(142, 0, 0);
            this._btnDeleteSchedule.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnDeleteSchedule.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnDeleteSchedule.ForeColor = System.Drawing.Color.White;
            this._btnDeleteSchedule.Location = new System.Drawing.Point(498, 3);
            this._btnDeleteSchedule.Name = "_btnDeleteSchedule";
            this._btnDeleteSchedule.Size = new System.Drawing.Size(115, 32);
            this._btnDeleteSchedule.TabIndex = 5;
            this._btnDeleteSchedule.Text = "Xóa phân ca";
            this._btnDeleteSchedule.UseMnemonic = false;
            this._btnDeleteSchedule.UseVisualStyleBackColor = false;

            // _addBar
            this._addBar.BackColor = System.Drawing.Color.White;
            this._addBar.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._addBar.Controls.Add(this._flowScheduleAdd);
            this._addBar.Dock = System.Windows.Forms.DockStyle.Bottom;
            this._addBar.Location = new System.Drawing.Point(0, 64);
            this._addBar.Name = "_addBar";
            this._addBar.Padding = new System.Windows.Forms.Padding(8);
            this._addBar.Size = new System.Drawing.Size(1064, 58);
            this._addBar.TabIndex = 1;

            // _flowScheduleAdd
            this._flowScheduleAdd.Controls.Add(this._lblAssignUser);
            this._flowScheduleAdd.Controls.Add(this._cboAssignUser);
            this._flowScheduleAdd.Controls.Add(this._lblAssignDate);
            this._flowScheduleAdd.Controls.Add(this._dtAssignDate);
            this._flowScheduleAdd.Controls.Add(this._cboAssignShift);
            this._flowScheduleAdd.Controls.Add(this._btnAssignSchedule);
            this._flowScheduleAdd.Dock = System.Windows.Forms.DockStyle.Fill;
            this._flowScheduleAdd.Location = new System.Drawing.Point(8, 8);
            this._flowScheduleAdd.Name = "_flowScheduleAdd";
            this._flowScheduleAdd.Size = new System.Drawing.Size(1048, 42);
            this._flowScheduleAdd.TabIndex = 0;
            this._flowScheduleAdd.WrapContents = false;

            // _lblAssignUser
            this._lblAssignUser.AutoSize = true;
            this._lblAssignUser.Location = new System.Drawing.Point(3, 0);
            this._lblAssignUser.Name = "_lblAssignUser";
            this._lblAssignUser.Padding = new System.Windows.Forms.Padding(0, 8, 4, 0);
            this._lblAssignUser.Size = new System.Drawing.Size(74, 23);
            this._lblAssignUser.TabIndex = 0;
            this._lblAssignUser.Text = "Nhân viên:";

            // _cboAssignUser
            this._cboAssignUser.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cboAssignUser.Location = new System.Drawing.Point(83, 3);
            this._cboAssignUser.Name = "_cboAssignUser";
            this._cboAssignUser.Size = new System.Drawing.Size(190, 23);
            this._cboAssignUser.TabIndex = 1;

            // _lblAssignDate
            this._lblAssignDate.AutoSize = true;
            this._lblAssignDate.Location = new System.Drawing.Point(279, 0);
            this._lblAssignDate.Name = "_lblAssignDate";
            this._lblAssignDate.Padding = new System.Windows.Forms.Padding(8, 8, 4, 0);
            this._lblAssignDate.Size = new System.Drawing.Size(50, 23);
            this._lblAssignDate.TabIndex = 2;
            this._lblAssignDate.Text = "Ngày:";

            // _dtAssignDate
            this._dtAssignDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this._dtAssignDate.Location = new System.Drawing.Point(335, 3);
            this._dtAssignDate.Name = "_dtAssignDate";
            this._dtAssignDate.Size = new System.Drawing.Size(115, 23);
            this._dtAssignDate.TabIndex = 3;

            // _cboAssignShift
            this._cboAssignShift.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cboAssignShift.Location = new System.Drawing.Point(456, 3);
            this._cboAssignShift.Name = "_cboAssignShift";
            this._cboAssignShift.Size = new System.Drawing.Size(185, 23);
            this._cboAssignShift.TabIndex = 4;

            // _btnAssignSchedule
            this._btnAssignSchedule.BackColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this._btnAssignSchedule.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnAssignSchedule.FlatAppearance.BorderSize = 0;
            this._btnAssignSchedule.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(27, 94, 32);
            this._btnAssignSchedule.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnAssignSchedule.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnAssignSchedule.ForeColor = System.Drawing.Color.White;
            this._btnAssignSchedule.Location = new System.Drawing.Point(647, 3);
            this._btnAssignSchedule.Name = "_btnAssignSchedule";
            this._btnAssignSchedule.Size = new System.Drawing.Size(110, 32);
            this._btnAssignSchedule.TabIndex = 5;
            this._btnAssignSchedule.Text = "+ Phân ca";
            this._btnAssignSchedule.UseMnemonic = false;
            this._btnAssignSchedule.UseVisualStyleBackColor = false;

            // _scheduleGridCard
            this._scheduleGridCard.BackColor = System.Drawing.Color.White;
            this._scheduleGridCard.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._scheduleGridCard.Controls.Add(this._scheduleGrid);
            this._scheduleGridCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this._scheduleGridCard.Location = new System.Drawing.Point(8, 130);
            this._scheduleGridCard.Name = "_scheduleGridCard";
            this._scheduleGridCard.Padding = new System.Windows.Forms.Padding(14);
            this._scheduleGridCard.Size = new System.Drawing.Size(1064, 481);
            this._scheduleGridCard.TabIndex = 1;

            // _scheduleGrid
            schedAltStyle.BackColor = System.Drawing.Color.White;
            schedAltStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            schedAltStyle.ForeColor = System.Drawing.Color.FromArgb(44, 30, 26);
            schedAltStyle.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            schedAltStyle.SelectionBackColor = System.Drawing.Color.FromArgb(239, 235, 233);
            schedAltStyle.SelectionForeColor = System.Drawing.Color.FromArgb(44, 30, 26);

            schedHeaderStyle.BackColor = System.Drawing.Color.FromArgb(246, 242, 236);
            schedHeaderStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            schedHeaderStyle.ForeColor = System.Drawing.Color.FromArgb(44, 30, 26);
            schedHeaderStyle.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            schedHeaderStyle.SelectionBackColor = System.Drawing.Color.FromArgb(246, 242, 236);
            schedHeaderStyle.SelectionForeColor = System.Drawing.Color.FromArgb(44, 30, 26);

            schedDefaultStyle.BackColor = System.Drawing.Color.White;
            schedDefaultStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            schedDefaultStyle.ForeColor = System.Drawing.Color.FromArgb(44, 30, 26);
            schedDefaultStyle.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            schedDefaultStyle.SelectionBackColor = System.Drawing.Color.FromArgb(239, 235, 233);
            schedDefaultStyle.SelectionForeColor = System.Drawing.Color.FromArgb(44, 30, 26);

            this._scheduleGrid.AllowUserToAddRows = false;
            this._scheduleGrid.AllowUserToDeleteRows = false;
            this._scheduleGrid.AllowUserToResizeRows = false;
            this._scheduleGrid.AlternatingRowsDefaultCellStyle = schedAltStyle;
            this._scheduleGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this._scheduleGrid.BackgroundColor = System.Drawing.Color.White;
            this._scheduleGrid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._scheduleGrid.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this._scheduleGrid.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this._scheduleGrid.ColumnHeadersDefaultCellStyle = schedHeaderStyle;
            this._scheduleGrid.ColumnHeadersHeight = 38;
            this._scheduleGrid.Columns.Add(this._colSchedDate);
            this._scheduleGrid.Columns.Add(this._colSchedDayName);
            this._scheduleGrid.Columns.Add(this._colSchedShift);
            this._scheduleGrid.Columns.Add(this._colSchedStaff);
            this._scheduleGrid.Columns.Add(this._colSchedRole);
            this._scheduleGrid.DefaultCellStyle = schedDefaultStyle;
            this._scheduleGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this._scheduleGrid.EnableHeadersVisualStyles = false;
            this._scheduleGrid.GridColor = System.Drawing.Color.FromArgb(224, 214, 204);
            this._scheduleGrid.Location = new System.Drawing.Point(14, 14);
            this._scheduleGrid.MultiSelect = false;
            this._scheduleGrid.Name = "_scheduleGrid";
            this._scheduleGrid.ReadOnly = true;
            this._scheduleGrid.RowHeadersVisible = false;
            this._scheduleGrid.RowTemplate.Height = 36;
            this._scheduleGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this._scheduleGrid.Size = new System.Drawing.Size(1036, 453);
            this._scheduleGrid.TabIndex = 0;

            // _colSchedDate
            this._colSchedDate.HeaderText = "Ngày làm";
            this._colSchedDate.Name = "Date";
            this._colSchedDate.ReadOnly = true;

            // _colSchedDayName
            this._colSchedDayName.HeaderText = "Thứ";
            this._colSchedDayName.Name = "DayName";
            this._colSchedDayName.ReadOnly = true;

            // _colSchedShift
            this._colSchedShift.HeaderText = "Ca làm việc";
            this._colSchedShift.Name = "Shift";
            this._colSchedShift.ReadOnly = true;

            // _colSchedStaff
            this._colSchedStaff.HeaderText = "Nhân viên";
            this._colSchedStaff.Name = "Staff";
            this._colSchedStaff.ReadOnly = true;

            // _colSchedRole
            this._colSchedRole.HeaderText = "Chức vụ";
            this._colSchedRole.Name = "Role";
            this._colSchedRole.ReadOnly = true;

            // UsersSchedulesControl
            this.BackColor = System.Drawing.Color.FromArgb(246, 242, 236);
            this.Controls.Add(this._tabs);
            this.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Name = "UsersSchedulesControl";
            this.Padding = new System.Windows.Forms.Padding(16);
            this.Size = new System.Drawing.Size(1120, 680);

            this._tabs.ResumeLayout(false);
            this._tabUsers.ResumeLayout(false);
            this._userBar.ResumeLayout(false);
            this._flowUserBar.ResumeLayout(false);
            this._flowUserBar.PerformLayout();
            this._userGridCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this._userGrid)).EndInit();
            this._tabSchedules.ResumeLayout(false);
            this._topStack.ResumeLayout(false);
            this._filterBar.ResumeLayout(false);
            this._flowScheduleFilter.ResumeLayout(false);
            this._flowScheduleFilter.PerformLayout();
            this._addBar.ResumeLayout(false);
            this._flowScheduleAdd.ResumeLayout(false);
            this._flowScheduleAdd.PerformLayout();
            this._scheduleGridCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this._scheduleGrid)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TabControl _tabs;
        private System.Windows.Forms.TabPage _tabUsers;
        private System.Windows.Forms.Panel _userBar;
        private System.Windows.Forms.FlowLayoutPanel _flowUserBar;
        private System.Windows.Forms.TextBox _txtSearchUser;
        private System.Windows.Forms.Button _btnAddUser;
        private System.Windows.Forms.Button _btnEditUser;
        private System.Windows.Forms.Panel _userGridCard;
        private System.Windows.Forms.DataGridView _userGrid;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colUserId;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colUserFullName;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colUserUsername;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colUserRole;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colUserStatus;
        private System.Windows.Forms.TabPage _tabSchedules;
        private System.Windows.Forms.Panel _topStack;
        private System.Windows.Forms.Panel _filterBar;
        private System.Windows.Forms.FlowLayoutPanel _flowScheduleFilter;
        private System.Windows.Forms.Label _lblStartDate;
        private System.Windows.Forms.DateTimePicker _dtStart;
        private System.Windows.Forms.Label _lblEndDate;
        private System.Windows.Forms.DateTimePicker _dtEnd;
        private System.Windows.Forms.Button _btnLoadSchedules;
        private System.Windows.Forms.Button _btnDeleteSchedule;
        private System.Windows.Forms.Panel _addBar;
        private System.Windows.Forms.FlowLayoutPanel _flowScheduleAdd;
        private System.Windows.Forms.Label _lblAssignUser;
        private System.Windows.Forms.ComboBox _cboAssignUser;
        private System.Windows.Forms.Label _lblAssignDate;
        private System.Windows.Forms.DateTimePicker _dtAssignDate;
        private System.Windows.Forms.ComboBox _cboAssignShift;
        private System.Windows.Forms.Button _btnAssignSchedule;
        private System.Windows.Forms.Panel _scheduleGridCard;
        private System.Windows.Forms.DataGridView _scheduleGrid;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colSchedDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colSchedDayName;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colSchedShift;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colSchedStaff;
        private System.Windows.Forms.DataGridViewTextBoxColumn _colSchedRole;
    }
}

#nullable restore
