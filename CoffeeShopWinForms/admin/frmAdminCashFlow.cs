using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CoffeeShopWinForms
{
    public partial class frmAdminCashFlow : Form
    {
        public frmAdminCashFlow()
        {
            InitializeComponent();
            dgvTienCa.AutoGenerateColumns = false;
        }

        private void frmAdminCashFlow_Load(object sender, EventArgs e)
        {
            dtpTuNgay.Value = DateTime.Today.AddDays(-30);
            dtpDenNgay.Value = DateTime.Today;
            LoadTienCa();
        }

        private void LoadTienCa()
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
                string sql = @"SELECT WS.id AS [Mã ca],
                                      U.fullname AS [Nhân viên],
                                      WS.start_time AS [Bắt đầu],
                                      WS.end_time AS [Kết thúc],
                                      WS.start_cash AS [Đầu ca],
                                      WS.total_sales AS [Doanh thu],
                                      (WS.start_cash + WS.total_sales) AS [Dự kiến],
                                      WS.end_cash AS [Thực tế],
                                      (WS.end_cash - (WS.start_cash + WS.total_sales)) AS [Chênh lệch],
                                      WS.status AS [Trạng thái],
                                      WS.note AS [Ghi chú]
                               FROM work_sessions WS
                               INNER JOIN users U ON WS.user_id = U.id
                               WHERE CAST(WS.start_time AS DATE) BETWEEN @TuNgay AND @DenNgay
                               ORDER BY WS.id DESC";

                using (SqlConnection conn = new SqlConnection(DbConnection.ConnStr))
                {
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@TuNgay", tuNgay);
                        cmd.Parameters.AddWithValue("@DenNgay", denNgay);

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);
                            dgvTienCa.DataSource = dt;

                            int tongCa = dt.Rows.Count;
                            decimal tongDoanhThu = 0;
                            decimal tongChenhLech = 0;

                            foreach (DataRow row in dt.Rows)
                            {
                                if (row["Doanh thu"] != DBNull.Value)
                                {
                                    tongDoanhThu = tongDoanhThu + Convert.ToDecimal(row["Doanh thu"]);
                                }
                                if (row["Chênh lệch"] != DBNull.Value)
                                {
                                    tongChenhLech = tongChenhLech + Convert.ToDecimal(row["Chênh lệch"]);
                                }
                            }

                            lblTongCa.Text = "Tổng số ca: " + tongCa;
                            lblTongDoanhThu.Text = "Tổng doanh thu ca: " + tongDoanhThu.ToString("#,##0") + " đ";
                            lblTongChenhLech.Text = "Tổng chênh lệch: " + tongChenhLech.ToString("#,##0") + " đ";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu tiền ca: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLoc_Click(object sender, EventArgs e)
        {
            LoadTienCa();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            dtpTuNgay.Value = DateTime.Today.AddDays(-30);
            dtpDenNgay.Value = DateTime.Today;
            LoadTienCa();
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
