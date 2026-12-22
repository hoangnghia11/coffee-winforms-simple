using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CoffeeShopWinForms
{
    public partial class frmWarehouse : Form
    {
        private bool dangLamMoi = false;

        public frmWarehouse()
        {
            InitializeComponent();
            dgvNguyenLieu.AutoGenerateColumns = false;
        }

        private void frmWarehouse_Load(object sender, EventArgs e)
        {
            txtChiPhiNhap.Text = "0";
            LoadNguyenLieu();
        }

        private void LoadNguyenLieu()
        {
            try
            {
                string tuKhoa = txtTimTenNL.Text.Trim();
                string sql = @"SELECT id AS [Mã],
                                      name AS [Tên nguyên liệu],
                                      unit AS [Đơn vị],
                                      quantity AS [Tồn kho],
                                      min_quantity AS [Mức tối thiểu],
                                      last_updated AS [Cập nhật cuối]
                               FROM ingredients
                               WHERE 1 = 1";

                if (tuKhoa != "")
                {
                    sql = sql + " AND name LIKE @Ten";
                }
                if (chkSapHet.Checked)
                {
                    sql = sql + " AND quantity <= min_quantity";
                }
                sql = sql + " ORDER BY id";

                using (SqlConnection conn = new SqlConnection(DbConnection.ConnStr))
                {
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        if (tuKhoa != "")
                        {
                            cmd.Parameters.AddWithValue("@Ten", "%" + tuKhoa + "%");
                        }

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);
                            dgvNguyenLieu.DataSource = dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách nguyên liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CapNhatTonKhoTheoMa(int maNL)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(DbConnection.ConnStr))
                {
                    string sql = "SELECT quantity FROM ingredients WHERE id = @Id";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", maNL);
                        conn.Open();
                        object ketQua = cmd.ExecuteScalar();
                        if (ketQua != null && ketQua != DBNull.Value)
                        {
                            txtTonKho.Text = Convert.ToDecimal(ketQua).ToString("0.##");
                        }
                    }
                }
            }
            catch (Exception)
            {
            }
        }

        private void XoaTrangThongTin()
        {
            txtMaNL.Clear();
            txtTenNL.Clear();
            txtDonVi.Clear();
            txtTonKho.Clear();
            txtMucToiThieu.Clear();
            txtSoLuongNX.Clear();
            txtChiPhiNhap.Text = "0";
            txtGhiChuNX.Clear();
        }

        private void dgvNguyenLieu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow row = dgvNguyenLieu.Rows[e.RowIndex];
            if (row.Cells["colMa"].Value != null && row.Cells["colMa"].Value != DBNull.Value)
            {
                txtMaNL.Text = row.Cells["colMa"].Value.ToString();
            }
            if (row.Cells["colTenNguyenLieu"].Value != null && row.Cells["colTenNguyenLieu"].Value != DBNull.Value)
            {
                txtTenNL.Text = row.Cells["colTenNguyenLieu"].Value.ToString();
            }
            if (row.Cells["colDonVi"].Value != null && row.Cells["colDonVi"].Value != DBNull.Value)
            {
                txtDonVi.Text = row.Cells["colDonVi"].Value.ToString();
            }
            if (row.Cells["colTonKho"].Value != null && row.Cells["colTonKho"].Value != DBNull.Value)
            {
                txtTonKho.Text = Convert.ToDecimal(row.Cells["colTonKho"].Value).ToString("0.##");
            }
            if (row.Cells["colMucToiThieu"].Value != null && row.Cells["colMucToiThieu"].Value != DBNull.Value)
            {
                txtMucToiThieu.Text = Convert.ToDecimal(row.Cells["colMucToiThieu"].Value).ToString("0.##");
            }
        }

        private void btnThemNL_Click(object sender, EventArgs e)
        {
            string tenNL = txtTenNL.Text.Trim();
            string donVi = txtDonVi.Text.Trim();
            decimal mucToiThieu = 0;

            if (tenNL == "")
            {
                MessageBox.Show("Vui lòng nhập tên nguyên liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenNL.Focus();
                return;
            }
            if (donVi == "")
            {
                MessageBox.Show("Vui lòng nhập đơn vị tính!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDonVi.Focus();
                return;
            }
            if (txtMucToiThieu.Text.Trim() != "")
            {
                if (!decimal.TryParse(txtMucToiThieu.Text.Trim(), out mucToiThieu) || mucToiThieu < 0)
                {
                    MessageBox.Show("Mức tối thiểu phải là số không âm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMucToiThieu.Focus();
                    return;
                }
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(DbConnection.ConnStr))
                {
                    string sql = @"INSERT INTO ingredients (name, unit, quantity, min_quantity, last_updated)
                                   VALUES (@Name, @Unit, 0, @MinQuantity, GETDATE())";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Name", tenNL);
                        cmd.Parameters.AddWithValue("@Unit", donVi);
                        cmd.Parameters.AddWithValue("@MinQuantity", mucToiThieu);
                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Thêm nguyên liệu mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                XoaTrangThongTin();
                LoadNguyenLieu();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm nguyên liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSuaNL_Click(object sender, EventArgs e)
        {
            int maNL = 0;
            if (!int.TryParse(txtMaNL.Text.Trim(), out maNL) || maNL <= 0)
            {
                MessageBox.Show("Vui lòng chọn nguyên liệu cần cập nhật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string tenNL = txtTenNL.Text.Trim();
            string donVi = txtDonVi.Text.Trim();
            decimal mucToiThieu = 0;

            if (tenNL == "")
            {
                MessageBox.Show("Vui lòng nhập tên nguyên liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenNL.Focus();
                return;
            }
            if (donVi == "")
            {
                MessageBox.Show("Vui lòng nhập đơn vị tính!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDonVi.Focus();
                return;
            }
            if (!decimal.TryParse(txtMucToiThieu.Text.Trim(), out mucToiThieu) || mucToiThieu < 0)
            {
                MessageBox.Show("Mức tối thiểu phải là số không âm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMucToiThieu.Focus();
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(DbConnection.ConnStr))
                {
                    string sql = @"UPDATE ingredients
                                   SET name = @Name,
                                       unit = @Unit,
                                       min_quantity = @MinQuantity,
                                       last_updated = GETDATE()
                                   WHERE id = @Id";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Name", tenNL);
                        cmd.Parameters.AddWithValue("@Unit", donVi);
                        cmd.Parameters.AddWithValue("@MinQuantity", mucToiThieu);
                        cmd.Parameters.AddWithValue("@Id", maNL);
                        conn.Open();
                        int soDong = cmd.ExecuteNonQuery();
                        if (soDong > 0)
                        {
                            MessageBox.Show("Cập nhật nguyên liệu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadNguyenLieu();
                        }
                        else
                        {
                            MessageBox.Show("Không tìm thấy nguyên liệu cần cập nhật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi cập nhật nguyên liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoaNL_Click(object sender, EventArgs e)
        {
            int maNL = 0;
            if (!int.TryParse(txtMaNL.Text.Trim(), out maNL) || maNL <= 0)
            {
                MessageBox.Show("Vui lòng chọn nguyên liệu cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xóa nguyên liệu này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(DbConnection.ConnStr))
                {
                    conn.Open();

                    string sqlCheckRecipe = "SELECT COUNT(*) FROM recipes WHERE ingredient_id = @Id";
                    using (SqlCommand cmdCheck = new SqlCommand(sqlCheckRecipe, conn))
                    {
                        cmdCheck.Parameters.AddWithValue("@Id", maNL);
                        int soCongThuc = Convert.ToInt32(cmdCheck.ExecuteScalar());
                        if (soCongThuc > 0)
                        {
                            MessageBox.Show("Không thể xóa vì nguyên liệu đang được dùng trong công thức món!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    string sqlCheckLog = "SELECT COUNT(*) FROM inventory_log WHERE ingredient_id = @Id";
                    using (SqlCommand cmdCheckLog = new SqlCommand(sqlCheckLog, conn))
                    {
                        cmdCheckLog.Parameters.AddWithValue("@Id", maNL);
                        int soLichSu = Convert.ToInt32(cmdCheckLog.ExecuteScalar());
                        if (soLichSu > 0)
                        {
                            MessageBox.Show("Không thể xóa vì nguyên liệu đã có lịch sử nhập/xuất kho!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    string sqlDelete = "DELETE FROM ingredients WHERE id = @Id";
                    using (SqlCommand cmdDelete = new SqlCommand(sqlDelete, conn))
                    {
                        cmdDelete.Parameters.AddWithValue("@Id", maNL);
                        cmdDelete.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Xóa nguyên liệu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                XoaTrangThongTin();
                LoadNguyenLieu();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa nguyên liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            dangLamMoi = true;
            XoaTrangThongTin();
            txtTimTenNL.Clear();
            chkSapHet.Checked = false;
            dangLamMoi = false;
            LoadNguyenLieu();
        }

        private void chkSapHet_CheckedChanged(object sender, EventArgs e)
        {
            if (dangLamMoi)
            {
                return;
            }
            LoadNguyenLieu();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            LoadNguyenLieu();
        }

        private void btnNhapKho_Click(object sender, EventArgs e)
        {
            ThucHienNhapXuat("import");
        }

        private void btnXuatKho_Click(object sender, EventArgs e)
        {
            ThucHienNhapXuat("export");
        }

        private void ThucHienNhapXuat(string loai)
        {
            int maNL = 0;
            if (!int.TryParse(txtMaNL.Text.Trim(), out maNL) || maNL <= 0)
            {
                MessageBox.Show("Vui lòng chọn nguyên liệu trong danh sách trước!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal soLuong = 0;
            if (!decimal.TryParse(txtSoLuongNX.Text.Trim(), out soLuong) || soLuong <= 0)
            {
                MessageBox.Show("Số lượng nhập/xuất phải lớn hơn 0!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSoLuongNX.Focus();
                return;
            }

            decimal chiPhi = 0;
            if (loai == "import")
            {
                string chuoiChiPhi = txtChiPhiNhap.Text.Trim();
                if (chuoiChiPhi != "")
                {
                    if (!decimal.TryParse(chuoiChiPhi, out chiPhi) || chiPhi < 0)
                    {
                        MessageBox.Show("Chi phí nhập phải là số không âm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtChiPhiNhap.Focus();
                        return;
                    }
                }
            }

            string ghiChu = txtGhiChuNX.Text.Trim();
            SqlConnection conn = new SqlConnection(DbConnection.ConnStr);
            SqlTransaction tran = null;

            try
            {
                conn.Open();
                tran = conn.BeginTransaction();

                if (loai == "export")
                {
                    string sqlTon = "SELECT quantity FROM ingredients WHERE id = @Id";
                    using (SqlCommand cmdTon = new SqlCommand(sqlTon, conn, tran))
                    {
                        cmdTon.Parameters.AddWithValue("@Id", maNL);
                        object tonObj = cmdTon.ExecuteScalar();
                        if (tonObj == null || tonObj == DBNull.Value)
                        {
                            tran.Rollback();
                            MessageBox.Show("Không tìm thấy nguyên liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        decimal tonHienTai = Convert.ToDecimal(tonObj);
                        if (soLuong > tonHienTai)
                        {
                            tran.Rollback();
                            MessageBox.Show("Số lượng xuất vượt quá tồn kho hiện tại (" + tonHienTai.ToString("0.##") + ")!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }
                }

                string sqlUpdate = "";
                if (loai == "import")
                {
                    sqlUpdate = @"UPDATE ingredients
                                  SET quantity = quantity + @SL,
                                      last_updated = GETDATE()
                                  WHERE id = @Id";
                }
                else
                {
                    sqlUpdate = @"UPDATE ingredients
                                  SET quantity = quantity - @SL,
                                      last_updated = GETDATE()
                                  WHERE id = @Id";
                }

                using (SqlCommand cmdUpdate = new SqlCommand(sqlUpdate, conn, tran))
                {
                    cmdUpdate.Parameters.AddWithValue("@SL", soLuong);
                    cmdUpdate.Parameters.AddWithValue("@Id", maNL);
                    cmdUpdate.ExecuteNonQuery();
                }

                string sqlLog = @"INSERT INTO inventory_log (ingredient_id, type, quantity, cost, note, created_at, user_id)
                                  VALUES (@IngredientId, @Type, @Quantity, @Cost, @Note, GETDATE(), @UserId)";
                using (SqlCommand cmdLog = new SqlCommand(sqlLog, conn, tran))
                {
                    cmdLog.Parameters.AddWithValue("@IngredientId", maNL);
                    cmdLog.Parameters.AddWithValue("@Type", loai);
                    cmdLog.Parameters.AddWithValue("@Quantity", soLuong);
                    cmdLog.Parameters.AddWithValue("@Cost", chiPhi);

                    if (ghiChu == "")
                    {
                        cmdLog.Parameters.AddWithValue("@Note", DBNull.Value);
                    }
                    else
                    {
                        cmdLog.Parameters.AddWithValue("@Note", ghiChu);
                    }

                    if (PhienDangNhap.UserId > 0)
                    {
                        cmdLog.Parameters.AddWithValue("@UserId", PhienDangNhap.UserId);
                    }
                    else
                    {
                        cmdLog.Parameters.AddWithValue("@UserId", DBNull.Value);
                    }

                    cmdLog.ExecuteNonQuery();
                }

                tran.Commit();

                if (loai == "import")
                {
                    MessageBox.Show("Nhập kho thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Xuất kho thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                txtSoLuongNX.Clear();
                txtChiPhiNhap.Text = "0";
                txtGhiChuNX.Clear();
                LoadNguyenLieu();
                CapNhatTonKhoTheoMa(maNL);
            }
            catch (Exception ex)
            {
                if (tran != null)
                {
                    try
                    {
                        tran.Rollback();
                    }
                    catch (Exception)
                    {
                    }
                }
                MessageBox.Show("Lỗi thực hiện nhập/xuất kho: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                conn.Close();
                conn.Dispose();
            }
        }

        private void btnLichSuKho_Click(object sender, EventArgs e)
        {
            frmWarehouseHistory f = new frmWarehouseHistory();
            f.ShowDialog();
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            if (SessionManager.LayCaDangMo() > 0)
            {
                frmChotCa fChotCa = new frmChotCa();
                if (fChotCa.ShowDialog() != DialogResult.OK)
                {
                    return;
                }
            }
            else
            {
                PhienDangNhap.DangXuat();
            }

            this.Close();
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
