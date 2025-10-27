using System;
using System.Drawing;
using System.IO;
using System.Media;
using System.Windows.Forms;
using WMPLib;

namespace GameDuaXe
{
    public partial class frmGame : Form
    {
        int roadSpeed;
        int trafficSpeed;
        int playerSpeed = 15;
        int score;
        int carImage;
        private Image heart;
        private Image lifeIconImage;
        private int lives = 3;  //Xe của người chơi sẽ có sẵn 3 mạng
        int nitroEnergy = 0; //Năng lượng nitro hiện tại, bắt đầu từ 0
        bool isNitroActive = false; //Trạng thái kích hoạt nitro
        int originalRoadSpeed; //Lưu tốc độ đường gốc
        int originalTrafficSpeed; //Lưu tốc độ xe cộ gốc
        int originalPlayerSpeed; //Lưu tốc độ người chơi gốc
        Random rand = new Random();
        Random carPosition = new Random();
        bool goleft, goright;
        private bool isMuted = false;
        WindowsMediaPlayer backgroundMusic;
        SoundPlayer bonusSound;
        SoundPlayer carHitSound;
        SoundPlayer gameOverSound;
        public frmGame()
        {
            InitializeComponent();
        }

        private void keyisup(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left)
            {
                goleft = false;
            }
            if (e.KeyCode == Keys.Right)
            {
                goright = false;
            }
        }

        private void keyisdown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left)
            {
                goleft = true;
            }
            if (e.KeyCode == Keys.Right)
            {
                goright = true;
            }
            if (e.KeyCode == Keys.Space && nitroEnergy == 100 && !isNitroActive)
            {
                ActivateNitro();
            }
        }

        private void ActivateNitro()
        {
            isNitroActive = true;

            //Lưu lại tốc độ hiện tại
            originalRoadSpeed = roadSpeed;
            originalTrafficSpeed = trafficSpeed;
            originalPlayerSpeed = playerSpeed;

            //Tăng tốc đột ngột
            roadSpeed = 55;
            trafficSpeed = 55; //Giảm tốc độ xe cộ để cảm giác vượt qua chúng
            playerSpeed = 55;
        }

        private void DeactivateNitro()
        {
            isNitroActive = false;

            //Phục hồi lại tốc độ ban đầu
            roadSpeed = originalRoadSpeed;
            trafficSpeed = originalTrafficSpeed;
            playerSpeed = originalPlayerSpeed;

            //Đảm bảo năng lượng về 0
            nitroEnergy = 0;
            prgNangLuong.Value = 0;
        }

        private void gameTimerEvent(object sender, EventArgs e)
        {
            if (goleft == true && player.Left > 10)
            {
                player.Left -= playerSpeed;
            }
            if (goright == true && player.Left < 415)
            {
                player.Left += playerSpeed;
            }

            roadTrack1.Top += roadSpeed;
            roadTrack2.Top += roadSpeed;

            if (roadTrack2.Top > 519)
            {
                roadTrack2.Top = -519;
            }
            if (roadTrack1.Top > 519)
            {
                roadTrack1.Top = -519;
            }

            AI1.Top += trafficSpeed;
            AI2.Top += trafficSpeed;
            AI3.Top += trafficSpeed;

            if (AI1.Top > 530)
            {
                changeAIcars(AI1);
            }

            if (AI2.Top > 530)
            {
                changeAIcars(AI2);
            }

            if (AI3.Top > 530)
            {
                changeAIcars(AI3);
            }
            bonus.Top += trafficSpeed;

            if (bonus.Top > 530)
            {
                ResetBonus();
            }

            if (player.Bounds.IntersectsWith(bonus.Bounds))
            {
                if (!isMuted && bonusSound != null)
                {
                    bonusSound.Play();
                }
                nitroEnergy = Math.Min(100, nitroEnergy + 20);
                prgNangLuong.Value = nitroEnergy;
                ResetBonus();
            }

            if (isNitroActive)
            {
                nitroEnergy -= 2; //Giảm 2 năng lượng mỗi tick
                prgNangLuong.Value = nitroEnergy;

                if (nitroEnergy <= 0)
                {
                    DeactivateNitro();
                }
            }

            if (player.Bounds.IntersectsWith(AI1.Bounds) || player.Bounds.IntersectsWith(AI2.Bounds) || player.Bounds.IntersectsWith(AI3.Bounds))
            {
                if (isNitroActive)
                {
                    //Nếu đang nitro, không mất mạng.
                    score += 50; //Thưởng điểm vì phá xe địch

                    //Tạo lại chiếc xe AI vừa va chạm
                    if (player.Bounds.IntersectsWith(AI1.Bounds)) changeAIcars(AI1);
                    if (player.Bounds.IntersectsWith(AI2.Bounds)) changeAIcars(AI2);
                    if (player.Bounds.IntersectsWith(AI3.Bounds)) changeAIcars(AI3);
                }
                else
                {
                    if (!isMuted && carHitSound != null)
                    {
                        carHitSound.Play();
                    }
                    lives--;
                    if (lives > 0)
                    {
                        gameTimer.Stop();
                        MessageBox.Show("Bạn còn " + lives + " mạng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ResetAfterHit();
                        gameTimer.Start();
                    }
                    else
                    {
                        gameOver();
                    }
                }
            }
            if (!isNitroActive)
            {
                if (score >= 0 && score < 5000)
                {
                    award.Image = Properties.Resources.result_gameover;
                }

                if (score >= 5000 && score < 10000)
                {
                    award.Image = Properties.Resources.bronze;
                    roadSpeed = 20;
                    trafficSpeed = 25;
                }

                if (score >= 10000 && score < 20000)
                {
                    award.Image = Properties.Resources.silver;
                    roadSpeed = 25;
                    trafficSpeed = 30;
                }

                if (score >= 20000)
                {
                    award.Image = Properties.Resources.gold;
                    trafficSpeed = 30;
                    roadSpeed = 35;
                }
            }
            if (isNitroActive)
            {
                score += 25;
            }
            else
            {
                score += 1;
            }
            panel2.Invalidate();
        }
        private void changeAIcars(PictureBox tempCar)
        {
            carImage = rand.Next(1, 9);
            switch (carImage)
            {
                case 1:
                    tempCar.Image = Properties.Resources.ambulance;
                    break;
                case 2:
                    tempCar.Image = Properties.Resources.carGreen;
                    break;
                case 3:
                    tempCar.Image = Properties.Resources.carGrey;
                    break;
                case 4:
                    tempCar.Image = Properties.Resources.carOrange;
                    break;
                case 5:
                    tempCar.Image = Properties.Resources.carPink;
                    break;
                case 6:
                    tempCar.Image = Properties.Resources.CarRed;
                    break;
                case 7:
                    tempCar.Image = Properties.Resources.carYellow;
                    break;
                case 8:
                    tempCar.Image = Properties.Resources.TruckBlue;
                    break;
                case 9:
                    tempCar.Image = Properties.Resources.TruckWhite;
                    break;
            }

            bool overlap;
            do
            {
                overlap = false;

                tempCar.Top = carPosition.Next(100, 1000) * -1;

                string tag = (string)tempCar.Tag;

                if (tag == "carLeft")
                {
                    tempCar.Left = carPosition.Next(5, 112);
                }
                else if (tag == "carMiddle")
                {
                    tempCar.Left = carPosition.Next(145, 267);
                }
                else if (tag == "carRight")
                {
                    tempCar.Left = carPosition.Next(300, 422);
                }

                if (tempCar.Bounds.IntersectsWith(AI1.Bounds) && tempCar != AI1) overlap = true;
                if (tempCar.Bounds.IntersectsWith(AI2.Bounds) && tempCar != AI2) overlap = true;
                if (tempCar.Bounds.IntersectsWith(AI3.Bounds) && tempCar != AI3) overlap = true;
                if (tempCar.Bounds.IntersectsWith(bonus.Bounds)) overlap = true;

            } while (overlap);
        }
        

        private void ResetBonus()
        {
            bool overlap;
            do
            {
                overlap = false;
                int x;
                int y = rand.Next(22, 1000) * -1;
                int laneChoice = rand.Next(0, 1);

                if (laneChoice == 0)
                {
                    x = rand.Next(113, 144);
                }
                else
                {
                    x = rand.Next(268, 299);
                }
                bonus.Location = new Point(x, y);

                if (bonus.Bounds.IntersectsWith(player.Bounds)) overlap = true;
                if (bonus.Bounds.IntersectsWith(AI1.Bounds)) overlap = true;
                if (bonus.Bounds.IntersectsWith(AI2.Bounds)) overlap = true;
                if (bonus.Bounds.IntersectsWith(AI3.Bounds)) overlap = true;

            } while (overlap);
        }
        private void gameOver()
        {
            if (backgroundMusic != null)
            {
                backgroundMusic.controls.stop();
            }
            if (!isMuted && gameOverSound != null)
            {
                gameOverSound.Play();
            }
            gameTimer.Stop();
            explosion.Visible = true;
            player.Controls.Add(explosion);
            explosion.Location = new Point(-8, 5);
            explosion.BackColor = Color.Transparent;

            award.Visible = true;
            award.BringToFront();
            btnStart.Enabled = true;

            try
            {
                string filePath = "accounts.txt";
                if (File.Exists(filePath))
                {
                    string[] allLines = File.ReadAllLines(filePath);
                    bool daCapNhat = false;

                    //Dùng vòng lặp for để có thể sửa trực tiếp phần tử trong mảng allLines
                    for (int i = 0; i < allLines.Length; i++)
                    {
                        string[] parts = allLines[i].Split('|');
                        //Tìm đúng dòng của người chơi hiện tại
                        if (parts.Length == 3 && parts[0] == frmDangNhap.TaiKhoan)
                        {
                            //Lấy điểm cũ từ file
                            int.TryParse(parts[2], out int diemCu);

                            //So sánh và chỉ cập nhật nếu điểm mới cao hơn
                            if (score > diemCu)
                            {
                                //Tạo lại dòng mới với điểm số đã được cập nhật
                                allLines[i] = $"{parts[0]}|{parts[1]}|{score}";
                                daCapNhat = true;
                                MessageBox.Show($"Chúc mừng bạn đã đạt kỷ lục mới: {score} điểm!", "Kỷ lục mới!");
                            }
                            break; //Tìm thấy người chơi rồi, không cần tìm nữa
                        }
                    }

                    //Nếu có sự thay đổi về điểm số, ghi đè toàn bộ file với dữ liệu mới
                    if (daCapNhat)
                    {
                        File.WriteAllLines(filePath, allLines);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Có lỗi khi cập nhật điểm số: " + ex.Message, "Lỗi File");
            }

            DialogResult result = MessageBox.Show("Bạn có muốn chơi lại không?", "GAME OVER", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                
            }
            else
            {
                this.Close();
            }
        }



        private void restartGame(object sender, EventArgs e)
        {
            ResetGame();
        }

        

        private void ResetGame()
        {
            if (backgroundMusic != null)
            {
                backgroundMusic.controls.play();
            }
            btnStart.Enabled = false;
            explosion.Visible = false;
            award.Visible = false;
            goleft = false;
            goright = false;
            score = 0;
            lives = 3;
            panel2.Invalidate();
            award.Image = Properties.Resources.bronze;

            roadSpeed = 15;
            trafficSpeed = 15;
            playerSpeed = 15;

            isNitroActive = false;
            nitroEnergy = 0;
            prgNangLuong.Maximum = 100; //Thiết lập giá trị max cho progress bar
            prgNangLuong.Value = 0;     //Đưa giá trị về 0

            changeAIcars(AI1);
            changeAIcars(AI2);
            changeAIcars(AI3);

            gameTimer.Start();
        }

        private void frmGame_Load(object sender, EventArgs e)
        {
            typeof(Panel).InvokeMember("DoubleBuffered",
            System.Reflection.BindingFlags.SetProperty |
            System.Reflection.BindingFlags.Instance |
            System.Reflection.BindingFlags.NonPublic,
            null, panel2, new object[] { true });
            heart = Image.FromFile("heart.png");
            int iconWidth = 22;
            int iconHeight = 22;
            lifeIconImage = new Bitmap(heart, new Size(iconWidth, iconHeight));
            backgroundMusic = new WindowsMediaPlayer();
            backgroundMusic.URL = "nhacnen.mp3";
            backgroundMusic.settings.setMode("loop", true);
            backgroundMusic.controls.play();
            try
            {
                bonusSound = new SoundPlayer("bonus.wav");
                carHitSound = new SoundPlayer("carhit.wav");
                gameOverSound = new SoundPlayer("gameover.wav");
                bonusSound.Load();
                carHitSound.Load();
                gameOverSound.Load();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải file .wav: " + ex.Message, "Lỗi Âm Thanh");
            }
        }

        

        private void panel2_Paint(object sender, PaintEventArgs e)
        {
            //Lấy đối tượng Graphics để bắt đầu vẽ
            Graphics g = e.Graphics;

            //Vị trí bắt đầu vẽ trái tim đầu tiên (chỉnh cho vừa game của bạn)
            int startX = 3;
            int startY = 93;
            int padding = 5; //Khoảng cách giữa các trái tim

            //Dùng vòng lặp for để vẽ số trái tim = số mạng
            for (int i = 0; i < lives; i++)
            {
                //Kiểm tra để chắc chắn ảnh đã được nạp
                if (lifeIconImage != null)
                {
                    //Tính toán vị trí X cho mỗi trái tim
                    int currentX = startX + i * (lifeIconImage.Width + padding);

                    //Vẽ ảnh trái tim lên màn hình tại vị trí đã tính
                    g.DrawImage(lifeIconImage, currentX, startY);
                }
            }
            string scoreText = "Score: " + score;
            Font scoreFont = new Font("Arial", 16, FontStyle.Bold); //Font chữ, cỡ 16, in đậm
            Brush scoreBrush = Brushes.Black;
            Point scorePosition = new Point(3, 43); //Vị trí vẽ ở góc trên bên trái (X=10, Y=10)

            //Dùng lệnh DrawString để vẽ chữ lên màn hình
            g.DrawString(scoreText, scoreFont, scoreBrush, scorePosition);
        }

        private void frmGame_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (backgroundMusic != null)
            {
                backgroundMusic.controls.stop();
            }
        }

        private void ResetAfterHit()
        {
            goleft = false;
            goright = false;
            changeAIcars(AI1);
            changeAIcars(AI2);
            changeAIcars(AI3);
            ResetBonus();
        }
    }
}
