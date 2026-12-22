using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CoffeeShopWinForms
{
    public partial class frmChotCa : Form
    {
        public frmChotCa()
        {
            InitializeComponent();
        }

        private void frmChotCa_Load(object sender, EventArgs e)
        {
            LoadThongTinCaHienTai();
            txtTienCuoiCa.Focus();
        }

        private void LoadThongTinCaHienTai()
        {
            int sessionId = SessionManager.LayCaDangMo();
            if (sessionId <= 0)
            {
                PhienDangNhap.DangXuat();
                this.DialogResult = DialogResult.OK;
                this.Close();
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

                                lblThongTinCa.Text = "Ca #" + sessionId + " - " + nhanVien + " (Bắt đầu: " + batDau.ToString("dd/MM/yyyy HH:mm") + ")";
                                lblSoTienDauCa.Text = "Tiền đầu ca: " + tienDauCa.ToString("#,##0") + " đ";
                                lblDoanhThuCa.Text = "Doanh thu ca: " + doanhThu.ToString("#,##0") + " đ";
                                lblTienDuKien.Text = "Tiền dự kiến trong két: " + tienDuKien.ToString("#,##0") + " đ";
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

        private void btnChotCa_Click(object sender, EventArgs e)
        {
            decimal tienCuoiCa = 0;
            if (!decimal.TryParse(txtTienCuoiCa.Text.Trim(), out tienCuoiCa) || tienCuoiCa < 0)
            {
                MessageBox.Show("Vui lòng nhập số tiền mặt thực tế trong két hợp lệ (>= 0)!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTienCuoiCa.Focus();
                return;
            }

            DialogResult ans = MessageBox.Show(
                "Xác nhận chốt ca và đăng xuất khỏi hệ thống?",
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
                PhienDangNhap.DangXuat();
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show(thongBao, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
