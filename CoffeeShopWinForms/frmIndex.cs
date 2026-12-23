using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CoffeeShopWinForms
{
    public partial class frmIndex : Form
    {
        public frmIndex()
        {
            InitializeComponent();
        }

        private void frmIndex_Load(object sender, EventArgs e)
        {
            lblXinChao.Text = "Xin chào: " + PhienDangNhap.FullName + " (" + PhienDangNhap.Username + ")";
            CapNhatTrangThaiCa();
        }

        private void CapNhatTrangThaiCa()
        {
            int sessionId = SessionManager.LayCaDangMo();
            if (sessionId > 0)
            {
                decimal doanhThu = SessionManager.TinhDoanhThuCa(sessionId);
                lblTrangThaiCa.Text = "Trạng thái ca: Đang mở ca #" + sessionId + " | Doanh thu ca: " + doanhThu.ToString("#,##0") + " đ";
            }
            else
            {
                lblTrangThaiCa.Text = "Trạng thái ca: Chưa mở ca (mở tự động khi vào bán hàng).";
            }
        }

        private void btnVaoPos_Click(object sender, EventArgs e)
        {
            frmPosDashboard f = new frmPosDashboard();
            f.ShowDialog();
            if (PhienDangNhap.UserId == 0)
            {
                this.Close();
                return;
            }
            CapNhatTrangThaiCa();
        }

        private void btnVaoKho_Click(object sender, EventArgs e)
        {
            frmWarehouse f = new frmWarehouse();
            f.ShowDialog();
            if (PhienDangNhap.UserId == 0)
            {
                this.Close();
                return;
            }
            CapNhatTrangThaiCa();
        }

        private void btnVaoAdmin_Click(object sender, EventArgs e)
        {
            frmAdminIndex f = new frmAdminIndex();
            f.ShowDialog();
            if (PhienDangNhap.UserId == 0)
            {
                this.Close();
                return;
            }
            CapNhatTrangThaiCa();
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

        private void btnThoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc muốn thoát chương trình?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
