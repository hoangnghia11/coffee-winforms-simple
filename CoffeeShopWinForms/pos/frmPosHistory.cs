using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CoffeeShopWinForms
{
    public partial class frmPosHistory : Form
    {
        public frmPosHistory()
        {
            InitializeComponent();
            dgvDonHang.AutoGenerateColumns = false;
        }

        private void frmPosHistory_Load(object sender, EventArgs e)
        {
            dtpTuNgay.Value = DateTime.Today.AddDays(-30);
            dtpDenNgay.Value = DateTime.Today;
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
                string sql = @"SELECT O.id AS [Mã đơn],
                                      O.order_date AS [Ngày tạo],
                                      U.fullname AS [Thu ngân],
                                      O.total_price AS [Tạm tính],
                                      O.discount_percent AS [Giảm (%)],
                                      O.final_amount AS [Thực thu],
                                      O.payment_method AS [Thanh toán],
                                      O.status AS [Trạng thái]
                               FROM orders O
                               INNER JOIN users U ON O.user_id = U.id
                               WHERE CAST(O.order_date AS DATE) BETWEEN @TuNgay AND @DenNgay";

                if (PhienDangNhap.Role != "admin")
                {
                    sql = sql + " AND O.user_id = @UserId";
                }
                sql = sql + " ORDER BY O.id DESC";

                using (SqlConnection conn = new SqlConnection(DbConnection.ConnStr))
                {
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@TuNgay", tuNgay);
                        cmd.Parameters.AddWithValue("@DenNgay", denNgay);
                        if (PhienDangNhap.Role != "admin")
                        {
                            cmd.Parameters.AddWithValue("@UserId", PhienDangNhap.UserId);
                        }

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);
                            dgvDonHang.DataSource = dt;

                            int tongSoDon = dt.Rows.Count;
                            decimal tongDoanhThu = 0;
                            foreach (DataRow row in dt.Rows)
                            {
                                string trangThai = row["Trạng thái"].ToString();
                                if (trangThai == "paid")
                                {
                                    tongDoanhThu = tongDoanhThu + Convert.ToDecimal(row["Thực thu"]);
                                }
                            }

                            lblTongKet.Text = "Tổng số đơn: " + tongSoDon + " | Doanh thu (đã thanh toán): " + tongDoanhThu.ToString("#,##0") + " đ";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải lịch sử đơn hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            LoadDonHang();
        }

        private void btnXemChiTiet_Click(object sender, EventArgs e)
        {
            if (dgvDonHang.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn một đơn hàng để xem chi tiết!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int orderId = Convert.ToInt32(dgvDonHang.CurrentRow.Cells["colMaDon"].Value);
            frmOrderDetail f = new frmOrderDetail(orderId);
            f.ShowDialog();
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
