using System;
using System.Windows.Forms;

namespace CoffeeShopWinForms
{
    public partial class frmMoCa : Form
    {
        public frmMoCa()
        {
            InitializeComponent();
        }

        private void frmMoCa_Load(object sender, EventArgs e)
        {
            //lblLoiChao.Text = "Chào " + PhienDangNhap.FullName + "! Vui lòng kiểm đếm tiền mặt trong két (tiền lẻ / tiền mặt có sẵn) để bắt đầu bán hàng.";

            int maCaCu = 0;
            string tenNhanVienCu = "";
            DateTime gioBatDauCu = DateTime.MinValue;
            if (SessionManager.CoCaNguoiKhacDangMo(out maCaCu, out tenNhanVienCu, out gioBatDauCu))
            {
                lblCanhBaoCaCu.Text = "Phát hiện ca #" + maCaCu + " của " + tenNhanVienCu + " (" + gioBatDauCu.ToString("dd/MM HH:mm") + ") chưa chốt. Xác nhận mở ca sẽ tự động chốt ca cũ bằng tiền bàn giao này.";
            }
            else
            {
                lblCanhBaoCaCu.Text = "Hiện chưa có ca làm việc nào đang mở.";
            }

            txtTienDauCa.Focus();
            txtTienDauCa.SelectAll();
        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            decimal tienDauCa = 0;
            if (!decimal.TryParse(txtTienDauCa.Text.Trim(), out tienDauCa) || tienDauCa < 0)
            {
                MessageBox.Show("Vui lòng nhập số tiền mặt đầu ca hợp lệ (>= 0)!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTienDauCa.Focus();
                return;
            }

            string thongBao = "";
            if (SessionManager.MoCa(tienDauCa, out thongBao))
            {
                MessageBox.Show(thongBao, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        private void lblLoiChao_Click(object sender, EventArgs e)
        {

        }
    }
}
