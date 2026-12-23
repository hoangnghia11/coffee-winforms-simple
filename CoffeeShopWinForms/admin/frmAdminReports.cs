using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CoffeeShopWinForms
{
    public partial class frmAdminReports : Form
    {
        public frmAdminReports()
        {
            InitializeComponent();
            dgvThongKeMon.AutoGenerateColumns = false;
        }

        private void frmAdminReports_Load(object sender, EventArgs e)
        {
            dtpTuNgay.Value = DateTime.Today.AddDays(-30);
            dtpDenNgay.Value = DateTime.Today;
            LoadBaoCao();
        }

        private void LoadBaoCao()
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
                using (SqlConnection conn = new SqlConnection(DbConnection.ConnStr))
                {
                    conn.Open();

                    string sqlTongQuan = @"SELECT
                                               ISNULL(SUM(CASE WHEN status = N'paid' THEN 1 ELSE 0 END), 0) AS TongDon,
                                               ISNULL(SUM(CASE WHEN status = N'cancelled' THEN 1 ELSE 0 END), 0) AS DonHuy,
                                               ISNULL(SUM(CASE WHEN status = N'paid' THEN final_amount ELSE 0 END), 0) AS TongDoanhThu,
                                               ISNULL(SUM(CASE WHEN status = N'paid' AND payment_method = N'cash' THEN final_amount ELSE 0 END), 0) AS TienMat,
                                               ISNULL(SUM(CASE WHEN status = N'paid' AND payment_method = N'transfer' THEN final_amount ELSE 0 END), 0) AS ChuyenKhoan
                                           FROM orders
                                           WHERE CAST(order_date AS DATE) BETWEEN @TuNgay AND @DenNgay";

                    using (SqlCommand cmdTong = new SqlCommand(sqlTongQuan, conn))
                    {
                        cmdTong.Parameters.AddWithValue("@TuNgay", tuNgay);
                        cmdTong.Parameters.AddWithValue("@DenNgay", denNgay);

                        using (SqlDataAdapter daTong = new SqlDataAdapter(cmdTong))
                        {
                            DataTable dtTong = new DataTable();
                            daTong.Fill(dtTong);

                            if (dtTong.Rows.Count > 0)
                            {
                                DataRow row = dtTong.Rows[0];
                                int tongDon = Convert.ToInt32(row["TongDon"]);
                                int donHuy = Convert.ToInt32(row["DonHuy"]);
                                decimal tongDoanhThu = Convert.ToDecimal(row["TongDoanhThu"]);
                                decimal tienMat = Convert.ToDecimal(row["TienMat"]);
                                decimal chuyenKhoan = Convert.ToDecimal(row["ChuyenKhoan"]);

                                lblTongDon.Text = "Đơn thành công: " + tongDon;
                                lblDonHuy.Text = "Đơn đã hủy: " + donHuy;
                                lblTongDoanhThu.Text = "Tổng doanh thu: " + tongDoanhThu.ToString("#,##0") + " đ";
                                lblTienMat.Text = "Tiền mặt: " + tienMat.ToString("#,##0") + " đ";
                                lblChuyenKhoan.Text = "Chuyển khoản: " + chuyenKhoan.ToString("#,##0") + " đ";
                            }
                        }
                    }

                    string sqlChiTiet = @"SELECT P.name AS [Tên món],
                                                 SUM(OI.quantity) AS [Số lượng bán],
                                                 SUM(OI.quantity * P.price) AS [Doanh thu món]
                                          FROM order_items OI
                                          INNER JOIN orders O ON OI.order_id = O.id
                                          INNER JOIN products P ON OI.product_id = P.id
                                          WHERE O.status = N'paid'
                                            AND CAST(O.order_date AS DATE) BETWEEN @TuNgay AND @DenNgay
                                          GROUP BY P.name
                                          ORDER BY SUM(OI.quantity) DESC";

                    using (SqlCommand cmdMon = new SqlCommand(sqlChiTiet, conn))
                    {
                        cmdMon.Parameters.AddWithValue("@TuNgay", tuNgay);
                        cmdMon.Parameters.AddWithValue("@DenNgay", denNgay);

                        using (SqlDataAdapter daMon = new SqlDataAdapter(cmdMon))
                        {
                            DataTable dtMon = new DataTable();
                            daMon.Fill(dtMon);
                            dgvThongKeMon.DataSource = dtMon;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải báo cáo thống kê: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            LoadBaoCao();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            dtpTuNgay.Value = DateTime.Today.AddDays(-30);
            dtpDenNgay.Value = DateTime.Today;
            LoadBaoCao();
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
