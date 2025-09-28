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
    public partial class Bai01: Form
    {
        public Bai01()
        {
            InitializeComponent();
        }

        private void Bai01_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            string text = textBox1.Text.Trim();
            if (text == "-") return;
            int num;
            if (!Int32.TryParse(textBox1.Text.Trim(), out num) && textBox1.Text.Trim().Length > 0)
            {
                MessageBox.Show("Vui lòng chỉ nhập số nguyên!");
                return;
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            string text = textBox2.Text.Trim();
            if (text == "-") return;
            int num;
            if (!Int32.TryParse(textBox2.Text.Trim(), out num) && textBox2.Text.Trim().Length > 0)
            {
                MessageBox.Show("Vui lòng chỉ nhập số nguyên!");
                return;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int num1, num2;
            long sum = 0;
            num1 = Int32.Parse(textBox1.Text.Trim());
            num2 = Int32.Parse(textBox2.Text.Trim());
            sum = num1 + num2;
            textBox3.Text = sum.ToString();
        }

        private void textBox1_Leave(object sender, EventArgs e)
        {
            string text = textBox1.Text.Trim();

            if (text == "-")
            {
                MessageBox.Show("Vui lòng nhập số nguyên hợp lệ!");
                textBox1.Focus();
            }
        }

        private void textBox2_Leave(object sender, EventArgs e)
        {
            string text = textBox2.Text.Trim();

            if (text == "-")
            {
                MessageBox.Show("Vui lòng nhập số nguyên hợp lệ!");
                textBox2.Focus();
            }
        }
    }
}
