using System;
using System.Windows.Forms;

namespace Lab03_03
{
    public partial class frmThemSinhVien : Form
    {
        // ================== DELEGATE ==================
        public delegate void AddStudentDelegate(
            string maSV,
            string tenSV,
            string khoa,
            double diem
        );

        public AddStudentDelegate OnAddStudent;

        // ================== CONSTRUCTOR ==================
        public frmThemSinhVien()
        {
            InitializeComponent();
        }

        // ================== LOAD FORM ==================
        private void frmThemSinhVien_Load(object sender, EventArgs e)
        {
            cboKhoa.Items.Add("Công nghệ thông tin");
            cboKhoa.Items.Add("Ngôn ngữ Anh");
            cboKhoa.Items.Add("Quản trị kinh doanh");
            cboKhoa.SelectedIndex = 0;

            cboKhoa.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        // ================== NÚT THÊM MỚI ==================
        private void btnThemMoi_Click(object sender, EventArgs e)
        {
            // 1. Bắt buộc nhập
            if (string.IsNullOrWhiteSpace(txtMaSV.Text) ||
                string.IsNullOrWhiteSpace(txtTenSV.Text) ||
                string.IsNullOrWhiteSpace(txtDiem.Text))
            {
                MessageBox.Show(
                    "Vui lòng nhập đầy đủ Mã SV, Tên SV và Điểm",
                    "Thiếu thông tin",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            // 2. Kiểm tra điểm
            if (!double.TryParse(txtDiem.Text, out double diem) ||
                diem < 0 || diem > 10)
            {
                MessageBox.Show(
                    "Điểm phải nằm trong khoảng từ 0 đến 10",
                    "Sai dữ liệu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return;
            }

            // 3. Gửi dữ liệu về Form chính
            OnAddStudent?.Invoke(
                txtMaSV.Text.Trim(),
                txtTenSV.Text.Trim(),
                cboKhoa.Text,
                diem
            );

            this.Close();
        }

        // ================== NÚT THOÁT ==================
        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
