
using System;
using System.Data;
using System.Data.SqlClient;

namespace QuanLySinhVien
{
    public static class DatabaseConfig
    {
        // Server 1: Server chính + Khoa K1 (L1, L2)
        public static string Server1ConnectionString { get; set; }

        // Server 2: Khoa K2 (L3)
        public static string Server2ConnectionString { get; set; }

        // Server 3: Bảng dangky (phân mảnh dọc)
        public static string Server3ConnectionString { get; set; }

        // Khởi tạo connection strings
        public static void Initialize(string server1, string server2, string server3)
        {
            Server1ConnectionString = server1;
            Server2ConnectionString = server2;
            Server3ConnectionString = server3;
        }

        // Tạo connection string
        public static string BuildConnectionString(string serverInstance, string database,
            bool windowsAuth = true, string username = "", string password = "")
        {
            if (windowsAuth)
            {
                return $"Server={serverInstance};Database={database};Integrated Security=True;Connection Timeout=30;";
            }
            else
            {
                return $"Server={serverInstance};Database={database};User Id={username};Password={password};Connection Timeout=30;";
            }
        }
    }
}
