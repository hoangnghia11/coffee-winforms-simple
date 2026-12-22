using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CoffeeShopWinForms
{
    public partial class frmWarehouseHistory : Form
    {
        public frmWarehouseHistory()
        {
            InitializeComponent();
            dgvLichSuKho.AutoGenerateColumns = false;
        }

        private void frmWarehouseHistory_Load(object sender, EventArgs e)
        {
            dtpTuNgay.Value = DateTime.Today.AddDays(-30);
            dtpDenNgay.Value = DateTime.Today;
            if (cboLoai.Items.Count > 0)
            {
                cboLoai.SelectedIndex = 0;
            }
            LoadLichSu();
        }

        private void LoadLichSu()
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
                string loaiChon = cboLoai.Text;
                string sql = @"SELECT L.id AS [Mã],
                                      L.created_at AS [Thời gian],
                                      I.name AS [Nguyên liệu],
                                      CASE WHEN L.type = N'import' THEN N'Nhập kho' ELSE N'Xuất kho' END AS [Loại],
                                      L.quantity AS [Số lượng],
                                      I.unit AS [Đơn vị],
                                      L.cost AS [Chi phí],
                                      U.fullname AS [Người thực hiện],
                                      L.note AS [Ghi chú]
                               FROM inventory_log L
                               INNER JOIN ingredients I ON L.ingredient_id = I.id
                               LEFT JOIN users U ON L.user_id = U.id
                               WHERE CAST(L.created_at AS DATE) BETWEEN @TuNgay AND @DenNgay";

                if (loaiChon == "Nhập kho")
                {
                    sql = sql + " AND L.type = N'import'";
                }
                else if (loaiChon == "Xuất kho")
                {
                    sql = sql + " AND L.type = N'export'";
                }
                sql = sql + " ORDER BY L.id DESC";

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
                            dgvLichSuKho.DataSource = dt;

                            decimal tongChiPhi = 0;
                            foreach (DataRow row in dt.Rows)
                            {
                                if (row["Loại"] != DBNull.Value && row["Loại"].ToString() == "Nhập kho")
                                {
                                    if (row["Chi phí"] != DBNull.Value)
                                    {
                                        tongChiPhi = tongChiPhi + Convert.ToDecimal(row["Chi phí"]);
                                    }
                                }
                            }
                            lblTongChiPhi.Text = "Tổng chi phí nhập kho: " + tongChiPhi.ToString("#,##0") + " đ";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải lịch sử kho: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLoc_Click(object sender, EventArgs e)
        {
            LoadLichSu();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            dtpTuNgay.Value = DateTime.Today.AddDays(-30);
            dtpDenNgay.Value = DateTime.Today;
            if (cboLoai.Items.Count > 0)
            {
                cboLoai.SelectedIndex = 0;
            }
            LoadLichSu();
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
