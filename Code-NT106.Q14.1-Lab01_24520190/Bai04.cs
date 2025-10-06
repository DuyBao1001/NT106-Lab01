using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Code_NT106.Q14._1_Lab01_24520190
{
    public partial class Bai04 : Form
    {
        private Dictionary<string, Dictionary<int, List<string>>> soldSeats = new Dictionary<string, Dictionary<int, List<string>>>();

        public Bai04()
        {
            InitializeComponent();

            if (comboBox1.Items.Count == 0)
            {
                foreach (var movie in movies)
                {
                    comboBox1.Items.Add(movie.Key);
                }
            }

            for (int i = 1; i <= 15; i++)
            {
                Button seatButton = this.Controls.Find($"button{i}", true).FirstOrDefault() as Button;
                if (seatButton != null)
                {
                    seatButton.Click += SeatButton_Click;
                    seatButton.BackColor = Color.LightGray;
                    seatButton.Enabled = true;
                }
            }

            InitializeSoldSeats();

            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            comboBox2.SelectedIndexChanged += comboBox2_SelectedIndexChanged;
        }

        private void InitializeSoldSeats()
        {
            foreach (var movie in movies)
            {
                string movieName = movie.Key;
                soldSeats[movieName] = new Dictionary<int, List<string>>();

                foreach (int room in movie.Value.room)
                {
                    soldSeats[movieName][room] = new List<string>();
                }
            }
        }

        Dictionary<string, (int price, List<int> room)> movies =
            new Dictionary<string, (int, List<int>)>
            {
                {"Đào, phở và piano", (45000, new List<int> {1, 2, 3}) },
                {"Mai", (100000, new List<int> {2, 3}) },
                {"Gặp lại chị bầu", (70000, new List<int> {1}) },
                {"Tarot", (90000, new List<int> {3}) },
            };

        Dictionary<string, List<string>> seatTypes = new Dictionary<string, List<string>>
        {
            {"Vớt", new List<string> {"A1", "A5", "C1", "C5"}},
            {"Thường", new List<string> {"A2", "A3", "A4", "C2", "C3", "C4"}},
            {"VIP", new List<string> {"B2", "B3", "B4"}}
        };

        Dictionary<string, double> priceFactors = new Dictionary<string, double>
        {
            { "Vớt", 0.25 },
            { "Thường", 1.0 },
            { "VIP", 2.0 }
        };

        private void SeatButton_Click(object sender, EventArgs e)
        {
            Button selectedButton = sender as Button;
            if (selectedButton == null) return;

            if (comboBox1.SelectedItem == null || comboBox2.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn phim và phòng chiếu trước khi chọn ghế!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string selectedMovie = comboBox1.SelectedItem.ToString();
            int selectedRoom = int.Parse(comboBox2.SelectedItem.ToString());
            string seatName = GetSeatLabel(selectedButton);

            if (IsSeatSold(selectedMovie, selectedRoom, seatName))
            {
                MessageBox.Show("Ghế này đã được bán. Vui lòng chọn ghế khác!",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (selectedButton.BackColor == Color.LightGray)
            {
                selectedButton.BackColor = Color.Yellow;
            }
            else if (selectedButton.BackColor == Color.Yellow)
            {
                selectedButton.BackColor = Color.LightGray;
            }
        }

        private bool IsSeatSold(string movie, int room, string seatName)
        {
            if (soldSeats.ContainsKey(movie) && soldSeats[movie].ContainsKey(room))
            {
                return soldSeats[movie][room].Contains(seatName);
            }
            return false;
        }

        private void UpdateSeatStatus(string movie, int room)
        {
            for (int i = 1; i <= 15; i++)
            {
                Button seatButton = this.Controls.Find($"button{i}", true).FirstOrDefault() as Button;
                if (seatButton != null)
                {
                    string seatName = GetSeatLabel(seatButton);

                    if (IsSeatSold(movie, room, seatName))
                    {
                        seatButton.BackColor = Color.Red;
                        seatButton.Enabled = false;
                    }
                    else
                    {
                        seatButton.BackColor = Color.LightGray;
                        seatButton.Enabled = true;
                    }
                }
            }
        }

        private Button FindSeatButton(string seatName)
        {
            for (int i = 1; i <= 15; i++)
            {
                Button seatButton = this.Controls.Find($"button{i}", true).FirstOrDefault() as Button;
                if (seatButton != null && GetSeatLabel(seatButton) == seatName)
                {
                    return seatButton;
                }
            }
            return null;
        }

        private string GetSeatType(string seatName)
        {
            foreach (var entry in seatTypes)
            {
                string type = entry.Key;
                List<string> seats = entry.Value;

                if (seats.Contains(seatName))
                {
                    return type;
                }
            }
            return "";
        }

        private string GetSeatLabel(Button seat)
        {
            int buttonNumber = int.Parse(seat.Name.Replace("button", ""));

            string row = "";
            if (buttonNumber <= 5) // button1-5: Hàng A
                row = "A";
            else if (buttonNumber <= 10) // button6-10: Hàng B
                row = "B";
            else // button11-15: Hàng C
                row = "C";

            return row + seat.Text;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            comboBox2.Items.Clear();
            comboBox2.Text = "";

            if (comboBox1.SelectedItem != null)
            {
                string selectedMovie = comboBox1.SelectedItem.ToString();

                if (movies.ContainsKey(selectedMovie))
                {
                    var movieData = movies[selectedMovie];

                    foreach (int roomNumber in movieData.room)
                    {
                        comboBox2.Items.Add(roomNumber.ToString());
                    }
                }
            }

            // Reset ghế khi đổi phim
            UpdateSeatStatusForCurrentSelection();
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Cập nhật trạng thái ghế khi đổi phòng
            UpdateSeatStatusForCurrentSelection();
        }

        private void UpdateSeatStatusForCurrentSelection()
        {
            if (comboBox1.SelectedItem != null && comboBox2.SelectedItem != null)
            {
                string selectedMovie = comboBox1.SelectedItem.ToString();
                int selectedRoom = int.Parse(comboBox2.SelectedItem.ToString());
                UpdateSeatStatus(selectedMovie, selectedRoom);
            }
        }

        private void button18_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) || comboBox1.SelectedItem == null || comboBox2.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Họ tên, chọn Phim và Phòng chiếu.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string selectedMovie = comboBox1.SelectedItem.ToString();
            int selectedRoom = int.Parse(comboBox2.SelectedItem.ToString());

            int basePrice = movies[selectedMovie].price;
            double totalPrice = 0;

            List<Button> selectedSeats = new List<Button>();
            for (int i = 1; i <= 15; i++)
            {
                Button seatButton = this.Controls.Find($"button{i}", true).FirstOrDefault() as Button;
                if (seatButton != null && seatButton.BackColor == Color.Yellow)
                {
                    selectedSeats.Add(seatButton);
                }
            }

            if (selectedSeats.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn ít nhất một ghế.", "Lỗi Chọn Ghế", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox2.Text = "";
                return;
            }

            foreach (Button seat in selectedSeats)
            {
                string seatName = GetSeatLabel(seat);
                string seatType = GetSeatType(seatName);

                if (priceFactors.ContainsKey(seatType))
                {
                    double factor = priceFactors[seatType];
                    double seatPrice = basePrice * factor;
                    totalPrice += seatPrice;
                }
            }
            textBox2.Text = totalPrice.ToString("N0") + " VNĐ";
        }

        private void button16_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) || comboBox1.SelectedItem == null || comboBox2.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Họ tên, chọn Phim và Phòng chiếu.", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string selectedMovie = comboBox1.SelectedItem.ToString();
            int selectedRoom = int.Parse(comboBox2.SelectedItem.ToString());

            int basePrice = movies[selectedMovie].price;
            double totalPrice = 0;

            List<Button> selectedSeats = new List<Button>();
            for (int i = 1; i <= 15; i++)
            {
                Button seatButton = this.Controls.Find($"button{i}", true).FirstOrDefault() as Button;
                if (seatButton != null && seatButton.BackColor == Color.Yellow)
                {
                    selectedSeats.Add(seatButton);
                }
            }

            if (selectedSeats.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn ít nhất một ghế.", "Lỗi Chọn Ghế", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            List<string> seatDetails = new List<string>();
            List<string> soldSeatNames = new List<string>();

            foreach (Button seat in selectedSeats)
            {
                string seatName = GetSeatLabel(seat);
                string seatType = GetSeatType(seatName);

                if (priceFactors.ContainsKey(seatType))
                {
                    double factor = priceFactors[seatType];
                    double seatPrice = basePrice * factor;
                    totalPrice += seatPrice;
                    seatDetails.Add($"{seatName} ({seatType}): {seatPrice:N0} VNĐ");
                    soldSeatNames.Add(seatName);
                }
            }

            // Xác nhận mua vé
            DialogResult result = MessageBox.Show(
                $"Bạn có chắc muốn mua {selectedSeats.Count} vé?\n\n" +
                $"Khách hàng: {textBox1.Text}\n" +
                $"Phim: {selectedMovie}\n" +
                $"Phòng: {selectedRoom}\n" +
                $"Tổng tiền: {totalPrice:N0} VNĐ",
                "Xác nhận mua vé",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Thêm ghế vào danh sách đã bán
                foreach (string seatName in soldSeatNames)
                {
                    if (!soldSeats[selectedMovie][selectedRoom].Contains(seatName))
                    {
                        soldSeats[selectedMovie][selectedRoom].Add(seatName);
                    }
                }

                // Đánh dấu ghế đã bán
                foreach (Button seat in selectedSeats)
                {
                    seat.BackColor = Color.Red;
                    seat.Enabled = false;
                }

                textBox2.Text = totalPrice.ToString("N0") + " VNĐ";

                string seatInfo = string.Join("\n", seatDetails);
                MessageBox.Show($"MUA VÉ THÀNH CÔNG!\n\n" +
                              $"Khách hàng: {textBox1.Text}\n" +
                              $"Phim: {selectedMovie}\n" +
                              $"Phòng: {selectedRoom}\n" +
                              $"Số vé: {selectedSeats.Count}\n" +
                              $"Chi tiết:\n{seatInfo}\n" +
                              $"Tổng tiền: {textBox2.Text}",
                    "Thành công",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        private void button17_Click(object sender, EventArgs e)
        {
            // Chỉ reset các ghế đang được chọn (màu vàng), không reset ghế đã bán (màu đỏ)
            for (int i = 1; i <= 15; i++)
            {
                Button seatButton = this.Controls.Find($"button{i}", true).FirstOrDefault() as Button;
                if (seatButton != null && seatButton.BackColor == Color.Yellow)
                {
                    seatButton.BackColor = Color.LightGray;
                    seatButton.Enabled = true;
                }
            }

            textBox1.Text = "";
            textBox2.Text = "";

            comboBox1.SelectedIndex = -1;
            comboBox1.Text = "";

            comboBox2.Items.Clear();
            comboBox2.Text = "";

            textBox1.Focus();

            MessageBox.Show("Đã xóa toàn bộ thông tin đã chọn!", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void UpdateAvailableSeatsInfo()
        {
            if (comboBox1.SelectedItem != null && comboBox2.SelectedItem != null)
            {
                string selectedMovie = comboBox1.SelectedItem.ToString();
                int selectedRoom = int.Parse(comboBox2.SelectedItem.ToString());

                int totalSeats = 15;
                int soldSeatsCount = soldSeats[selectedMovie][selectedRoom].Count;
                int availableSeats = totalSeats - soldSeatsCount;

            }
        }
    }
}