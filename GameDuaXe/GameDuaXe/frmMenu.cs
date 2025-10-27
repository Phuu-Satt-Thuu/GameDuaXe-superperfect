using System;
using System.Windows.Forms;

namespace GameDuaXe
{
    public partial class frmMenu : Form
    {
        public frmMenu()
        {
            InitializeComponent();
            lblChao.Text = $"Chào bạn, {frmDangNhap.TaiKhoan}";
        }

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
            frmGame frm = new frmGame();
            frm.ShowDialog();
        }

        private void btnBangXepHang_Click(object sender, EventArgs e)
        {
            frmRank frm = new frmRank();
            frm.ShowDialog();
        }

        private void btnHuongDan_Click(object sender, EventArgs e)
        {
            frmHelp frm = new frmHelp();
            frm.ShowDialog();
        }
    }
}
