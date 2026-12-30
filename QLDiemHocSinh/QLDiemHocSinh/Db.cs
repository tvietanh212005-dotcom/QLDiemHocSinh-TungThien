using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace QLDiemHocSinh
{
    /// <summary>Mọi truy cập SQL Server của chương trình đều đi qua lớp này.</summary>
    public static class Db
    {
        // Chuỗi kết nối nằm trong App.config để đổi máy chủ mà không phải sửa mã
        private static string ChuoiKetNoi
        {
            get { return ConfigurationManager.ConnectionStrings["QLDiem"].ConnectionString; }
        }

        /// <summary>Tạo tham số; giá trị null được đổi thành NULL của SQL.</summary>
        public static SqlParameter P(string ten, object giaTri)
        {
            return new SqlParameter(ten, giaTri ?? DBNull.Value);
        }

        /// <summary>Chạy SELECT, trả về bảng kết quả.</summary>
        public static DataTable Bang(string sql, params SqlParameter[] ts)
        {
            using (SqlConnection cn = new SqlConnection(ChuoiKetNoi))
            using (SqlCommand cmd = new SqlCommand(sql, cn))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.AddRange(ts);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        /// <summary>Chạy INSERT, UPDATE, DELETE; trả về số dòng bị tác động.</summary>
        public static int Lenh(string sql, params SqlParameter[] ts)
        {
            using (SqlConnection cn = new SqlConnection(ChuoiKetNoi))
            using (SqlCommand cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.AddRange(ts);
                cn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        /// <summary>Lấy một giá trị duy nhất, ví dụ COUNT(*).</summary>
        public static object GiaTri(string sql, params SqlParameter[] ts)
        {
            using (SqlConnection cn = new SqlConnection(ChuoiKetNoi))
            using (SqlCommand cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.AddRange(ts);
                cn.Open();
                return cmd.ExecuteScalar();
            }
        }

        /// <summary>
        /// Chạy nhiều lệnh như một khối: tất cả cùng thành công, hoặc không lệnh nào được ghi.
        /// </summary>
        public static void GiaoDich(Action<GiaoDichSql> congViec)
        {
            using (SqlConnection cn = new SqlConnection(ChuoiKetNoi))
            {
                cn.Open();
                using (SqlTransaction tran = cn.BeginTransaction())
                {
                    try
                    {
                        congViec(new GiaoDichSql(cn, tran));
                        tran.Commit();
                    }
                    catch
                    {
                        // Khi trigger dùng THROW, SQL Server đã tự hủy giao dịch nên Rollback có thể báo lỗi
                        try { tran.Rollback(); } catch (Exception) { }
                        throw;
                    }
                }
            }
        }
    }

    /// <summary>Các lệnh chạy bên trong một giao dịch.</summary>
    public class GiaoDichSql
    {
        private readonly SqlConnection cn;
        private readonly SqlTransaction tran;

        public GiaoDichSql(SqlConnection cn, SqlTransaction tran)
        {
            this.cn = cn;
            this.tran = tran;
        }

        public int Lenh(string sql, params SqlParameter[] ts)
        {
            using (SqlCommand cmd = new SqlCommand(sql, cn, tran))
            {
                cmd.Parameters.AddRange(ts);
                return cmd.ExecuteNonQuery();
            }
        }
    }
}
