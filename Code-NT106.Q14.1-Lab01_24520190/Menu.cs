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
    public partial class Menu: Form
    {
        public Menu()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Bai01 f = new Bai01();
            f.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Bai02 f = new Bai02();
            f.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Bai03 f = new Bai03();
            f.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Bai03nangcao f = new Bai03nangcao();
            f.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Bai04 f = new Bai04();
            f.Show();
        }
    }
}
