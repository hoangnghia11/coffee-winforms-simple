using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CoffeeShopWinForms
{
    public partial class frmAdminSchedules : Form
    {
        private bool dangLocTheoNgay = false;

        public frmAdminSchedules()
        {
            InitializeComponent();
            dgvPhanCa.AutoGenerateColumns = false;
        }

        private void frmAdminSchedules_Load(object sender, EventArgs e)
        {
            dtpNgayLam.Value = DateTime.Today;
            dtpLocNgay.Value = DateTime.Today;
            if (cboCaLam.Items.Count > 0)
            {
                cboCaLam.SelectedIndex = 0;
            }
            LoadNhanVien();
            LoadPhanCa(false);
        }

        private void LoadNhanVien()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(DbConnection.ConnStr))
                {
                    string sql = "SELECT id, fullname FROM users ORDER BY id";
                    using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        cboNhanVien.DataSource = dt;
                        cboNhanVien.DisplayMember = "fullname";
                        cboNhanVien.ValueMember = "id";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách nhân viên: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadPhanCa(bool locTheoNgay)
        {
            try
            {
                string sql = @"SELECT WS.id AS [ID],
                                      U.fullname AS [Nhân viên],
                                      WS.shift_date AS [Ngày làm],
                                      WS.shift_type AS [Ca làm],
                                      WS.user_id
                               FROM work_schedules WS
                               INNER JOIN users U ON WS.user_id = U.id";

                if (locTheoNgay)
                {
                    sql = sql + " WHERE WS.shift_date = @Ngay";
                }
                sql = sql + " ORDER BY WS.shift_date DESC, WS.id DESC";

                using (SqlConnection conn = new SqlConnection(DbConnection.ConnStr))
                {
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        if (locTheoNgay)
                        {
                            cmd.Parameters.AddWithValue("@Ngay", dtpLocNgay.Value.Date);
                        }

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);
                            dgvPhanCa.DataSource = dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải lịch phân ca: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LamMoiForm()
        {
            txtId.Clear();
            if (cboNhanVien.Items.Count > 0)
            {
                cboNhanVien.SelectedIndex = 0;
            }
            dtpNgayLam.Value = DateTime.Today;
            if (cboCaLam.Items.Count > 0)
            {
                cboCaLam.SelectedIndex = 0;
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (cboNhanVien.SelectedValue == null || cboNhanVien.SelectedValue is DataRowView)
            {
                MessageBox.Show("Vui lòng chọn nhân viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cboCaLam.SelectedIndex < 0)
            {
                MessageBox.Show("Vui lòng chọn ca làm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int userId = 0;
            if (!int.TryParse(cboNhanVien.SelectedValue.ToString(), out userId))
            {
                MessageBox.Show("Nhân viên không hợp lệ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DateTime ngayLam = dtpNgayLam.Value.Date;
            string caLam = cboCaLam.SelectedItem.ToString();

            try
            {
                using (SqlConnection conn = new SqlConnection(DbConnection.ConnStr))
                {
                    conn.Open();

                    string checkSql = @"SELECT COUNT(*)
                                        FROM work_schedules
                                        WHERE user_id = @UserId
                                          AND shift_date = @ShiftDate
                                          AND shift_type = @ShiftType";
                    using (SqlCommand cmdCheck = new SqlCommand(checkSql, conn))
                    {
                        cmdCheck.Parameters.AddWithValue("@UserId", userId);
                        cmdCheck.Parameters.AddWithValue("@ShiftDate", ngayLam);
                        cmdCheck.Parameters.AddWithValue("@ShiftType", caLam);
                        int daTonTai = Convert.ToInt32(cmdCheck.ExecuteScalar());
                        if (daTonTai > 0)
                        {
                            MessageBox.Show("Nhân viên này đã được phân ca tương ứng trong ngày đã chọn!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    string insertSql = @"INSERT INTO work_schedules (user_id, shift_date, shift_type, created_at)
                                         VALUES (@UserId, @ShiftDate, @ShiftType, GETDATE())";
                    using (SqlCommand cmdInsert = new SqlCommand(insertSql, conn))
                    {
                        cmdInsert.Parameters.AddWithValue("@UserId", userId);
                        cmdInsert.Parameters.AddWithValue("@ShiftDate", ngayLam);
                        cmdInsert.Parameters.AddWithValue("@ShiftType", caLam);
                        cmdInsert.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Thêm lịch phân ca thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LamMoiForm();
                LoadPhanCa(dangLocTheoNgay);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm lịch phân ca: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            int id = 0;
            if (!int.TryParse(txtId.Text.Trim(), out id) || id <= 0)
            {
                MessageBox.Show("Vui lòng chọn lịch phân ca cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xóa lịch phân ca #" + id + "?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(DbConnection.ConnStr))
                {
                    conn.Open();
                    string sql = "DELETE FROM work_schedules WHERE id = @Id";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", id);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Xóa lịch phân ca thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LamMoiForm();
                LoadPhanCa(dangLocTheoNgay);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa lịch phân ca: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoiForm();
        }

        private void btnLoc_Click(object sender, EventArgs e)
        {
            dangLocTheoNgay = true;
            LoadPhanCa(true);
        }

        private void btnXemTatCa_Click(object sender, EventArgs e)
        {
            dangLocTheoNgay = false;
            LoadPhanCa(false);
        }

        private void dgvPhanCa_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvPhanCa.Rows.Count == 0)
            {
                return;
            }

            DataGridViewRow row = dgvPhanCa.Rows[e.RowIndex];
            if (row.Cells["colId"].Value != null && row.Cells["colId"].Value != DBNull.Value)
            {
                txtId.Text = row.Cells["colId"].Value.ToString();
            }
            if (row.Cells["colUserId"].Value != null && row.Cells["colUserId"].Value != DBNull.Value)
            {
                cboNhanVien.SelectedValue = Convert.ToInt32(row.Cells["colUserId"].Value);
            }
            if (row.Cells["colNgayLam"].Value != null && row.Cells["colNgayLam"].Value != DBNull.Value)
            {
                dtpNgayLam.Value = Convert.ToDateTime(row.Cells["colNgayLam"].Value);
            }
            if (row.Cells["colCaLam"].Value != null && row.Cells["colCaLam"].Value != DBNull.Value)
            {
                cboCaLam.SelectedItem = row.Cells["colCaLam"].Value.ToString();
            }
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
