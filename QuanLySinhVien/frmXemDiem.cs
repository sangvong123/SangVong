using System;
using System.Data;
using System.Windows.Forms;

namespace QuanLySinhVien
{
    public partial class frmXemDiem : Form
    {
        private string mssv;
        private DataTable dtDiem;

        public frmXemDiem(string mssv, DataTable dtDiem)
        {
            InitializeComponent();
            this.mssv = mssv;
            this.dtDiem = dtDiem;
        }

        private void frmXemDiem_Load(object sender, EventArgs e)
        {
            lblMSSV.Text = $"Mã sinh viên: {mssv}";
            dgvDiem.DataSource = dtDiem;

            // Đặt tên cột
            dgvDiem.Columns["mssv"].HeaderText = "Mã SV";
            dgvDiem.Columns["msmon"].HeaderText = "Mã môn";
            dgvDiem.Columns["diem1"].HeaderText = "Điểm lần 1";
            dgvDiem.Columns["diem2"].HeaderText = "Điểm lần 2";
            dgvDiem.Columns["diem3"].HeaderText = "Điểm lần 3";

            lblTongMon.Text = $"Tổng số môn: {dtDiem.Rows.Count}";
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }

}
