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
    public partial class Bai02: Form
    {
        public Bai02()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            string text = textBox1.Text;
            if (text == "-") return;
            float num;
            if (!float.TryParse(text, out num) && text.Trim().Length > 0)
            {
                MessageBox.Show("Vui lòng nhập một số!");
                return;
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            string text = textBox2.Text;
            if (text == "-") return;
            float num;
            if (!float.TryParse(text, out num) && text.Trim().Length > 0)
            {
                MessageBox.Show("Vui lòng nhập một số!");
                return;
            }
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            string text = textBox3.Text;
            if (text == "-") return;
            float num;
            if (!float.TryParse(text, out num) && text.Trim().Length > 0)
            {
                MessageBox.Show("Vui lòng nhập một số!");
                return;
            }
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

        private void textBox3_Leave(object sender, EventArgs e)
        {
            string text = textBox3.Text.Trim();

            if (text == "-")
            {
                MessageBox.Show("Vui lòng nhập số nguyên hợp lệ!");
                textBox2.Focus();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            float a = float.Parse(textBox1.Text.Trim());
            float b = float.Parse(textBox2.Text.Trim());
            float c = float.Parse(textBox3.Text.Trim());
            float max = a;
            float min = a;

            if (b > max) max = b;
            if (c > max) max = c;

            if (b < min) min = c;
            if (c < min) min = c;

            textBox4.Text = max.ToString();
            textBox5.Text = min.ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
