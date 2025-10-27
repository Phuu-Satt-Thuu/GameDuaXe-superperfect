using System;
using System.Windows.Forms;
using System.IO;

namespace GameDuaXe
{
    public partial class frmDangNhap : Form
    {
        public frmDangNhap()
        {
            InitializeComponent();
        }
        public static string TaiKhoan;
        public static string MatKhau;
        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn thoát?", "Xác nhận thoát", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Nếu chọn Yes thì thoát hẳn chương trình
                Application.Exit();
            }
            else
            {

            }
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            // Lấy thông tin từ TextBox
            string taiKhoanNhap = txtTenDangNhap.Text;
            string matKhauNhap = txtMatKhau.Text;

            // Kiểm tra đầu vào
            if (string.IsNullOrWhiteSpace(taiKhoanNhap))
            {
                MessageBox.Show("Chưa nhập tên đăng nhập");
                txtTenDangNhap.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(matKhauNhap))
            {
                MessageBox.Show("Chưa nhập mật khẩu");
                txtMatKhau.Focus();
                return;
            }

            try
            {
                // Kiểm tra file có tồn tại không
                if (!File.Exists("accounts.txt"))
                {
                    MessageBox.Show("Sai thông tin đăng nhập hoặc mật khẩu.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Đọc tất cả các dòng trong file
                string[] allLines = File.ReadAllLines("accounts.txt");
                bool dangNhapThanhCong = false;

                // Duyệt qua từng dòng để tìm tài khoản khớp
                foreach (string line in allLines)
                {
                    string[] parts = line.Split('|');

                    // So sánh tài khoản và mật khẩu (phải có 2 phần và cả 2 phải khớp)
                    if (parts.Length == 3 && parts[0] == taiKhoanNhap && parts[1] == matKhauNhap)
                    {
                        dangNhapThanhCong = true;
                        break; // Tìm thấy rồi, không cần tìm nữa
                    }
                }

                // Xử lý kết quả đăng nhập
                if (dangNhapThanhCong)
                {
                    MessageBox.Show("Đăng nhập thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Lưu lại tài khoản để dùng ở các form khác
                    TaiKhoan = taiKhoanNhap;

                    this.Hide();
                    frmMenu frm = new frmMenu();
                    frm.ShowDialog();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Sai thông tin đăng nhập hoặc mật khẩu.", "Thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtTenDangNhap.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Đã có lỗi xảy ra khi đọc file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDangKy_Click(object sender, EventArgs e)
        {
            frmDangKy frm = new frmDangKy();
            frm.ShowDialog();
        }
    }
}
