using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CoffeeShopWinForms
{
    public partial class frmOrderDetail : Form
    {
        private int maDonHang = 0;

        public frmOrderDetail()
        {
            InitializeComponent();
            dgvChiTiet.AutoGenerateColumns = false;
        }

        public frmOrderDetail(int orderId)
        {
            InitializeComponent();
            dgvChiTiet.AutoGenerateColumns = false;
            maDonHang = orderId;
        }

        private void frmOrderDetail_Load(object sender, EventArgs e)
        {
            if (maDonHang <= 0)
            {
                MessageBox.Show("Không tìm thấy mã đơn hàng hợp lệ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            LoadThongTinDon();
            LoadChiTietDon();
        }

        private void LoadThongTinDon()
        {
            try
            {
                string sql = @"SELECT O.id,
                                      O.order_date,
                                      U.fullname,
                                      O.payment_method,
                                      O.status,
                                      O.voucher_code,
                                      O.discount_percent,
                                      O.total_price,
                                      O.final_amount
                               FROM orders O
                               INNER JOIN users U ON O.user_id = U.id
                               WHERE O.id = @OrderId";

                using (SqlConnection conn = new SqlConnection(DbConnection.ConnStr))
                {
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@OrderId", maDonHang);
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);

                            if (dt.Rows.Count == 0)
                            {
                                MessageBox.Show("Không tìm thấy hóa đơn #" + maDonHang + "!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }

                            DataRow row = dt.Rows[0];
                            DateTime ngayTao = Convert.ToDateTime(row["order_date"]);
                            string hinhThuc = row["payment_method"].ToString();
                            string trangThai = row["status"].ToString();
                            string maGiamGia = "";
                            if (row["voucher_code"] != DBNull.Value)
                            {
                                maGiamGia = row["voucher_code"].ToString();
                            }
                            decimal giamPhanTram = Convert.ToDecimal(row["discount_percent"]);
                            decimal tamTinh = Convert.ToDecimal(row["total_price"]);
                            decimal tongCong = Convert.ToDecimal(row["final_amount"]);

                            lblMaDon.Text = "Mã đơn: #" + row["id"].ToString();
                            lblNgayTao.Text = "Ngày tạo: " + ngayTao.ToString("dd/MM/yyyy HH:mm");
                            lblThuNgan.Text = "Thu ngân: " + row["fullname"].ToString();
                            lblHinhThuc.Text = "Hình thức: " + (hinhThuc == "transfer" ? "Chuyển khoản" : "Tiền mặt");
                            lblTrangThai.Text = "Trạng thái: " + (trangThai == "cancelled" ? "Đã hủy" : "Đã thanh toán");
                            if (maGiamGia != "")
                            {
                                lblMaGiamGia.Text = "Mã giảm giá: " + maGiamGia + " (-" + giamPhanTram.ToString("0") + "%)";
                            }
                            else
                            {
                                lblMaGiamGia.Text = "Mã giảm giá: Không áp dụng";
                            }

                            lblTamTinh.Text = "Tạm tính: " + tamTinh.ToString("#,##0") + " đ";
                            lblTongCong.Text = "Tổng cộng: " + tongCong.ToString("#,##0") + " đ";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải thông tin hóa đơn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadChiTietDon()
        {
            try
            {
                string sql = @"SELECT P.name AS [Tên món],
                                      OI.quantity AS [SL],
                                      P.price AS [Đơn giá],
                                      (OI.quantity * P.price) AS [Thành tiền],
                                      OI.note AS [Ghi chú]
                               FROM order_items OI
                               INNER JOIN products P ON OI.product_id = P.id
                               WHERE OI.order_id = @OrderId";

                using (SqlConnection conn = new SqlConnection(DbConnection.ConnStr))
                {
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@OrderId", maDonHang);
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);
                            dgvChiTiet.DataSource = dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải chi tiết món trong đơn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
