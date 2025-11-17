namespace QuanLySinhVien
{
    // =============================================
    // frmDistributedLogin.Designer.cs
    // =============================================
    partial class frmDistributedLogin
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox grpServer1;
        private System.Windows.Forms.Label lblServer1;
        private System.Windows.Forms.TextBox txtServer1;
        private System.Windows.Forms.Label lblDatabase1;
        private System.Windows.Forms.TextBox txtDatabase1;
        private System.Windows.Forms.GroupBox grpServer2;
        private System.Windows.Forms.Label lblServer2;
        private System.Windows.Forms.TextBox txtServer2;
        private System.Windows.Forms.Label lblDatabase2;
        private System.Windows.Forms.TextBox txtDatabase2;
        private System.Windows.Forms.GroupBox grpServer3;
        private System.Windows.Forms.Label lblServer3;
        private System.Windows.Forms.TextBox txtServer3;
        private System.Windows.Forms.Label lblDatabase3;
        private System.Windows.Forms.TextBox txtDatabase3;
        private System.Windows.Forms.GroupBox grpAuth;
        private System.Windows.Forms.CheckBox chkWindowsAuth;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Button btnTestConnection;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Label lblStatus;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.grpServer1 = new System.Windows.Forms.GroupBox();
            this.txtDatabase1 = new System.Windows.Forms.TextBox();
            this.lblDatabase1 = new System.Windows.Forms.Label();
            this.txtServer1 = new System.Windows.Forms.TextBox();
            this.lblServer1 = new System.Windows.Forms.Label();
            this.grpServer2 = new System.Windows.Forms.GroupBox();
            this.txtDatabase2 = new System.Windows.Forms.TextBox();
            this.lblDatabase2 = new System.Windows.Forms.Label();
            this.txtServer2 = new System.Windows.Forms.TextBox();
            this.lblServer2 = new System.Windows.Forms.Label();
            this.grpServer3 = new System.Windows.Forms.GroupBox();
            this.txtDatabase3 = new System.Windows.Forms.TextBox();
            this.lblDatabase3 = new System.Windows.Forms.Label();
            this.txtServer3 = new System.Windows.Forms.TextBox();
            this.lblServer3 = new System.Windows.Forms.Label();
            this.grpAuth = new System.Windows.Forms.GroupBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.lblUsername = new System.Windows.Forms.Label();
            this.chkWindowsAuth = new System.Windows.Forms.CheckBox();
            this.btnLogin = new System.Windows.Forms.Button();
            this.btnTestConnection = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            this.grpServer1.SuspendLayout();
            this.grpServer2.SuspendLayout();
            this.grpServer3.SuspendLayout();
            this.grpAuth.SuspendLayout();
            this.SuspendLayout();

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblTitle.Location = new System.Drawing.Point(150, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(400, 26);
            this.lblTitle.Text = "ĐĂNG NHẬP HỆ THỐNG PHÂN TÁN";

            // grpServer1
            this.grpServer1.Controls.Add(this.txtDatabase1);
            this.grpServer1.Controls.Add(this.lblDatabase1);
            this.grpServer1.Controls.Add(this.txtServer1);
            this.grpServer1.Controls.Add(this.lblServer1);
            this.grpServer1.Location = new System.Drawing.Point(30, 70);
            this.grpServer1.Name = "grpServer1";
            this.grpServer1.Size = new System.Drawing.Size(640, 90);
            this.grpServer1.TabIndex = 1;
            this.grpServer1.TabStop = false;
            this.grpServer1.Text = "Server 1 - Khoa K1 (L1, L2)";

            // lblServer1
            this.lblServer1.AutoSize = true;
            this.lblServer1.Location = new System.Drawing.Point(20, 30);
            this.lblServer1.Name = "lblServer1";
            this.lblServer1.Size = new System.Drawing.Size(80, 13);
            this.lblServer1.Text = "Server:";

            // txtServer1
            this.txtServer1.Location = new System.Drawing.Point(110, 27);
            this.txtServer1.Name = "txtServer1";
            this.txtServer1.Size = new System.Drawing.Size(500, 20);

            // lblDatabase1
            this.lblDatabase1.AutoSize = true;
            this.lblDatabase1.Location = new System.Drawing.Point(20, 60);
            this.lblDatabase1.Name = "lblDatabase1";
            this.lblDatabase1.Size = new System.Drawing.Size(80, 13);
            this.lblDatabase1.Text = "Database:";

            // txtDatabase1
            this.txtDatabase1.Location = new System.Drawing.Point(110, 57);
            this.txtDatabase1.Name = "txtDatabase1";
            this.txtDatabase1.Size = new System.Drawing.Size(500, 20);

            // grpServer2
            this.grpServer2.Controls.Add(this.txtDatabase2);
            this.grpServer2.Controls.Add(this.lblDatabase2);
            this.grpServer2.Controls.Add(this.txtServer2);
            this.grpServer2.Controls.Add(this.lblServer2);
            this.grpServer2.Location = new System.Drawing.Point(30, 170);
            this.grpServer2.Name = "grpServer2";
            this.grpServer2.Size = new System.Drawing.Size(640, 90);
            this.grpServer2.TabIndex = 2;
            this.grpServer2.TabStop = false;
            this.grpServer2.Text = "Server 2 - Khoa K2 (L3)";

            // lblServer2
            this.lblServer2.AutoSize = true;
            this.lblServer2.Location = new System.Drawing.Point(20, 30);
            this.lblServer2.Name = "lblServer2";
            this.lblServer2.Size = new System.Drawing.Size(80, 13);
            this.lblServer2.Text = "Server:";

            // txtServer2
            this.txtServer2.Location = new System.Drawing.Point(110, 27);
            this.txtServer2.Name = "txtServer2";
            this.txtServer2.Size = new System.Drawing.Size(500, 20);

            // lblDatabase2
            this.lblDatabase2.AutoSize = true;
            this.lblDatabase2.Location = new System.Drawing.Point(20, 60);
            this.lblDatabase2.Name = "lblDatabase2";
            this.lblDatabase2.Size = new System.Drawing.Size(80, 13);
            this.lblDatabase2.Text = "Database:";

            // txtDatabase2
            this.txtDatabase2.Location = new System.Drawing.Point(110, 57);
            this.txtDatabase2.Name = "txtDatabase2";
            this.txtDatabase2.Size = new System.Drawing.Size(500, 20);

            // grpServer3
            this.grpServer3.Controls.Add(this.txtDatabase3);
            this.grpServer3.Controls.Add(this.lblDatabase3);
            this.grpServer3.Controls.Add(this.txtServer3);
            this.grpServer3.Controls.Add(this.lblServer3);
            this.grpServer3.Location = new System.Drawing.Point(30, 270);
            this.grpServer3.Name = "grpServer3";
            this.grpServer3.Size = new System.Drawing.Size(640, 90);
            this.grpServer3.TabIndex = 3;
            this.grpServer3.TabStop = false;
            this.grpServer3.Text = "Server 3 - Bảng Đăng ký";

            // lblServer3
            this.lblServer3.AutoSize = true;
            this.lblServer3.Location = new System.Drawing.Point(20, 30);
            this.lblServer3.Name = "lblServer3";
            this.lblServer3.Size = new System.Drawing.Size(80, 13);
            this.lblServer3.Text = "Server:";

            // txtServer3
            this.txtServer3.Location = new System.Drawing.Point(110, 27);
            this.txtServer3.Name = "txtServer3";
            this.txtServer3.Size = new System.Drawing.Size(500, 20);

            // lblDatabase3
            this.lblDatabase3.AutoSize = true;
            this.lblDatabase3.Location = new System.Drawing.Point(20, 60);
            this.lblDatabase3.Name = "lblDatabase3";
            this.lblDatabase3.Size = new System.Drawing.Size(80, 13);
            this.lblDatabase3.Text = "Database:";

            // txtDatabase3
            this.txtDatabase3.Location = new System.Drawing.Point(110, 57);
            this.txtDatabase3.Name = "txtDatabase3";
            this.txtDatabase3.Size = new System.Drawing.Size(500, 20);

            // grpAuth
            this.grpAuth.Controls.Add(this.txtPassword);
            this.grpAuth.Controls.Add(this.lblPassword);
            this.grpAuth.Controls.Add(this.txtUsername);
            this.grpAuth.Controls.Add(this.lblUsername);
            this.grpAuth.Controls.Add(this.chkWindowsAuth);
            this.grpAuth.Location = new System.Drawing.Point(30, 370);
            this.grpAuth.Name = "grpAuth";
            this.grpAuth.Size = new System.Drawing.Size(640, 120);
            this.grpAuth.TabIndex = 4;
            this.grpAuth.TabStop = false;
            this.grpAuth.Text = "Xác thực";

            // chkWindowsAuth
            this.chkWindowsAuth.AutoSize = true;
            this.chkWindowsAuth.Checked = true;
            this.chkWindowsAuth.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkWindowsAuth.Location = new System.Drawing.Point(110, 25);
            this.chkWindowsAuth.Name = "chkWindowsAuth";
            this.chkWindowsAuth.Size = new System.Drawing.Size(200, 17);
            this.chkWindowsAuth.Text = "Windows Authentication";
            this.chkWindowsAuth.CheckedChanged += new System.EventHandler(this.chkWindowsAuth_CheckedChanged);

            // lblUsername
            this.lblUsername.AutoSize = true;
            this.lblUsername.Location = new System.Drawing.Point(20, 55);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(80, 13);
            this.lblUsername.Text = "Username:";

            // txtUsername
            this.txtUsername.Enabled = false;
            this.txtUsername.Location = new System.Drawing.Point(110, 52);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(300, 20);

            // lblPassword
            this.lblPassword.AutoSize = true;
            this.lblPassword.Location = new System.Drawing.Point(20, 85);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(80, 13);
            this.lblPassword.Text = "Password:";

            // txtPassword
            this.txtPassword.Enabled = false;
            this.txtPassword.Location = new System.Drawing.Point(110, 82);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = '*';
            this.txtPassword.Size = new System.Drawing.Size(300, 20);

            // lblStatus
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.lblStatus.Location = new System.Drawing.Point(30, 500);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(200, 15);
            this.lblStatus.Text = "Waiting for connection...";

            // btnTestConnection
            this.btnTestConnection.BackColor = System.Drawing.Color.FromArgb(23, 162, 184);
            this.btnTestConnection.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTestConnection.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.btnTestConnection.ForeColor = System.Drawing.Color.White;
            this.btnTestConnection.Location = new System.Drawing.Point(120, 530);
            this.btnTestConnection.Name = "btnTestConnection";
            this.btnTestConnection.Size = new System.Drawing.Size(150, 40);
            this.btnTestConnection.Text = "Kiểm tra kết nối";
            this.btnTestConnection.UseVisualStyleBackColor = false;
            this.btnTestConnection.Click += new System.EventHandler(this.btnTestConnection_Click);

            // btnLogin
            this.btnLogin.BackColor = System.Drawing.Color.FromArgb(40, 167, 69);
            this.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogin.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.btnLogin.ForeColor = System.Drawing.Color.White;
            this.btnLogin.Location = new System.Drawing.Point(290, 530);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(150, 40);
            this.btnLogin.Text = "ĐĂNG NHẬP";
            this.btnLogin.UseVisualStyleBackColor = false;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);

            // btnExit
            this.btnExit.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.btnExit.ForeColor = System.Drawing.Color.White;
            this.btnExit.Location = new System.Drawing.Point(460, 530);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(150, 40);
            this.btnExit.Text = "THOÁT";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);

            // frmDistributedLogin
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(700, 590);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnLogin);
            this.Controls.Add(this.btnTestConnection);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.grpAuth);
            this.Controls.Add(this.grpServer3);
            this.Controls.Add(this.grpServer2);
            this.Controls.Add(this.grpServer1);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frmDistributedLogin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Đăng nhập hệ thống phân tán";
            this.Load += new System.EventHandler(this.frmDistributedLogin_Load);
            this.grpServer1.ResumeLayout(false);
            this.grpServer1.PerformLayout();
            this.grpServer2.ResumeLayout(false);
            this.grpServer2.PerformLayout();
            this.grpServer3.ResumeLayout(false);
            this.grpServer3.PerformLayout();
            this.grpAuth.ResumeLayout(false);
            this.grpAuth.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}