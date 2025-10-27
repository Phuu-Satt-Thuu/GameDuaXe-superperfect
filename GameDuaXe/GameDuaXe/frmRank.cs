using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace GameDuaXe
{
    public partial class frmRank : Form
    {
        private class PlayerScore
        {
            public string TaiKhoan { get; set; }
            public int Diem { get; set; }
        }

        public frmRank()
        {
            InitializeComponent();
        }

        private void frmRank_Load(object sender, EventArgs e)
        {
            //Tải và hiển thị bảng xếp hạng ngay khi form được mở
            LoadRankings();
        }

        private void LoadRankings()
        {
            try
            {
                List<PlayerScore> top10 = LayDuLieuTuFile();

                if (top10.Count > 0)
                {
                    dgvRank.DataSource = top10; //Tức là chỉ lấy top 10, không lấy hơn

                    //Đổi tên tiêu đề cột cũ
                    dgvRank.Columns["TaiKhoan"].HeaderText = "Người chơi";
                    dgvRank.Columns["Diem"].HeaderText = "Điểm số";

                    //1. Tạo một cột mới
                    DataGridViewTextBoxColumn sttColumn = new DataGridViewTextBoxColumn();
                    sttColumn.Name = "STT";
                    sttColumn.HeaderText = "Hạng"; //Hoặc bạn có thể để là "STT"
                    sttColumn.Width = 60; //Set độ rộng cột cho đẹp

                    //2. Chèn cột mới này vào vị trí đầu tiên (vị trí 0)
                    dgvRank.Columns.Insert(0, sttColumn);

                    //3. Dùng vòng lặp để điền số thứ tự vào từng dòng
                    foreach (DataGridViewRow row in dgvRank.Rows)
                    {
                        //row.Index là số thứ tự của dòng (bắt đầu từ 0) nên ta cộng thêm 1 để bắt đầu từ 1
                        row.Cells["STT"].Value = row.Index + 1;
                    }
                }
                else
                {
                    MessageBox.Show("Chưa có dữ liệu để hiển thị bảng xếp hạng.", "Thông báo");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải bảng xếp hạng: " + ex.Message, "Lỗi File");
            }
        }

        private List<PlayerScore> LayDuLieuTuFile()
        {
            var danhSachNguoiChoi = new List<PlayerScore>();
            string filePath = "accounts.txt";

            if (File.Exists(filePath))
            {
                string[] allLines = File.ReadAllLines(filePath);
                foreach (string line in allLines)
                {
                    string[] parts = line.Split('|');
                    if (parts.Length == 3 && int.TryParse(parts[2], out int diemSo))
                    {
                        danhSachNguoiChoi.Add(new PlayerScore
                        {
                            TaiKhoan = parts[0],
                            Diem = diemSo
                        });
                    }
                }
            }
            //Sắp xếp và lấy 10 người cao nhất
            return danhSachNguoiChoi.OrderByDescending(p => p.Diem).Take(10).ToList();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close(); //Đóng form bảng xếp hạng
        }
    }
}
