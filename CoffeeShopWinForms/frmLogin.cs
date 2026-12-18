using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CoffeeShopWinForms
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            string username = txtTenDangNhap.Text.Trim();
            string password = txtMatKhau.Text;

            if (username == "" || password == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                if (username == "")
                {
                    txtTenDangNhap.Focus();
                }
                else
                {
                    txtMatKhau.Focus();
                }
                return;
            }

            try
            {
                string sql = @"SELECT id, fullname, username, role
                               FROM users
                               WHERE username = @Username AND password = @Password AND status = 1";

                using (SqlConnection conn = new SqlConnection(DbConnection.ConnStr))
                {
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Username", username);
                        cmd.Parameters.AddWithValue("@Password", password);

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);

                            if (dt.Rows.Count == 0)
                            {
                                MessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng (hoặc tài khoản đã bị khóa)!", "Đăng nhập thất bại", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                txtMatKhau.Clear();
                                txtMatKhau.Focus();
                                return;
                            }

                            DataRow row = dt.Rows[0];
                            PhienDangNhap.UserId = Convert.ToInt32(row["id"]);
                            PhienDangNhap.FullName = row["fullname"].ToString();
                            PhienDangNhap.Username = row["username"].ToString();
                            PhienDangNhap.Role = row["role"].ToString();
                        }
                    }
                }

                SessionManager.LayCaDangMo();

                this.Hide();
                if (PhienDangNhap.Role == "admin")
                {
                    frmIndex f = new frmIndex();
                    f.ShowDialog();
                }
                else if (PhienDangNhap.Role == "wh-staff")
                {
                    frmWarehouse f = new frmWarehouse();
                    f.ShowDialog();
                }
                else
                {
                    frmPosDashboard f = new frmPosDashboard();
                    f.ShowDialog();
                }

                if (PhienDangNhap.UserId == 0)
                {
                    txtMatKhau.Clear();
                    this.Show();
                    txtTenDangNhap.Focus();
                }
                else
                {
                    Application.Exit();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối cơ sở dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
