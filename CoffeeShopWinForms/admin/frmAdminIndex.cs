using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CoffeeShopWinForms
{
    public partial class frmAdminIndex : Form
    {
        public frmAdminIndex()
        {
            InitializeComponent();
        }

        private void btnQuanLyMon_Click(object sender, EventArgs e)
        {
            frmAdminMenu f = new frmAdminMenu();
            f.ShowDialog();
        }

        private void btnQuanLyDonHang_Click(object sender, EventArgs e)
        {
            frmAdminOrders f = new frmAdminOrders();
            f.ShowDialog();
        }

        private void btnQuanLyVoucher_Click(object sender, EventArgs e)
        {
            frmAdminVouchers f = new frmAdminVouchers();
            f.ShowDialog();
        }

        private void btnKiemSoatTienCa_Click(object sender, EventArgs e)
        {
            frmAdminCashFlow f = new frmAdminCashFlow();
            f.ShowDialog();
        }

        private void btnQuanLyPhanCa_Click(object sender, EventArgs e)
        {
            frmAdminSchedules f = new frmAdminSchedules();
            f.ShowDialog();
        }

        private void btnQuanLyNhanVien_Click(object sender, EventArgs e)
        {
            frmAdminUsers f = new frmAdminUsers();
            f.ShowDialog();
        }

        private void btnBaoCaoDoanhThu_Click(object sender, EventArgs e)
        {
            frmAdminReports f = new frmAdminReports();
            f.ShowDialog();
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmAdminIndex_Load(object sender, EventArgs e)
        {

        }
    }
}
