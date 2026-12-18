using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CoffeeShopWinForms
{
    public partial class frmShift : Form
    {
        public frmShift()
        {
            InitializeComponent();
        }

        private void frmShift_Load(object sender, EventArgs e)
        {
            LoadThongTinCaHienTai();
            LoadLichSuCa();
        }

        private void LoadThongTinCaHienTai()
        {
            int sessionId = SessionManager.LayCaDangMo();
            if (sessionId <= 0)
            {
                lblTrangThaiCa.Text = "Trạng thái: Chưa có ca làm việc nào đang mở.";
                lblSoTienDauCa.Text = "Tiền đầu ca: 0 đ";
                lblDoanhThuTrongCa.Text = "Doanh thu ca: 0 đ";
                lblTienDuKien.Text = "Tiền dự kiến trong két: 0 đ";
                btnChotCa.Enabled = false;
                return;
            }

            try
            {
                string sql = @"SELECT WS.id, WS.start_cash, WS.start_time, U.fullname
                               FROM work_sessions WS
                               INNER JOIN users U ON WS.user_id = U.id
                               WHERE WS.id = @Id";

                using (SqlConnection conn = new SqlConnection(DbConnection.ConnStr))
                {
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", sessionId);
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);

                            if (dt.Rows.Count > 0)
                            {
                                DataRow row = dt.Rows[0];
                                decimal tienDauCa = Convert.ToDecimal(row["start_cash"]);
                                DateTime batDau = Convert.ToDateTime(row["start_time"]);
                                string nhanVien = row["fullname"].ToString();
                                decimal doanhThu = SessionManager.TinhDoanhThuCa(sessionId);
                                decimal tienDuKien = tienDauCa + doanhThu;

                                lblTrangThaiCa.Text = "Đang mở ca #" + sessionId + " (" + nhanVien + " - " + batDau.ToString("dd/MM HH:mm") + ")";
                                lblSoTienDauCa.Text = "Tiền đầu ca: " + tienDauCa.ToString("#,##0") + " đ";
                                lblDoanhThuTrongCa.Text = "Doanh thu ca: " + doanhThu.ToString("#,##0") + " đ";
                                lblTienDuKien.Text = "Tiền dự kiến trong két: " + tienDuKien.ToString("#,##0") + " đ";
                                btnChotCa.Enabled = true;
                            }
                            else
                            {
                                btnChotCa.Enabled = false;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải thông tin ca hiện tại: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadLichSuCa()
        {
            try
            {
                string sql = @"SELECT TOP 20 WS.id AS [Mã ca],
                                      U.fullname AS [Nhân viên],
                                      WS.start_time AS [Bắt đầu],
                                      WS.end_time AS [Kết thúc],
                                      WS.start_cash AS [Đầu ca],
                                      WS.total_sales AS [Doanh thu],
                                      WS.end_cash AS [Cuối ca],
                                      WS.status AS [Trạng thái],
                                      WS.note AS [Ghi chú]
                               FROM work_sessions WS
                               INNER JOIN users U ON WS.user_id = U.id
                               ORDER BY WS.id DESC";

                using (SqlConnection conn = new SqlConnection(DbConnection.ConnStr))
                {
                    using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvLichSuCa.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải lịch sử ca làm việc: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnMoCa_Click(object sender, EventArgs e)
        {
            decimal tienDauCa = 0;
            if (!decimal.TryParse(txtTienDauCa.Text.Trim(), out tienDauCa) || tienDauCa < 0)
            {
                MessageBox.Show("Vui lòng nhập số tiền mặt đầu ca hợp lệ (>= 0)!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTienDauCa.Focus();
                return;
            }

            if (PhienDangNhap.SessionId > 0)
            {
                DialogResult ans = MessageBox.Show(
                    "Đang có ca #" + PhienDangNhap.SessionId + " mở. Nếu mở ca mới, hệ thống sẽ tự động chốt ca cũ. Bạn có muốn tiếp tục?",
                    "Xác nhận mở ca mới",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);
                if (ans != DialogResult.Yes)
                {
                    return;
                }
            }

            string thongBao = "";
            if (SessionManager.MoCa(tienDauCa, out thongBao))
            {
                MessageBox.Show(thongBao, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtTienDauCa.Clear();
                LoadThongTinCaHienTai();
                LoadLichSuCa();
            }
            else
            {
                MessageBox.Show(thongBao, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnChotCa_Click(object sender, EventArgs e)
        {
            decimal tienCuoiCa = 0;
            if (!decimal.TryParse(txtTienCuoiCa.Text.Trim(), out tienCuoiCa) || tienCuoiCa < 0)
            {
                MessageBox.Show("Vui lòng nhập số tiền thực tế cuối ca hợp lệ (>= 0)!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTienCuoiCa.Focus();
                return;
            }

            DialogResult ans = MessageBox.Show(
                "Bạn có chắc chắn muốn chốt ca làm việc hiện tại?",
                "Xác nhận chốt ca",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (ans != DialogResult.Yes)
            {
                return;
            }

            string thongBao = "";
            if (SessionManager.ChotCa(tienCuoiCa, txtGhiChuCa.Text, out thongBao))
            {
                MessageBox.Show(thongBao, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtTienCuoiCa.Clear();
                txtGhiChuCa.Clear();
                LoadThongTinCaHienTai();
                LoadLichSuCa();
            }
            else
            {
                MessageBox.Show(thongBao, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LoadThongTinCaHienTai();
            LoadLichSuCa();
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
