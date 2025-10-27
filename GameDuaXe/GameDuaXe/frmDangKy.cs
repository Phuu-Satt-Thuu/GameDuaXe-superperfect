using System;
using System.Windows.Forms;
using System.IO;

namespace GameDuaXe
{
    public partial class frmDangKy : Form
    {
        private const string FilePath = "accounts.txt";

        public frmDangKy()
        {
            InitializeComponent();
        }

        private void btnDangKy_Click(object sender, EventArgs e)
        {
            string taiKhoan = txtTaiKhoan.Text;
            string matKhau = txtMatKhau.Text;

            //Kiểm tra thông tin nhập
            if (string.IsNullOrWhiteSpace(taiKhoan) || string.IsNullOrWhiteSpace(matKhau))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tài khoản và mật khẩu.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                //Bước 1: Kiểm tra tài khoản đã tồn tại chưa
                if (File.Exists(FilePath))
                {
                    string[] allLines = File.ReadAllLines(FilePath);
                    foreach (string line in allLines)
                    {
                        string[] parts = line.Split('|');
                        if (parts.Length > 0 && parts[0].Equals(taiKhoan, StringComparison.OrdinalIgnoreCase))
                        {
                            MessageBox.Show("Tài khoản này đã tồn tại. Vui lòng chọn tên khác.", "Trùng tài khoản", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }
                }

                //Bước 2: Nếu không trùng, ghi tài khoản mới vào file
                string newLine = $"{taiKhoan}|{matKhau}|0" + Environment.NewLine;

                //File.AppendAllText sẽ tự tạo file nếu nó chưa tồn tại
                File.AppendAllText(FilePath, newLine);

                MessageBox.Show("Đăng ký thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close(); //Đóng form đăng ký sau khi thành công
            }
            catch (Exception ex)
            {
                MessageBox.Show("Đã có lỗi xảy ra khi xử lý file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
