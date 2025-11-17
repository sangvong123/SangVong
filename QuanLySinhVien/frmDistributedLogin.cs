// =============================================
// frmDistributedLogin.cs - Form đăng nhập 3 Server
// =============================================
using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QuanLySinhVien
{
    public partial class frmDistributedLogin : Form
    {
        public frmDistributedLogin()
        {
            InitializeComponent();
        }

        private void frmDistributedLogin_Load(object sender, EventArgs e)
        {
            // Giá trị mặc định
            txtServer1.Text = @"PC\MSSQLSERVER1";
            txtDatabase1.Text = "DB_PhanTan_Server1";

            txtServer2.Text = @"PC\MSSQLSERVER2";
            txtDatabase2.Text = "DB_PhanTan_Server2";

            txtServer3.Text = @"PC\MSSQLSERVER3";
            txtDatabase3.Text = "DB_PhanTan_Server3";

            chkWindowsAuth.Checked = true;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            // Lấy thông tin 3 server
            string server1 = txtServer1.Text.Trim();
            string db1 = txtDatabase1.Text.Trim();

            string server2 = txtServer2.Text.Trim();
            string db2 = txtDatabase2.Text.Trim();

            string server3 = txtServer3.Text.Trim();
            string db3 = txtDatabase3.Text.Trim();

            // Kiểm tra thông tin
            if (string.IsNullOrEmpty(server1) || string.IsNullOrEmpty(db1) ||
                string.IsNullOrEmpty(server2) || string.IsNullOrEmpty(db2) ||
                string.IsNullOrEmpty(server3) || string.IsNullOrEmpty(db3))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin 3 server!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Tạo connection strings
            string connStr1, connStr2, connStr3;

            if (chkWindowsAuth.Checked)
            {
                connStr1 = DatabaseConfig.BuildConnectionString(server1, db1, true);
                connStr2 = DatabaseConfig.BuildConnectionString(server2, db2, true);
                connStr3 = DatabaseConfig.BuildConnectionString(server3, db3, true);
            }
            else
            {
                string username = txtUsername.Text.Trim();
                string password = txtPassword.Text;

                if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
                {
                    MessageBox.Show("Vui lòng nhập tên đăng nhập và mật khẩu!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                connStr1 = DatabaseConfig.BuildConnectionString(server1, db1, false, username, password);
                connStr2 = DatabaseConfig.BuildConnectionString(server2, db2, false, username, password);
                connStr3 = DatabaseConfig.BuildConnectionString(server3, db3, false, username, password);
            }

            // Kiểm tra kết nối từng server
            try
            {
                // Test Server 1
                using (SqlConnection conn1 = new SqlConnection(connStr1))
                {
                    conn1.Open();
                    lblStatus.Text = "✓ Server 1 connected";
                    lblStatus.ForeColor = System.Drawing.Color.Green;
                    Application.DoEvents();
                }

                // Test Server 2
                using (SqlConnection conn2 = new SqlConnection(connStr2))
                {
                    conn2.Open();
                    lblStatus.Text = "✓ Server 1, 2 connected";
                    Application.DoEvents();
                }

                // Test Server 3
                using (SqlConnection conn3 = new SqlConnection(connStr3))
                {
                    conn3.Open();
                    lblStatus.Text = "✓ All servers connected";
                    Application.DoEvents();
                }

                // Lưu cấu hình
                DatabaseConfig.Initialize(connStr1, connStr2, connStr3);

                MessageBox.Show("Kết nối thành công đến 3 server!\n" +
                                $"Server 1: {server1}\n" +
                                $"Server 2: {server2}\n" +
                                $"Server 3: {server3}",
                                "Thông báo",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);

                // Mở form chính
                frmDistributedMain mainForm = new frmDistributedMain();
                this.Hide();
                mainForm.ShowDialog();
                this.Close();
            }
            catch (Exception ex)
            {
                lblStatus.Text = "✗ Connection failed";
                lblStatus.ForeColor = System.Drawing.Color.Red;

                MessageBox.Show("Lỗi kết nối: " + ex.Message +
                                "\n\nVui lòng kiểm tra:\n" +
                                "1. SQL Server đang chạy\n" +
                                "2. Tên server và database đúng\n" +
                                "3. Quyền truy cập\n" +
                                "4. Linked Server đã được tạo",
                                "Lỗi",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void chkWindowsAuth_CheckedChanged(object sender, EventArgs e)
        {
            txtUsername.Enabled = !chkWindowsAuth.Checked;
            txtPassword.Enabled = !chkWindowsAuth.Checked;
        }

        private void btnTestConnection_Click(object sender, EventArgs e)
        {
            lblStatus.Text = "Testing connections...";
            lblStatus.ForeColor = System.Drawing.Color.Blue;
            Application.DoEvents();

            btnLogin_Click(sender, e);
        }
    }

   
}