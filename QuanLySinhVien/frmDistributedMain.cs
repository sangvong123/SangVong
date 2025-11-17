using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLySinhVien
{
    public partial class frmDistributedMain : Form
    {
        private DistributedSinhVienDAL sinhVienDAL;
        private string currentMSSV = "";
        private bool isAddMode = false;
        public frmDistributedMain()
        {
            InitializeComponent();
            sinhVienDAL = new DistributedSinhVienDAL();
        }

        private void frmDistributedMain_Load(object sender, EventArgs e)
        {
            try
            {
                LoadData();
                LoadComboBoxLop();
                SetButtonState(true);
                ClearInputFields();
                UpdateServerInfo();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khởi tạo form: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateServerInfo()
        {
            lblServerInfo.Text = "Kết nối: Server1 (K1) + Server2 (K2) + Server3 (Đăng ký)";
            lblServerInfo.ForeColor = Color.Green;
        }

        private void LoadData()
        {
            try
            {
                DataTable dt = sinhVienDAL.GetAllSinhVien();
                dgvSinhVien.DataSource = dt;

                // Định dạng các cột
                if (dgvSinhVien.Columns.Contains("mssv"))
                {
                    dgvSinhVien.Columns["mssv"].HeaderText = "Mã SV";
                    dgvSinhVien.Columns["mssv"].Width = 80;
                }
                if (dgvSinhVien.Columns.Contains("hoten"))
                {
                    dgvSinhVien.Columns["hoten"].HeaderText = "Họ tên";
                    dgvSinhVien.Columns["hoten"].Width = 150;
                }
                if (dgvSinhVien.Columns.Contains("phai"))
                {
                    dgvSinhVien.Columns["phai"].HeaderText = "Phái";
                    dgvSinhVien.Columns["phai"].Width = 60;
                }
                if (dgvSinhVien.Columns.Contains("ngaysinh"))
                {
                    dgvSinhVien.Columns["ngaysinh"].HeaderText = "Ngày sinh";
                    dgvSinhVien.Columns["ngaysinh"].Width = 100;
                    dgvSinhVien.Columns["ngaysinh"].DefaultCellStyle.Format = "dd/MM/yyyy";
                }
                if (dgvSinhVien.Columns.Contains("mslop"))
                {
                    dgvSinhVien.Columns["mslop"].HeaderText = "Mã lớp";
                    dgvSinhVien.Columns["mslop"].Width = 70;
                }
                if (dgvSinhVien.Columns.Contains("tenlop"))
                {
                    dgvSinhVien.Columns["tenlop"].HeaderText = "Tên lớp";
                    dgvSinhVien.Columns["tenlop"].Width = 120;
                }
                if (dgvSinhVien.Columns.Contains("khoa"))
                {
                    dgvSinhVien.Columns["khoa"].HeaderText = "Khoa";
                    dgvSinhVien.Columns["khoa"].Width = 80;
                }
                if (dgvSinhVien.Columns.Contains("hocbong"))
                {
                    dgvSinhVien.Columns["hocbong"].HeaderText = "Học bổng";
                    dgvSinhVien.Columns["hocbong"].Width = 100;
                    dgvSinhVien.Columns["hocbong"].DefaultCellStyle.Format = "N0";
                }

                lblTongSo.Text = $"Tổng số: {dt.Rows.Count} sinh viên (từ 3 server)";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu từ server phân tán: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadComboBoxLop()
        {
            try
            {
                DataTable dt = sinhVienDAL.GetAllLop();
                cboLop.DataSource = dt;
                cboLop.DisplayMember = "tenlop";
                cboLop.ValueMember = "mslop";
                cboLop.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách lớp: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearInputFields()
        {
            txtMSSV.Clear();
            txtHoTen.Clear();
            cboLop.SelectedIndex = -1;
            rdNam.Checked = true;
            dtpNgaySinh.Value = DateTime.Now.AddYears(-18);
            txtHocBong.Text = "0";
            currentMSSV = "";
            txtMSSV.ReadOnly = false;
        }

        private void SetButtonState(bool isViewMode)
        {
            btnThem.Enabled = isViewMode;
            btnSua.Enabled = isViewMode && !string.IsNullOrEmpty(currentMSSV);
            btnXoa.Enabled = isViewMode && !string.IsNullOrEmpty(currentMSSV);
            btnLuu.Enabled = !isViewMode;
            btnHuy.Enabled = !isViewMode;

            // Trong chế độ xem, cho phép chỉnh sửa các trường
            txtMSSV.ReadOnly = isViewMode;
            txtHoTen.ReadOnly = isViewMode;
            dtpNgaySinh.Enabled = !isViewMode;
            cboLop.Enabled = !isViewMode;
            txtHocBong.ReadOnly = isViewMode;
            rdNam.Enabled = !isViewMode;
            rdNu.Enabled = !isViewMode;

            dgvSinhVien.Enabled = isViewMode;
            btnTimKiem.Enabled = isViewMode;
            txtTimKiem.ReadOnly = !isViewMode;
            btnXemKhoa.Enabled = isViewMode;
            btnXemDiem.Enabled = isViewMode;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            isAddMode = true;
            ClearInputFields();
            SetButtonState(false);
            txtMSSV.ReadOnly = false;
            txtMSSV.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentMSSV))
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần sửa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            isAddMode = false;
            SetButtonState(false);
            txtMSSV.ReadOnly = true; 
            txtHoTen.Focus();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentMSSV))
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần xóa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa sinh viên {currentMSSV} - {txtHoTen.Text}?\n\n" +
                "Lưu ý: Không thể xóa sinh viên đã đăng ký môn học!",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    if (sinhVienDAL.DeleteSinhVien(currentMSSV))
                    {
                        MessageBox.Show("Xóa sinh viên thành công từ các server!", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadData();
                        ClearInputFields();
                        SetButtonState(true);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
                return;

            try
            {
                string mssv = txtMSSV.Text.Trim();
                string hoten = txtHoTen.Text.Trim();
                string phai = rdNam.Checked ? "Nam" : "Nữ";
                DateTime ngaysinh = dtpNgaySinh.Value;
                string mslop = cboLop.SelectedValue.ToString();
                decimal hocbong = decimal.Parse(txtHocBong.Text.Trim());

                // Xác định server đích
                string serverInfo = "";
                if (mslop == "L1" || mslop == "L2")
                    serverInfo = " (Server 1 - Khoa K1)";
                else if (mslop == "L3")
                    serverInfo = " (Server 2 - Khoa K2)";

                bool success = false;

                if (isAddMode) // Chế độ thêm mới
                {
                    success = sinhVienDAL.InsertSinhVien(mssv, hoten, phai, ngaysinh, mslop, hocbong);
                    if (success)
                    {
                        MessageBox.Show($"Thêm sinh viên thành công{serverInfo}!\n\n" +
                            $"Mã SV: {mssv}\n" +
                            $"Họ tên: {hoten}\n" +
                            $"Lớp: {cboLop.Text}",
                            "Thông báo",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                }
                else // Chế độ sửa
                {
                    success = sinhVienDAL.UpdateSinhVien(mssv, hoten, phai, ngaysinh, mslop, hocbong);
                    if (success)
                    {
                        MessageBox.Show($"Cập nhật sinh viên thành công{serverInfo}!\n\n" +
                            $"Mã SV: {mssv}\n" +
                            $"Họ tên: {hoten}",
                            "Thông báo",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                }

                if (success)
                {
                    LoadData();
                    ClearInputFields();
                    SetButtonState(true);
                    isAddMode = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            ClearInputFields();
            SetButtonState(true);
            isAddMode = false;
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string keyword = txtTimKiem.Text.Trim();

            if (string.IsNullOrEmpty(keyword))
            {
                LoadData();
                return;
            }

            try
            {
                DataTable dt = sinhVienDAL.SearchSinhVien(keyword);
                dgvSinhVien.DataSource = dt;

                if (dt.Rows.Count > 0)
                {
                    lblTongSo.Text = $"Tìm thấy: {dt.Rows.Count} sinh viên";
                    lblTongSo.ForeColor = Color.Green;
                }
                else
                {
                    lblTongSo.Text = "Không tìm thấy sinh viên nào!";
                    lblTongSo.ForeColor = Color.Red;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtTimKiem_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Khi nhấn Enter thì tự động tìm kiếm
            if (e.KeyChar == (char)Keys.Enter)
            {
                btnTimKiem_Click(sender, e);
                e.Handled = true; // Ngăn tiếng beep khi nhấn Enter
            }
        }

        private void dgvSinhVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                try
                {
                    DataGridViewRow row = dgvSinhVien.Rows[e.RowIndex];

                    currentMSSV = row.Cells["mssv"].Value.ToString();
                    txtMSSV.Text = currentMSSV;
                    txtHoTen.Text = row.Cells["hoten"].Value.ToString();

                    if (row.Cells["phai"].Value.ToString() == "Nam")
                        rdNam.Checked = true;
                    else
                        rdNu.Checked = true;

                    dtpNgaySinh.Value = Convert.ToDateTime(row.Cells["ngaysinh"].Value);
                    cboLop.SelectedValue = row.Cells["mslop"].Value.ToString();
                    txtHocBong.Text = row.Cells["hocbong"].Value.ToString();

                    // Cập nhật trạng thái nút
                    SetButtonState(true);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi hiển thị thông tin: " + ex.Message, "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private bool ValidateInput()
        {
            // Kiểm tra mã sinh viên
            if (string.IsNullOrWhiteSpace(txtMSSV.Text))
            {
                MessageBox.Show("Vui lòng nhập mã sinh viên!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMSSV.Focus();
                return false;
            }

            // Kiểm tra họ tên
            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Vui lòng nhập họ tên!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHoTen.Focus();
                return false;
            }

            // Kiểm tra lớp
            if (cboLop.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn lớp!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboLop.Focus();
                return false;
            }

            // Kiểm tra học bổng
            decimal hocbong;
            if (!decimal.TryParse(txtHocBong.Text.Trim(), out hocbong) || hocbong < 0)
            {
                MessageBox.Show("Học bổng phải là số không âm!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHocBong.Focus();
                txtHocBong.SelectAll();
                return false;
            }

            // Kiểm tra ngày sinh hợp lệ
            if (dtpNgaySinh.Value > DateTime.Now)
            {
                MessageBox.Show("Ngày sinh không được lớn hơn ngày hiện tại!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpNgaySinh.Focus();
                return false;
            }

            // Kiểm tra tuổi (ít nhất 15 tuổi)
            int tuoi = DateTime.Now.Year - dtpNgaySinh.Value.Year;
            if (tuoi < 15)
            {
                MessageBox.Show("Sinh viên phải từ 15 tuổi trở lên!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpNgaySinh.Focus();
                return false;
            }

            return true;
        }

        private void btnXemKhoa_Click(object sender, EventArgs e)
        {
            string mssv = txtMSSV.Text.Trim();

            if (string.IsNullOrEmpty(mssv))
            {
                MessageBox.Show("Vui lòng nhập hoặc chọn mã sinh viên!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMSSV.Focus();
                return;
            }

            try
            {
                string khoa = sinhVienDAL.GetKhoaSinhVien_PhanTan(mssv);

                if (khoa != null)
                {
                    string tenSV = string.IsNullOrEmpty(txtHoTen.Text) ? "" : $" - {txtHoTen.Text}";
                    MessageBox.Show($"Sinh viên: {mssv}{tenSV}\n" +
                                   $"Thuộc khoa: {khoa}\n\n" +
                                   $"(Truy vấn phân tán từ Server 1 và Server 2)",
                        "Thông tin khoa",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show($"Không tìm thấy sinh viên {mssv}!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXemDiem_Click(object sender, EventArgs e)
        {
            string mssv = txtMSSV.Text.Trim();

            if (string.IsNullOrEmpty(mssv))
            {
                MessageBox.Show("Vui lòng nhập hoặc chọn mã sinh viên!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMSSV.Focus();
                return;
            }

            try
            {
                DataTable dt = sinhVienDAL.GetDiemSinhVien_PhanTan(mssv);

                if (dt.Rows.Count > 0)
                {
                    frmXemDiem frmDiem = new frmXemDiem(mssv, dt);
                    frmDiem.Text = $"Xem điểm sinh viên {mssv} (từ Server 3)";
                    frmDiem.ShowDialog();
                }
                else
                {
                    MessageBox.Show($"Sinh viên {mssv} chưa đăng ký môn học nào!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn thoát?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}