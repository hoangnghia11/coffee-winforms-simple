using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CoffeeShopWinForms
{
    public partial class frmPosDashboard : Form
    {
        public frmPosDashboard()
        {
            InitializeComponent();
        }

        private void frmPosDashboard_Load(object sender, EventArgs e)
        {
            lblHoTen.Text = "Họ tên: " + PhienDangNhap.FullName;
            lblVaiTro.Text = "Vai trò: " + ChuyenTenVaiTro(PhienDangNhap.Role);
            LoadThongKeHomNay();
            LoadCanhBaoKho();
        }

        private string ChuyenTenVaiTro(string role)
        {
            if (role == "admin")
            {
                return "Quản trị viên";
            }
            if (role == "wh-staff")
            {
                return "Thủ kho";
            }
            return "Nhân viên bán hàng";
        }

        private void LoadThongKeHomNay()
        {
            int sessionId = SessionManager.LayCaDangMo();
            if (sessionId > 0)
            {
                lblCaHienTai.Text = "Ca hiện tại: Đang mở ca #" + sessionId;
            }
            else
            {
                lblCaHienTai.Text = "Ca hiện tại: Chưa có ca nào đang mở";
            }

            try
            {
                string sql = @"SELECT COUNT(*) AS SoDon, ISNULL(SUM(final_amount), 0) AS DoanhThu
                               FROM orders
                               WHERE CAST(order_date AS DATE) = CAST(GETDATE() AS DATE)
                                 AND status = N'paid'";
                if (PhienDangNhap.Role != "admin")
                {
                    sql = sql + " AND user_id = @UserId";
                }

                using (SqlConnection conn = new SqlConnection(DbConnection.ConnStr))
                {
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        if (PhienDangNhap.Role != "admin")
                        {
                            cmd.Parameters.AddWithValue("@UserId", PhienDangNhap.UserId);
                        }

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);

                            int soDon = 0;
                            decimal doanhThu = 0;
                            if (dt.Rows.Count > 0)
                            {
                                soDon = Convert.ToInt32(dt.Rows[0]["SoDon"]);
                                doanhThu = Convert.ToDecimal(dt.Rows[0]["DoanhThu"]);
                            }

                            lblDonHomNay.Text = "Đơn hôm nay: " + soDon + " đơn";
                            lblDoanhThuHomNay.Text = "Doanh thu hôm nay: " + doanhThu.ToString("#,##0") + " đ";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải thống kê hôm nay: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadCanhBaoKho()
        {
            try
            {
                string sql = @"SELECT name AS [Nguyên liệu],
                                      quantity AS [Tồn kho],
                                      min_quantity AS [Mức tối thiểu],
                                      unit AS [Đơn vị]
                               FROM ingredients
                               WHERE quantity <= min_quantity
                               ORDER BY quantity ASC";

                using (SqlConnection conn = new SqlConnection(DbConnection.ConnStr))
                {
                    using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvSapHetHang.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải cảnh báo nguyên liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBanHang_Click(object sender, EventArgs e)
        {
            frmPosMenu f = new frmPosMenu();
            f.ShowDialog();
            LoadThongKeHomNay();
            LoadCanhBaoKho();
        }

        private void btnLichSuDon_Click(object sender, EventArgs e)
        {
            frmPosHistory f = new frmPosHistory();
            f.ShowDialog();
            LoadThongKeHomNay();
            LoadCanhBaoKho();
        }

        private void btnCaLamViec_Click(object sender, EventArgs e)
        {
            frmShift f = new frmShift();
            f.ShowDialog();
            LoadThongKeHomNay();
            LoadCanhBaoKho();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LoadThongKeHomNay();
            LoadCanhBaoKho();
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            PhienDangNhap.DangXuat();
            this.Close();
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
