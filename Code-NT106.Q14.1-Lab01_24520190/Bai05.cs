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
    public partial class Bai05 : Form
    {
        public Bai05()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Kiểm tra đầu vào
            if (!int.TryParse(textBox1.Text, out int A) || !int.TryParse(textBox2.Text, out int B))
            {
                MessageBox.Show("Vui lòng nhập số nguyên hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            StringBuilder result = new StringBuilder();

            // Kiểm tra lựa chọn từ ComboBox
            if (comboBox1.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn loại tính toán!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string selectedOption = comboBox1.SelectedItem.ToString();

            if (selectedOption == "Bảng cửu chương")
            {
                // Hiển thị bảng cửu chương từ B đến A
                result.AppendLine("BẢNG CỬU CHƯƠNG:");
                if (A > B)
                {
                    for (int i = B; i <= A; i++)
                    {
                        for (int j = 1; j <= 10; j++)
                        {
                            result.AppendLine($"{i} x {j} = {i * j}");
                        }
                        result.AppendLine();
                    }
                }
                else
                {
                    for (int i = A; i <= B; i++)
                    {
                        for (int j = 1; j <= 10; j++)
                        {
                            result.AppendLine($"{i} x {j} = {i * j}");
                        }
                        result.AppendLine();
                    }
                }
            }
            else if (selectedOption == "Tính toán giá trị")
            {
                // Tính (A - B)!
                int diff = Math.Abs(A - B);
                long factorial = 1;
                for (int i = 1; i <= diff; i++)
                {
                    factorial *= i;
                }
                result.AppendLine($"({A} - {B})! = {factorial}");

                // Tính tổng S = A^1 + A^2 + ... + A^B
                long sum = 0;
                for (int i = 1; i <= B; i++)
                {
                    sum += (long)Math.Pow(A, i);
                }
                result.AppendLine($"Tổng S = {A}^1 + {A}^2 + ... + {A}^{B} = {sum}");
            }

            // Hiển thị kết quả
            textBox3.Text = result.ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            comboBox1.SelectedIndex = -1;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}