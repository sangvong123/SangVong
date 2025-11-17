
using System;
using System.Data;
using System.Data.SqlClient;

namespace QuanLySinhVien
{
    public class DistributedSinhVienDAL
    {
        private DistributedDatabaseHelper db;

        public DistributedSinhVienDAL()
        {
            db = new DistributedDatabaseHelper();
        }

        // Lấy tất cả sinh viên từ 3 server
        public DataTable GetAllSinhVien()
        {
            try
            {
                string query = @"SELECT sv.mssv, sv.hoten, sv.phai, sv.ngaysinh, 
                                sv.mslop, l.tenlop, l.khoa, sv.hocbong
                                FROM vw_SinhVien_PhanTan sv
                                INNER JOIN vw_Lop_PhanTan l ON sv.mslop = l.mslop
                                ORDER BY sv.mssv";

                return db.ExecuteQuery(DatabaseConfig.Server1ConnectionString, query);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi lấy danh sách sinh viên: " + ex.Message);
            }
        }

        // Kiểm tra mã sinh viên tồn tại trên TẤT CẢ các server
        public bool CheckMSSVExists(string mssv)
        {
            try
            {
                // QUAN TRỌNG: Kiểm tra bảng toàn cục TRƯỚC
                string queryGlobal = "SELECT COUNT(*) FROM sinhvien WHERE mssv = @mssv";
                SqlParameter[] paramsGlobal = { new SqlParameter("@mssv", mssv) };
                if (db.CheckExists(DatabaseConfig.Server1ConnectionString, queryGlobal, paramsGlobal))
                    return true;

                // Kiểm tra Server 1 (L1, L2)
                string query1 = "SELECT COUNT(*) FROM sv_L1 WHERE mssv = @mssv";
                SqlParameter[] params1 = { new SqlParameter("@mssv", mssv) };
                if (db.CheckExists(DatabaseConfig.Server1ConnectionString, query1, params1))
                    return true;

                string query2 = "SELECT COUNT(*) FROM sv_L2 WHERE mssv = @mssv";
                SqlParameter[] params2 = { new SqlParameter("@mssv", mssv) };
                if (db.CheckExists(DatabaseConfig.Server1ConnectionString, query2, params2))
                    return true;

                // Kiểm tra Server 2 (L3)
                string query3 = "SELECT COUNT(*) FROM sv_L3 WHERE mssv = @mssv";
                SqlParameter[] params3 = { new SqlParameter("@mssv", mssv) };
                if (db.CheckExists(DatabaseConfig.Server2ConnectionString, query3, params3))
                    return true;

                return false;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi kiểm tra mã sinh viên: " + ex.Message);
            }
        }
        // Thêm sinh viên vào server tương ứng
        public bool InsertSinhVien(string mssv, string hoten, string phai,
            DateTime ngaysinh, string mslop, decimal hocbong)
        {
            // Kiểm tra mã sinh viên đã tồn tại
            if (CheckMSSVExists(mssv))
            {
                throw new Exception("Mã sinh viên đã tồn tại trên hệ thống!");
            }

            try
            {
                string query = @"INSERT INTO {0} (mssv, hoten, phai, ngaysinh, mslop, hocbong)
                                VALUES (@mssv, @hoten, @phai, @ngaysinh, @mslop, @hocbong)";

                // Xác định server và bảng dựa vào mslop
                string connectionString;
                string tableName;

                if (mslop == "L1")
                {
                    connectionString = DatabaseConfig.Server1ConnectionString;
                    tableName = "sv_L1";
                }
                else if (mslop == "L2")
                {
                    connectionString = DatabaseConfig.Server1ConnectionString;
                    tableName = "sv_L2";
                }
                else if (mslop == "L3")
                {
                    connectionString = DatabaseConfig.Server2ConnectionString;
                    tableName = "sv_L3";
                }
                else
                {
                    throw new Exception("Mã lớp không hợp lệ!");
                }

                string finalQuery = string.Format(query, tableName);

                // ===== QUAN TRỌNG: Tạo 2 mảng parameters RIÊNG BIỆT =====

                // Parameters cho bảng toàn cục
                SqlParameter[] globalParams = {
                    new SqlParameter("@mssv", mssv),
                    new SqlParameter("@hoten", hoten),
                    new SqlParameter("@phai", phai),
                    new SqlParameter("@ngaysinh", ngaysinh),
                    new SqlParameter("@mslop", mslop),
                    new SqlParameter("@hocbong", hocbong)
                };

                // Parameters cho bảng mảnh (PHẢI TẠO MỚI)
                SqlParameter[] fragmentParams = {
                    new SqlParameter("@mssv", mssv),
                    new SqlParameter("@hoten", hoten),
                    new SqlParameter("@phai", phai),
                    new SqlParameter("@ngaysinh", ngaysinh),
                    new SqlParameter("@mslop", mslop),
                    new SqlParameter("@hocbong", hocbong)
                };

                // Thêm vào bảng toàn cục trên Server 1
                string globalQuery = @"INSERT INTO sinhvien (mssv, hoten, phai, ngaysinh, mslop, hocbong)
                                      VALUES (@mssv, @hoten, @phai, @ngaysinh, @mslop, @hocbong)";
                db.ExecuteNonQuery(DatabaseConfig.Server1ConnectionString, globalQuery, globalParams);

                // Thêm vào mảnh tương ứng (dùng mảng parameters riêng)
                return db.ExecuteNonQuery(connectionString, finalQuery, fragmentParams) > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi thêm sinh viên: " + ex.Message);
            }
        }

        // Cập nhật sinh viên
        public bool UpdateSinhVien(string mssv, string hoten, string phai,
            DateTime ngaysinh, string mslop, decimal hocbong)
        {
            try
            {
                string query = @"UPDATE {0} 
                                SET hoten = @hoten, phai = @phai, ngaysinh = @ngaysinh,
                                    mslop = @mslop, hocbong = @hocbong
                                WHERE mssv = @mssv";

                // Tìm sinh viên ở server nào
                string oldMslop = GetMslopByMssv(mssv);

                if (oldMslop == null)
                {
                    throw new Exception("Không tìm thấy sinh viên!");
                }

                // Nếu đổi lớp, cần xóa ở server cũ và thêm vào server mới
                if (oldMslop != mslop)
                {
                    DeleteSinhVien(mssv);
                    return InsertSinhVien(mssv, hoten, phai, ngaysinh, mslop, hocbong);
                }

                // ===== QUAN TRỌNG: Tạo 2 mảng parameters RIÊNG BIỆT =====

                // Parameters cho bảng toàn cục
                SqlParameter[] globalParams = {
                    new SqlParameter("@mssv", mssv),
                    new SqlParameter("@hoten", hoten),
                    new SqlParameter("@phai", phai),
                    new SqlParameter("@ngaysinh", ngaysinh),
                    new SqlParameter("@mslop", mslop),
                    new SqlParameter("@hocbong", hocbong)
                };

                // Parameters cho bảng mảnh (PHẢI TẠO MỚI)
                SqlParameter[] fragmentParams = {
                    new SqlParameter("@mssv", mssv),
                    new SqlParameter("@hoten", hoten),
                    new SqlParameter("@phai", phai),
                    new SqlParameter("@ngaysinh", ngaysinh),
                    new SqlParameter("@mslop", mslop),
                    new SqlParameter("@hocbong", hocbong)
                };

                // Cập nhật bảng toàn cục
                string globalQuery = @"UPDATE sinhvien 
                                      SET hoten = @hoten, phai = @phai, ngaysinh = @ngaysinh,
                                          mslop = @mslop, hocbong = @hocbong
                                      WHERE mssv = @mssv";
                db.ExecuteNonQuery(DatabaseConfig.Server1ConnectionString, globalQuery, globalParams);

                // Cập nhật mảnh
                string connectionString;
                string tableName = "sv_" + mslop;

                if (mslop == "L1" || mslop == "L2")
                {
                    connectionString = DatabaseConfig.Server1ConnectionString;
                }
                else
                {
                    connectionString = DatabaseConfig.Server2ConnectionString;
                }

                string finalQuery = string.Format(query, tableName);
                return db.ExecuteNonQuery(connectionString, finalQuery, fragmentParams) > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi cập nhật sinh viên: " + ex.Message);
            }
        }

        // Xóa sinh viên
        public bool DeleteSinhVien(string mssv)
        {
            try
            {
                // Kiểm tra đăng ký môn học trên Server 3
                string checkQuery = "SELECT COUNT(*) FROM dangky_a WHERE mssv = @mssv";
                SqlParameter[] checkParams = { new SqlParameter("@mssv", mssv) };

                if (db.CheckExists(DatabaseConfig.Server3ConnectionString, checkQuery, checkParams))
                {
                    throw new Exception("Không thể xóa sinh viên đã đăng ký môn học!");
                }

                // Tìm sinh viên ở server nào
                string mslop = GetMslopByMssv(mssv);
                if (mslop == null)
                {
                    throw new Exception("Không tìm thấy sinh viên!");
                }

                string query = "DELETE FROM {0} WHERE mssv = @mssv";

                // Tạo parameters riêng cho mỗi câu lệnh DELETE
                SqlParameter[] globalParams = { new SqlParameter("@mssv", mssv) };
                SqlParameter[] fragmentParams = { new SqlParameter("@mssv", mssv) };

                // Xóa từ bảng toàn cục
                db.ExecuteNonQuery(DatabaseConfig.Server1ConnectionString,
                    "DELETE FROM sinhvien WHERE mssv = @mssv", globalParams);

                // Xóa từ mảnh
                string connectionString;
                string tableName = "sv_" + mslop;

                if (mslop == "L1" || mslop == "L2")
                {
                    connectionString = DatabaseConfig.Server1ConnectionString;
                }
                else
                {
                    connectionString = DatabaseConfig.Server2ConnectionString;
                }

                string finalQuery = string.Format(query, tableName);
                return db.ExecuteNonQuery(connectionString, finalQuery, fragmentParams) > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi xóa sinh viên: " + ex.Message);
            }
        }

        // Tìm kiếm sinh viên
        public DataTable SearchSinhVien(string keyword)
        {
            string query = @"SELECT sv.mssv, sv.hoten, sv.phai, sv.ngaysinh, 
                            sv.mslop, l.tenlop, l.khoa, sv.hocbong
                            FROM vw_SinhVien_PhanTan sv
                            INNER JOIN vw_Lop_PhanTan l ON sv.mslop = l.mslop
                            WHERE sv.mssv LIKE @keyword 
                            OR sv.hoten LIKE @keyword
                            OR l.tenlop LIKE @keyword
                            ORDER BY sv.mssv";

            SqlParameter[] parameters = {
                new SqlParameter("@keyword", "%" + keyword + "%")
            };

            return db.ExecuteQuery(DatabaseConfig.Server1ConnectionString, query, parameters);
        }

        // Lấy danh sách lớp
        public DataTable GetAllLop()
        {
            string query = "SELECT mslop, tenlop, khoa FROM vw_Lop_PhanTan ORDER BY mslop";
            return db.ExecuteQuery(DatabaseConfig.Server1ConnectionString, query);
        }

        // Lấy mslop của sinh viên
        private string GetMslopByMssv(string mssv)
        {
            try
            {
                string query = "SELECT mslop FROM vw_SinhVien_PhanTan WHERE mssv = @mssv";
                SqlParameter[] parameters = { new SqlParameter("@mssv", mssv) };

                object result = db.ExecuteScalar(DatabaseConfig.Server1ConnectionString, query, parameters);
                return result != null ? result.ToString() : null;
            }
            catch
            {
                return null;
            }
        }

        // Câu 1: Tìm khoa của sinh viên (Mức 2 - phân tán)
        public string GetKhoaSinhVien_PhanTan(string mssv)
        {
            try
            {
                string query = @"SELECT DISTINCT l.khoa 
                                FROM vw_SinhVien_PhanTan sv
                                INNER JOIN vw_Lop_PhanTan l ON sv.mslop = l.mslop
                                WHERE sv.mssv = @mssv";

                SqlParameter[] parameters = { new SqlParameter("@mssv", mssv) };

                object result = db.ExecuteScalar(DatabaseConfig.Server1ConnectionString, query, parameters);
                return result != null ? result.ToString() : null;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi truy vấn khoa: " + ex.Message);
            }
        }

        // Câu 2: Lấy điểm của sinh viên (Mức 2 - phân tán)
        public DataTable GetDiemSinhVien_PhanTan(string mssv)
        {
            try
            {
                string query = @"SELECT mssv, msmon, diem1, diem2, diem3
                                FROM vw_Dangky_PhanTan
                                WHERE mssv = @mssv
                                ORDER BY msmon";

                SqlParameter[] parameters = { new SqlParameter("@mssv", mssv) };

                return db.ExecuteQuery(DatabaseConfig.Server1ConnectionString, query, parameters);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi truy vấn điểm: " + ex.Message);
            }
        }
    }
}