using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CoffeeShopWinForms
{
    public partial class frmPosMenu : Form
    {
        private DataTable dtGioHang;
        private DataTable dtThucDon;
        private DataTable dtNguyenLieu;
        private DataTable dtCongThuc;
        private string maGiamGiaDangDung = "";
        private decimal phanTramGiam = 0;
        private decimal tamTinh = 0;
        private decimal tongTien = 0;
        private bool dangTaiDanhMuc = false;

        public frmPosMenu()
        {
            InitializeComponent();
            dgvThucDon.AutoGenerateColumns = false;
            dgvGioHang.AutoGenerateColumns = false;
        }

        private void frmPosMenu_Load(object sender, EventArgs e)
        {
            if (SessionManager.LayCaDangMo() <= 0)
            {
                frmMoCa fMoCa = new frmMoCa();
                if (fMoCa.ShowDialog() != DialogResult.OK)
                {
                    this.Close();
                    return;
                }
            }

            lblThuNgan.Text = "Thu ngân: " + PhienDangNhap.FullName + " | Ca #" + PhienDangNhap.SessionId;
            cboThanhToan.SelectedIndex = 0;
            KhoiTaoGioHang();
            LoadDanhMuc();
            LoadThucDon();
            TinhTongTien();
        }

        private void KhoiTaoGioHang()
        {
            dtGioHang = new DataTable();
            dtGioHang.Columns.Add("MaMon", typeof(int));
            dtGioHang.Columns.Add("TenMon", typeof(string));
            dtGioHang.Columns.Add("DonGia", typeof(decimal));
            dtGioHang.Columns.Add("SoLuong", typeof(int));
            dtGioHang.Columns.Add("ThanhTien", typeof(decimal));
            dtGioHang.Columns.Add("GhiChu", typeof(string));

            dgvGioHang.DataSource = dtGioHang;
        }

        private void LoadDanhMuc()
        {
            try
            {
                dangTaiDanhMuc = true;
                using (SqlConnection conn = new SqlConnection(DbConnection.ConnStr))
                {
                    string sql = "SELECT id, name FROM categories ORDER BY id";
                    using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        DataRow tatCa = dt.NewRow();
                        tatCa["id"] = 0;
                        tatCa["name"] = "Tất cả";
                        dt.Rows.InsertAt(tatCa, 0);

                        cboDanhMuc.DataSource = dt;
                        cboDanhMuc.DisplayMember = "name";
                        cboDanhMuc.ValueMember = "id";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh mục: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                dangTaiDanhMuc = false;
            }
        }

        private void LoadTonKhoVaCongThuc()
        {
            using (SqlConnection conn = new SqlConnection(DbConnection.ConnStr))
            {
                string sqlNguyenLieu = "SELECT id, quantity FROM ingredients";
                using (SqlDataAdapter daNL = new SqlDataAdapter(sqlNguyenLieu, conn))
                {
                    dtNguyenLieu = new DataTable();
                    daNL.Fill(dtNguyenLieu);
                }

                string sqlCongThuc = "SELECT product_id, ingredient_id, quantity_required FROM recipes";
                using (SqlDataAdapter daCT = new SqlDataAdapter(sqlCongThuc, conn))
                {
                    dtCongThuc = new DataTable();
                    daCT.Fill(dtCongThuc);
                }
            }
        }

        private decimal LayTonKhoConLai(int maNguyenLieu)
        {
            decimal tonKho = 0;
            if (dtNguyenLieu != null)
            {
                foreach (DataRow rowNL in dtNguyenLieu.Rows)
                {
                    if (Convert.ToInt32(rowNL["id"]) == maNguyenLieu)
                    {
                        tonKho = Convert.ToDecimal(rowNL["quantity"]);
                        break;
                    }
                }
            }

            // Trừ lượng nguyên liệu đang bị "giam" trong giỏ hàng (giống pos_main.js)
            if (dtCongThuc != null && dtGioHang != null)
            {
                foreach (DataRow rowGio in dtGioHang.Rows)
                {
                    int maMonGio = Convert.ToInt32(rowGio["MaMon"]);
                    int soLuongGio = Convert.ToInt32(rowGio["SoLuong"]);

                    foreach (DataRow rowCT in dtCongThuc.Rows)
                    {
                        if (Convert.ToInt32(rowCT["product_id"]) == maMonGio &&
                            Convert.ToInt32(rowCT["ingredient_id"]) == maNguyenLieu)
                        {
                            decimal dinhLuong = Convert.ToDecimal(rowCT["quantity_required"]);
                            tonKho = tonKho - (dinhLuong * soLuongGio);
                        }
                    }
                }
            }

            return tonKho;
        }

        private int TinhSoLuongKhaDung(int maMon)
        {
            if (dtCongThuc == null || dtNguyenLieu == null)
            {
                return -1;
            }

            bool coCongThuc = false;
            int toiDa = int.MaxValue;

            foreach (DataRow rowCT in dtCongThuc.Rows)
            {
                if (Convert.ToInt32(rowCT["product_id"]) == maMon)
                {
                    decimal dinhLuong = Convert.ToDecimal(rowCT["quantity_required"]);
                    if (dinhLuong <= 0)
                    {
                        continue;
                    }

                    coCongThuc = true;
                    int maNguyenLieu = Convert.ToInt32(rowCT["ingredient_id"]);
                    decimal tonConLai = LayTonKhoConLai(maNguyenLieu);
                    int lamDuoc = (int)Math.Floor(tonConLai / dinhLuong);
                    if (lamDuoc < toiDa)
                    {
                        toiDa = lamDuoc;
                    }
                }
            }

            if (!coCongThuc)
            {
                return -1;
            }

            if (toiDa < 0)
            {
                return 0;
            }

            return toiDa;
        }

        private void CapNhatSoLuongKhaDung()
        {
            if (dtThucDon == null)
            {
                return;
            }

            foreach (DataRow row in dtThucDon.Rows)
            {
                int maMon = Convert.ToInt32(row["Mã"]);
                int slKhaDung = TinhSoLuongKhaDung(maMon);

                if (slKhaDung < 0)
                {
                    row["SL Khả dụng"] = "∞";
                }
                else if (slKhaDung == 0)
                {
                    row["SL Khả dụng"] = "Hết NL";
                }
                else
                {
                    row["SL Khả dụng"] = slKhaDung.ToString();
                }
            }
        }

        private void LoadThucDon()
        {
            try
            {
                // Lấy danh mục và từ khóa để lọc danh sách món.
                int maDanhMuc = 0;
                if (cboDanhMuc.SelectedValue != null && !(cboDanhMuc.SelectedValue is DataRowView))
                {
                    int.TryParse(cboDanhMuc.SelectedValue.ToString(), out maDanhMuc);
                }

                string tuKhoa = txtTimMon.Text.Trim();
                // Mặc định chỉ tải món đang hoạt động; điều kiện lọc sẽ được thêm bên dưới nếu người dùng chọn danh mục hoặc nhập từ khóa.
                string sql = @"SELECT P.id AS [Mã],
                                      CAST(N'' AS NVARCHAR(20)) AS [SL Khả dụng],
                                      P.name AS [Tên món],
                                      C.name AS [Danh mục],
                                      P.price AS [Giá bán]
                               FROM products P
                               INNER JOIN categories C ON P.category_id = C.id
                               WHERE P.is_active = 1 AND P.status = 1";

                // Chỉ thêm điều kiện danh mục khi người dùng chọn một danh mục cụ thể.
                if (maDanhMuc > 0)
                {
                    sql = sql + " AND P.category_id = @CategoryId";
                }
                // Chỉ thêm điều kiện tên món khi người dùng có nhập từ khóa tìm kiếm.
                if (tuKhoa != "")
                {
                    sql = sql + " AND P.name LIKE @TenMon";
                }
                sql = sql + " ORDER BY P.id";

                LoadTonKhoVaCongThuc();

                using (SqlConnection conn = new SqlConnection(DbConnection.ConnStr))
                {
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        if (maDanhMuc > 0)
                        {
                            cmd.Parameters.AddWithValue("@CategoryId", maDanhMuc);
                        }
                        if (tuKhoa != "")
                        {
                            cmd.Parameters.AddWithValue("@TenMon", "%" + tuKhoa + "%");
                        }

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            dtThucDon = new DataTable();
                            da.Fill(dtThucDon);
                            CapNhatSoLuongKhaDung();
                            dgvThucDon.DataSource = dtThucDon;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải thực đơn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cboDanhMuc_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangTaiDanhMuc)
            {
                return;
            }
            LoadThucDon();
        }

        private void btnTimMon_Click(object sender, EventArgs e)
        {
            LoadThucDon();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtTimMon.Clear();
            dangTaiDanhMuc = true;
            if (cboDanhMuc.Items.Count > 0)
            {
                cboDanhMuc.SelectedIndex = 0;
            }
            dangTaiDanhMuc = false;
            LoadThucDon();
        }

        private void btnThemVaoGio_Click(object sender, EventArgs e)
        {
            if (dgvThucDon.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn món cần thêm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow selectedRow = dgvThucDon.CurrentRow;
            int maMon = Convert.ToInt32(selectedRow.Cells["colTdMa"].Value);
            string tenMon = selectedRow.Cells["colTdTenMon"].Value.ToString();
            decimal donGia = Convert.ToDecimal(selectedRow.Cells["colTdGiaBan"].Value);
            int soLuong = Convert.ToInt32(numSoLuong.Value);
            string ghiChu = txtGhiChu.Text.Trim();

            int slKhaDung = TinhSoLuongKhaDung(maMon);
            if (slKhaDung == 0)
            {
                MessageBox.Show("Món '" + tenMon + "' đã hết nguyên liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (slKhaDung > 0 && soLuong > slKhaDung)
            {
                MessageBox.Show("Không đủ nguyên liệu! Món '" + tenMon + "' chỉ còn làm được tối đa " + slKhaDung + " ly.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool daTonTai = false;
            foreach (DataRow row in dtGioHang.Rows)
            {
                int maMonTrongGio = Convert.ToInt32(row["MaMon"]);
                string ghiChuTrongGio = row["GhiChu"].ToString();
                if (maMonTrongGio == maMon && ghiChuTrongGio == ghiChu)
                {
                    int soLuongMoi = Convert.ToInt32(row["SoLuong"]) + soLuong;
                    row["SoLuong"] = soLuongMoi;
                    row["ThanhTien"] = donGia * soLuongMoi;
                    daTonTai = true;
                    break;
                }
            }

            if (!daTonTai)
            {
                dtGioHang.Rows.Add(maMon, tenMon, donGia, soLuong, donGia * soLuong, ghiChu);
            }

            numSoLuong.Value = 1;
            txtGhiChu.Clear();
            CapNhatSoLuongKhaDung();
            TinhTongTien();
        }

        private void btnXoaMon_Click(object sender, EventArgs e)
        {
            if (dgvGioHang.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn món cần xóa khỏi giỏ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataRowView rowView = dgvGioHang.CurrentRow.DataBoundItem as DataRowView;
            if (rowView != null)
            {
                dtGioHang.Rows.Remove(rowView.Row);
                CapNhatSoLuongKhaDung();
                TinhTongTien();
            }
        }

        private void btnXoaGio_Click(object sender, EventArgs e)
        {
            if (dtGioHang.Rows.Count == 0)
            {
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xóa toàn bộ giỏ hàng?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                dtGioHang.Rows.Clear();
                CapNhatSoLuongKhaDung();
                TinhTongTien();
            }
        }

        private void btnApDungMa_Click(object sender, EventArgs e)
        {
            string code = txtMaGiamGia.Text.Trim();
            if (code == "")
            {
                MessageBox.Show("Vui lòng nhập mã giảm giá!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(DbConnection.ConnStr))
                {
                    string sql = "SELECT code, discount_percent FROM vouchers WHERE code = @Code";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Code", code);
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);

                            if (dt.Rows.Count > 0)
                            {
                                maGiamGiaDangDung = dt.Rows[0]["code"].ToString();
                                phanTramGiam = Convert.ToDecimal(dt.Rows[0]["discount_percent"]);
                                TinhTongTien();
                                MessageBox.Show("Áp dụng mã " + maGiamGiaDangDung + " (giảm " + phanTramGiam.ToString("0") + "%) thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else
                            {
                                MessageBox.Show("Mã giảm giá không tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kiểm tra mã giảm giá: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBoMa_Click(object sender, EventArgs e)
        {
            maGiamGiaDangDung = "";
            phanTramGiam = 0;
            txtMaGiamGia.Clear();
            TinhTongTien();
        }

        private void cboThanhToan_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboThanhToan.Text == "Chuyển khoản")
            {
                txtKhachDua.Enabled = false;
                txtKhachDua.Clear();
                lblTienThua.Text = "0 đ";
            }
            else
            {
                txtKhachDua.Enabled = true;
                CapNhatTienThua();
            }
        }

        private void txtKhachDua_TextChanged(object sender, EventArgs e)
        {
            CapNhatTienThua();
        }

        private void TinhTongTien()
        {
            tamTinh = 0;
            if (dtGioHang != null)
            {
                foreach (DataRow row in dtGioHang.Rows)
                {
                    tamTinh = tamTinh + Convert.ToDecimal(row["ThanhTien"]);
                }
            }

            decimal tienGiam = Math.Round(tamTinh * phanTramGiam / 100m, 0);
            tongTien = tamTinh - tienGiam;

            lblTamTinh.Text = tamTinh.ToString("#,##0") + " đ";
            lblGiamGia.Text = tienGiam.ToString("#,##0") + " đ (" + phanTramGiam.ToString("0") + "%)";
            lblTongTien.Text = tongTien.ToString("#,##0") + " đ";

            CapNhatTienThua();
        }

        private void CapNhatTienThua()
        {
            if (cboThanhToan.Text == "Chuyển khoản")
            {
                lblTienThua.Text = "0 đ";
                return;
            }

            decimal khachDua = 0;
            if (decimal.TryParse(txtKhachDua.Text.Trim(), out khachDua) && khachDua >= tongTien)
            {
                decimal tienThua = khachDua - tongTien;
                lblTienThua.Text = tienThua.ToString("#,##0") + " đ";
            }
            else
            {
                lblTienThua.Text = "0 đ";
            }
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            int sessionId = SessionManager.LayCaDangMo();
            if (sessionId <= 0)
            {
                MessageBox.Show("Bạn chưa mở ca làm việc! Vui lòng mở ca trước khi thanh toán.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dtGioHang == null || dtGioHang.Rows.Count == 0)
            {
                MessageBox.Show("Giỏ hàng đang trống! Vui lòng thêm món trước khi thanh toán.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string phuongThuc = "cash";
            if (cboThanhToan.Text == "Chuyển khoản")
            {
                phuongThuc = "transfer";
            }
            else
            {
                decimal khachDua = 0;
                if (!decimal.TryParse(txtKhachDua.Text.Trim(), out khachDua) || khachDua < tongTien)
                {
                    MessageBox.Show("Số tiền khách đưa không hợp lệ hoặc nhỏ hơn tổng thanh toán!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtKhachDua.Focus();
                    return;
                }
            }

            SqlConnection conn = new SqlConnection(DbConnection.ConnStr);
            SqlTransaction tran = null;

            try
            {
                conn.Open();
                tran = conn.BeginTransaction();

                int orderId = 0;
                string insertOrderSql = @"INSERT INTO orders (user_id, order_date, total_price, payment_method, status, session_id, voucher_code, discount_percent, final_amount)
                                          OUTPUT INSERTED.id
                                          VALUES (@UserId, GETDATE(), @TotalPrice, @PaymentMethod, 'paid', @SessionId, @VoucherCode, @DiscountPercent, @FinalAmount)";

                using (SqlCommand cmdOrder = new SqlCommand(insertOrderSql, conn, tran))
                {
                    cmdOrder.Parameters.AddWithValue("@UserId", PhienDangNhap.UserId);
                    cmdOrder.Parameters.AddWithValue("@TotalPrice", tamTinh);
                    cmdOrder.Parameters.AddWithValue("@PaymentMethod", phuongThuc);

                    if (PhienDangNhap.SessionId > 0)
                    {
                        cmdOrder.Parameters.AddWithValue("@SessionId", PhienDangNhap.SessionId);
                    }
                    else
                    {
                        cmdOrder.Parameters.AddWithValue("@SessionId", DBNull.Value);
                    }

                    if (maGiamGiaDangDung == "")
                    {
                        cmdOrder.Parameters.AddWithValue("@VoucherCode", DBNull.Value);
                    }
                    else
                    {
                        cmdOrder.Parameters.AddWithValue("@VoucherCode", maGiamGiaDangDung);
                    }

                    cmdOrder.Parameters.AddWithValue("@DiscountPercent", phanTramGiam);
                    cmdOrder.Parameters.AddWithValue("@FinalAmount", tongTien);

                    orderId = Convert.ToInt32(cmdOrder.ExecuteScalar());
                }

                string insertItemSql = @"INSERT INTO order_items (order_id, product_id, quantity, note)
                                         VALUES (@OrderId, @ProductId, @Quantity, @Note)";

                string updateKhoSql = @"UPDATE I
                                        SET I.quantity = I.quantity - (R.quantity_required * @SoLuong),
                                            I.last_updated = GETDATE()
                                        FROM ingredients I
                                        INNER JOIN recipes R ON I.id = R.ingredient_id
                                        WHERE R.product_id = @ProductId";

                foreach (DataRow row in dtGioHang.Rows)
                {
                    int productId = Convert.ToInt32(row["MaMon"]);
                    int quantity = Convert.ToInt32(row["SoLuong"]);
                    string note = row["GhiChu"].ToString();

                    using (SqlCommand cmdItem = new SqlCommand(insertItemSql, conn, tran))
                    {
                        cmdItem.Parameters.AddWithValue("@OrderId", orderId);
                        cmdItem.Parameters.AddWithValue("@ProductId", productId);
                        cmdItem.Parameters.AddWithValue("@Quantity", quantity);
                        if (note == "")
                        {
                            cmdItem.Parameters.AddWithValue("@Note", DBNull.Value);
                        }
                        else
                        {
                            cmdItem.Parameters.AddWithValue("@Note", note);
                        }
                        cmdItem.ExecuteNonQuery();
                    }

                    using (SqlCommand cmdKho = new SqlCommand(updateKhoSql, conn, tran))
                    {
                        cmdKho.Parameters.AddWithValue("@ProductId", productId);
                        cmdKho.Parameters.AddWithValue("@SoLuong", quantity);
                        cmdKho.ExecuteNonQuery();
                    }
                }

                tran.Commit();

                MessageBox.Show("Thanh toán thành công!\nMã hóa đơn: #" + orderId + "\nTổng tiền: " + tongTien.ToString("#,##0") + " đ", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                frmOrderDetail f = new frmOrderDetail(orderId);
                f.ShowDialog();

                dtGioHang.Rows.Clear();
                maGiamGiaDangDung = "";
                phanTramGiam = 0;
                txtMaGiamGia.Clear();
                txtKhachDua.Clear();
                LoadThucDon();
                TinhTongTien();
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
                MessageBox.Show("Lỗi thanh toán: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                conn.Close();
                conn.Dispose();
            }
        }

        private void btnThoatCa_Click(object sender, EventArgs e)
        {
            if (dtGioHang != null && dtGioHang.Rows.Count > 0)
            {
                DialogResult warn = MessageBox.Show(
                    "Giỏ hàng hiện đang có món chưa thanh toán. Bạn vẫn muốn chốt ca và đăng xuất?",
                    "Cảnh báo",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);
                if (warn != DialogResult.Yes)
                {
                    return;
                }
            }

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

        private void dgvThucDon_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
