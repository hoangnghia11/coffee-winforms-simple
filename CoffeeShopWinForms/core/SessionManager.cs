using System;
using System.Data;
using System.Data.SqlClient;

namespace CoffeeShopWinForms
{
    public static class SessionManager
    {
        public static int LayCaDangMo()
        {
            int sessionId = 0;
            try
            {
                string sql = "SELECT TOP 1 id FROM work_sessions WHERE status = N'open' ORDER BY id DESC";
                using (SqlConnection conn = new SqlConnection(DbConnection.ConnStr))
                {
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        conn.Open();
                        object result = cmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                        {
                            sessionId = Convert.ToInt32(result);
                        }
                    }
                }
            }
            catch (Exception)
            {
                sessionId = 0;
            }

            PhienDangNhap.SessionId = sessionId;
            return sessionId;
        }

        public static decimal TinhDoanhThuCa(int sessionId)
        {
            if (sessionId <= 0)
            {
                return 0;
            }

            decimal doanhThu = 0;
            try
            {
                string sql = "SELECT ISNULL(SUM(final_amount), 0) FROM orders WHERE session_id = @SessionId AND status = N'paid'";
                using (SqlConnection conn = new SqlConnection(DbConnection.ConnStr))
                {
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@SessionId", sessionId);
                        conn.Open();
                        object result = cmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                        {
                            doanhThu = Convert.ToDecimal(result);
                        }
                    }
                }
            }
            catch (Exception)
            {
                doanhThu = 0;
            }

            return doanhThu;
        }

        public static bool MoCa(decimal tienDauCa, out string thongBao)
        {
            if (PhienDangNhap.UserId <= 0)
            {
                thongBao = "Chưa có thông tin người dùng đăng nhập!";
                return false;
            }

            if (tienDauCa < 0)
            {
                thongBao = "Số tiền đầu ca không được âm!";
                return false;
            }

            SqlConnection conn = new SqlConnection(DbConnection.ConnStr);
            SqlTransaction tran = null;

            try
            {
                conn.Open();
                tran = conn.BeginTransaction();

                int oldId = 0;
                string findOldSql = "SELECT TOP 1 id FROM work_sessions WHERE status = N'open' ORDER BY id DESC";
                using (SqlCommand cmdFind = new SqlCommand(findOldSql, conn, tran))
                {
                    object resultOld = cmdFind.ExecuteScalar();
                    if (resultOld != null && resultOld != DBNull.Value)
                    {
                        oldId = Convert.ToInt32(resultOld);
                    }
                }

                if (oldId > 0)
                {
                    decimal doanhThuCu = 0;
                    string sumOldSql = "SELECT ISNULL(SUM(final_amount), 0) FROM orders WHERE session_id = @OldId AND status = N'paid'";
                    using (SqlCommand cmdSum = new SqlCommand(sumOldSql, conn, tran))
                    {
                        cmdSum.Parameters.AddWithValue("@OldId", oldId);
                        object resultSum = cmdSum.ExecuteScalar();
                        if (resultSum != null && resultSum != DBNull.Value)
                        {
                            doanhThuCu = Convert.ToDecimal(resultSum);
                        }
                    }

                    string closeOldSql = @"UPDATE work_sessions
                                           SET end_time = GETDATE(),
                                               end_cash = @TienDauCa,
                                               total_sales = @DoanhThuCu,
                                               note = N'Hệ thống tự chốt do nhân viên mới mở ca',
                                               status = N'closed'
                                           WHERE id = @OldId";
                    using (SqlCommand cmdClose = new SqlCommand(closeOldSql, conn, tran))
                    {
                        cmdClose.Parameters.AddWithValue("@TienDauCa", tienDauCa);
                        cmdClose.Parameters.AddWithValue("@DoanhThuCu", doanhThuCu);
                        cmdClose.Parameters.AddWithValue("@OldId", oldId);
                        cmdClose.ExecuteNonQuery();
                    }
                }

                int newId = 0;
                string insertSql = @"INSERT INTO work_sessions (user_id, start_time, start_cash, end_cash, total_sales, status)
                                     OUTPUT INSERTED.id
                                     VALUES (@UserId, GETDATE(), @StartCash, 0, 0, N'open')";
                using (SqlCommand cmdInsert = new SqlCommand(insertSql, conn, tran))
                {
                    cmdInsert.Parameters.AddWithValue("@UserId", PhienDangNhap.UserId);
                    cmdInsert.Parameters.AddWithValue("@StartCash", tienDauCa);
                    newId = Convert.ToInt32(cmdInsert.ExecuteScalar());
                }

                tran.Commit();
                PhienDangNhap.SessionId = newId;

                if (oldId > 0)
                {
                    thongBao = "Đã tự động chốt ca cũ (#" + oldId + ") và mở ca mới (#" + newId + ") thành công!";
                }
                else
                {
                    thongBao = "Mở ca mới (#" + newId + ") thành công!";
                }
                return true;
            }
            catch (Exception ex)
            {
                if (tran != null)
                {
                    try
                    {
                        tran.Rollback();
                    }
                    catch (Exception)
                    {
                    }
                }
                thongBao = "Lỗi mở ca: " + ex.Message;
                return false;
            }
            finally
            {
                conn.Close();
                conn.Dispose();
            }
        }

        public static bool ChotCa(decimal tienCuoiCa, string ghiChu, out string thongBao)
        {
            if (tienCuoiCa < 0)
            {
                thongBao = "Số tiền cuối ca không được âm!";
                return false;
            }

            int sessionId = LayCaDangMo();
            if (sessionId <= 0)
            {
                thongBao = "Hiện không có ca làm việc nào đang mở!";
                return false;
            }

            decimal doanhThu = TinhDoanhThuCa(sessionId);

            try
            {
                string sql = @"UPDATE work_sessions
                               SET end_time = GETDATE(),
                                   end_cash = @EndCash,
                                   total_sales = @TotalSales,
                                   note = @Note,
                                   status = N'closed'
                               WHERE id = @Id";
                using (SqlConnection conn = new SqlConnection(DbConnection.ConnStr))
                {
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@EndCash", tienCuoiCa);
                        cmd.Parameters.AddWithValue("@TotalSales", doanhThu);
                        if (string.IsNullOrWhiteSpace(ghiChu))
                        {
                            cmd.Parameters.AddWithValue("@Note", DBNull.Value);
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("@Note", ghiChu.Trim());
                        }
                        cmd.Parameters.AddWithValue("@Id", sessionId);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                PhienDangNhap.SessionId = 0;
                thongBao = "Chốt ca (#" + sessionId + ") thành công! Doanh thu ca: " + doanhThu.ToString("#,##0") + " đ";
                return true;
            }
            catch (Exception ex)
            {
                thongBao = "Lỗi chốt ca: " + ex.Message;
                return false;
            }
        }
    }
}
