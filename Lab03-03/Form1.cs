using System;
using System.Windows.Forms;

namespace Lab03_03
{
    public partial class frmQuanLySinhVien : Form
    {
        public frmQuanLySinhVien()
        {
            InitializeComponent();
        }

        // ================== MỞ FORM THÊM SINH VIÊN ==================
        private void MoFormThemSinhVien()
        {
            frmThemSinhVien f = new frmThemSinhVien();
            f.MdiParent = this;

            // ===== GÁN DELEGATE NHẬN DỮ LIỆU TỪ FORM 2 =====
            f.OnAddStudent = (ma, ten, khoa, diem) =>
            {
                // 1. Kiểm tra trùng mã sinh viên
                foreach (DataGridViewRow row in dgvSinhVien.Rows)
                {
                    if (row.Cells["colMaSV"].Value != null &&
                        row.Cells["colMaSV"].Value.ToString() == ma)
                    {
                        MessageBox.Show(
                            "Mã sinh viên đã tồn tại!",
                            "Trùng mã",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );
                        return;
                    }
                }

                // 2. Thêm sinh viên vào DataGridView
                int stt = dgvSinhVien.Rows.Count + 1;
                dgvSinhVien.Rows.Add(stt, ma, ten, khoa, diem);
            };

            f.Show();
        }

        // ================== MENU THÊM MỚI ==================
        private void mnuThemMoi_Click(object sender, EventArgs e)
        {
            MoFormThemSinhVien();
        }

        // ================== TOOLSTRIP THÊM MỚI ==================
        private void btnThemMoi_Click(object sender, EventArgs e)
        {
            MoFormThemSinhVien();
        }

        // ================== TÌM KIẾM THEO TÊN ==================
        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dgvSinhVien.Rows)
            {
                if (row.Cells["colTenSV"].Value != null)
                {
                    row.Visible = row.Cells["colTenSV"]
                        .Value.ToString()
                        .ToLower()
                        .Contains(txtTimKiem.Text.ToLower());
                }
            }
        }

        // ================== MENU THOÁT ==================
        private void mnuThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // ================== LOAD FORM ==================
        private void frmQuanLySinhVien_Load(object sender, EventArgs e)
        {
            // Không cần code gì thêm
        }
    }
}
