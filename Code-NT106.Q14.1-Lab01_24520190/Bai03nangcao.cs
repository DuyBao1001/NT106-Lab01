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
    public partial class Bai03nangcao : Form
    {
        public Bai03nangcao()
        {
            InitializeComponent();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            string input = textBox1.Text.Trim();
            bool isNegative = false;

            if (input.StartsWith("-"))
            {
                isNegative = true;
                input = input.Substring(1);
            }

            ulong number;
            if (input.Length == 0 || input.Length > 12 || !ulong.TryParse(input, out number))
            {
                MessageBox.Show("Vui lòng nhập một số nguyên có tối đa 12 chữ số!");
                return;
            }

            if (number == 0)
            {
                textBox2.Text = isNegative ? "Âm không" : "Không";
                return;
            }

            string result = ReadNumber(number);
            if (isNegative) result = "Âm " + result;

            textBox2.Text = result;
        }

        private string Doc3So(int n, bool dayDu)
        {
            string[] dv = { "", "một", "hai", "ba", "bốn", "năm",
                            "sáu", "bảy", "tám", "chín" };

            int tram = n / 100;
            int chuc = (n % 100) / 10;
            int donvi = n % 10;
            string kq = "";

            if (tram > 0)
            {
                kq += dv[tram] + " trăm";
                if (chuc == 0 && donvi > 0) kq += " linh";
            }
            else if (dayDu && (chuc > 0 || donvi > 0))
                kq += " không trăm";

            if (chuc > 1)
            {
                kq += " " + dv[chuc] + " mươi";
                if (donvi == 1) kq += " mốt";
                else if (donvi == 5) kq += " lăm";
                else if (donvi > 0) kq += " " + dv[donvi];
            }
            else if (chuc == 1)
            {
                kq += " mười";
                if (donvi == 5) kq += " lăm";
                else if (donvi > 0) kq += " " + dv[donvi];
            }
            else if (donvi > 0)
            {
                kq += " " + dv[donvi];
            }

            return kq.Trim();
        }

        private string ReadNumber(ulong n)
        {
            string[] hang = { "", " nghìn", " triệu", " tỷ" };
            string kq = "";
            int i = 0;
            bool dayDu = false;

            while (n > 0 && i < hang.Length)
            {
                int group = (int)(n % 1000);
                if (group > 0)
                {
                    string g = Doc3So(group, dayDu);
                    kq = g + hang[i] + (kq.Length > 0 ? " " + kq : "");
                    dayDu = true;
                }
                n /= 1000;
                i++;
            }

            return char.ToUpper(kq[0]) + kq.Substring(1);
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