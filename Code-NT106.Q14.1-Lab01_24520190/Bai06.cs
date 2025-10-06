using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Code_NT106.Q14._1_Lab01_24520190
{
    public partial class Bai06 : Form
    {
        public Bai06()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!DateTime.TryParse(textBox1.Text, out DateTime birthDate))
            {
                MessageBox.Show("Vui lòng nhập ngày tháng năm sinh hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string zodiacSign = GetZodiacSignByDayNumber(birthDate);
            textBox2.Text = $"{zodiacSign}";
        }

        // Phương thức xác định cung hoàng đạo bằng số ngày
        private string GetZodiacSignByDayNumber(DateTime birthDate)
        {
            int dayOfYear = birthDate.DayOfYear;
            bool isLeapYear = DateTime.IsLeapYear(birthDate.Year);

            // Điều chỉnh ngày cho năm nhuận
            if (isLeapYear && dayOfYear > 59) // Sau 29/2
            {
                dayOfYear--; // Điều chỉnh để so sánh với năm không nhuận
            }

            // Xác định cung dựa trên số ngày theo đúng thứ tự trong hình
            if ((dayOfYear >= 80 && dayOfYear <= 110)) // 21/3 - 20/4
                return "Bạch Dương";
            else if (dayOfYear >= 111 && dayOfYear <= 141) // 21/4 - 21/5
                return "Kim Ngưu";
            else if (dayOfYear >= 142 && dayOfYear <= 172) // 22/5 - 21/6
                return "Song Tử";
            else if (dayOfYear >= 173 && dayOfYear <= 203) // 22/6 - 22/7
                return "Cự Giải";
            else if (dayOfYear >= 204 && dayOfYear <= 234) // 23/7 - 22/8
                return "Sư Tử";
            else if (dayOfYear >= 235 && dayOfYear <= 266) // 23/8 - 23/9
                return "Xử Nữ";
            else if (dayOfYear >= 267 && dayOfYear <= 296) // 24/9 - 23/10
                return "Thiên Bình";
            else if (dayOfYear >= 297 && dayOfYear <= 326) // 24/10 - 22/11
                return "Thần Nông";
            else if (dayOfYear >= 327 && dayOfYear <= 355) // 23/11 - 21/12
                return "Nhân Mã";
            else if (dayOfYear >= 356 || dayOfYear <= 20) // 22/12 - 20/1
                return "Ma Kết";
            else if (dayOfYear >= 21 && dayOfYear <= 50) // 21/1 - 19/2
                return "Bảo Bình";
            else // 20/2 - 20/3
                return "Song Ngư";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}