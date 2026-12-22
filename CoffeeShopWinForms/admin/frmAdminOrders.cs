using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CoffeeShopWinForms
{
    public partial class frmAdminOrders : Form
    {
        public frmAdminOrders()
        {
            InitializeComponent();
            dgvDonHang.AutoGenerateColumns = false;
        }

        private void frmAdminOrders_Load(object sender, EventArgs e)
        {
            dtpTuNgay.Value = DateTime.Today.AddDays(-30);
            dtpDenNgay.Value = DateTime.Today;
            cboTrangThai.SelectedIndex = 0;
            LoadDonHang();
        }

        private void LoadDonHang()
        {
            DateTime tuNgay = dtpTuNgay.Value.Date;
            DateTime denNgay = dtpDenNgay.Value.Date;
            if (tuNgay > denNgay)
            {
                MessageBox.Show("Từ ngày không được lớn hơn đến ngày!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string trangThai = cboTrangThai.Text;
                string sql = @"SELECT O.id AS [Mã ĐH],
                                      O.order_date AS [Ngày tạo],
                                      U.fullname AS [Thu ngân],
                                      O.total_price AS [Tạm tính],
                                      O.voucher_code AS [Mã giảm giá],
                                      O.discount_percent AS [Giảm (%)],
                                      O.final_amount AS [Thành tiền],
                                      O.payment_method AS [Thanh toán],
                                      O.status AS [Trạng thái]
                               FROM orders O
                               INNER JOIN users U ON O.user_id = U.id
                               WHERE O.order_date >= @TuNgay AND O.order_date < @DenNgay";

                if (trangThai != "Tất cả" && trangThai != "")
                {
                    sql = sql + " AND O.status = @Status";
                }
                sql = sql + " ORDER BY O.id DESC";

                using (SqlConnection conn = new SqlConnection(DbConnection.ConnStr))
                {
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@TuNgay", tuNgay);
                        cmd.Parameters.AddWithValue("@DenNgay", denNgay.AddDays(1));
                        if (trangThai != "Tất cả" && trangThai != "")
                        {
                            cmd.Parameters.AddWithValue("@Status", trangThai);
                        }

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);
                            dgvDonHang.DataSource = dt;

                            int tongDon = dt.Rows.Count;
                            int soDonPaid = 0;
                            decimal tongDoanhThu = 0;
                            foreach (DataRow row in dt.Rows)
                            {
                                string st = "";
                                if (row["Trạng thái"] != null && row["Trạng thái"] != DBNull.Value)
                                {
                                    st = row["Trạng thái"].ToString();
                                }
                                if (st == "paid")
                                {
                                    soDonPaid = soDonPaid + 1;
                                    if (row["Thành tiền"] != null && row["Thành tiền"] != DBNull.Value)
                                    {
                                        tongDoanhThu = tongDoanhThu + Convert.ToDecimal(row["Thành tiền"]);
                                    }
                                }
                            }

                            lblThongKe.Text = "Tổng số đơn: " + tongDon + " (paid: " + soDonPaid + ") | Doanh thu: " + tongDoanhThu.ToString("#,##0") + " đ";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách đơn hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            LoadDonHang();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            dtpTuNgay.Value = DateTime.Today.AddDays(-30);
            dtpDenNgay.Value = DateTime.Today;
            cboTrangThai.SelectedIndex = 0;
            LoadDonHang();
        }

        private void btnXemChiTiet_Click(object sender, EventArgs e)
        {
            if (dgvDonHang.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn đơn hàng cần xem!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int orderId = 0;
            if (dgvDonHang.CurrentRow.Cells["colMaDH"].Value != null)
            {
                int.TryParse(dgvDonHang.CurrentRow.Cells["colMaDH"].Value.ToString(), out orderId);
            }
            if (orderId <= 0)
            {
                return;
            }

            frmOrderDetail f = new frmOrderDetail(orderId);
            f.ShowDialog();
        }

        private void btnHuyDon_Click(object sender, EventArgs e)
        {
            if (dgvDonHang.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn đơn hàng cần hủy!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int orderId = 0;
            if (dgvDonHang.CurrentRow.Cells["colMaDH"].Value != null)
            {
                int.TryParse(dgvDonHang.CurrentRow.Cells["colMaDH"].Value.ToString(), out orderId);
            }
            if (orderId <= 0)
            {
                return;
            }

            string trangThai = "";
            if (dgvDonHang.CurrentRow.Cells["colTrangThai"].Value != null)
            {
                trangThai = dgvDonHang.CurrentRow.Cells["colTrangThai"].Value.ToString();
            }
            if (trangThai != "paid")
            {
                MessageBox.Show("Chỉ có thể hủy đơn hàng đang ở trạng thái 'paid'!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn hủy đơn #" + orderId + " và hoàn lại nguyên liệu về kho?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            SqlConnection conn = new SqlConnection(DbConnection.ConnStr);
            SqlTransaction tran = null;

            try
            {
                conn.Open();
                tran = conn.BeginTransaction();

                string updateOrderSql = "UPDATE orders SET status = N'cancelled' WHERE id = @OrderId AND status = N'paid'";
                int affected = 0;
                using (SqlCommand cmdOrder = new SqlCommand(updateOrderSql, conn, tran))
                {
                    cmdOrder.Parameters.AddWithValue("@OrderId", orderId);
                    affected = cmdOrder.ExecuteNonQuery();
                }

                if (affected == 0)
                {
                    tran.Rollback();
                    MessageBox.Show("Đơn hàng không ở trạng thái 'paid' hoặc đã được hủy trước đó!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    LoadDonHang();
                    return;
                }

                string hoanKhoSql = @"UPDATE I
                                      SET I.quantity = I.quantity + T.tong_hoan,
                                          I.last_updated = GETDATE()
                                      FROM ingredients I
                                      INNER JOIN (
                                          SELECT R.ingredient_id, SUM(OI.quantity * R.quantity_required) AS tong_hoan
                                          FROM order_items OI
                                          INNER JOIN recipes R ON OI.product_id = R.product_id
                                          WHERE OI.order_id = @OrderId
                                          GROUP BY R.ingredient_id
                                      ) T ON I.id = T.ingredient_id";
                using (SqlCommand cmdKho = new SqlCommand(hoanKhoSql, conn, tran))
                {
                    cmdKho.Parameters.AddWithValue("@OrderId", orderId);
                    cmdKho.ExecuteNonQuery();
                }

                tran.Commit();
                MessageBox.Show("Đã hủy đơn #" + orderId + " và hoàn kho thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDonHang();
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
                MessageBox.Show("Lỗi hủy đơn hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                conn.Close();
                conn.Dispose();
            }
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
