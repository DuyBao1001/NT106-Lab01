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
    public partial class Bai07 : Form
    {
        public Bai07()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e) // Nút Xử lý
        {
            string input = textBox1.Text.Trim();

            if (string.IsNullOrEmpty(input))
            {
                MessageBox.Show("Vui lòng nhập dữ liệu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Kiểm tra định dạng
            if (!IsValidFormat(input))
            {
                textBox2.Text = "Đã nhập sai!";
                return;
            }

            textBox2.Text = "Đã nhập đúng!\r\n";

            // Xử lý dữ liệu
            ProcessStudentData(input);
        }

        private bool IsValidFormat(string input)
        {
            string[] parts = input.Split(',');

            if (parts.Length < 2)
                return false;// Phải có ít nhất tên và 1 điểm

            
            if (double.TryParse(parts[0].Trim(), out _))
                return false; //Phần tử đầu tiên không phải là số

            for (int i = 1; i < parts.Length; i++)
            {
                if (!double.TryParse(parts[i].Trim(), out _))
                    return false; // Các phần còn lại phải là số
            }

            return true;
        }

        private string ClassifyStudent(List<double> scores, double average)
        {
            // Kiểm tra điều kiện cho từng loại
            if (average >= 8 && scores.All(score => score >= 6.5))
                return "Giỏi";
            else if (average >= 6.5 && scores.All(score => score >= 5))
                return "Khá";
            else if (average >= 5 && scores.All(score => score >= 3.5))
                return "Trung bình";
            else if (average >= 3.5 && scores.All(score => score >= 2))
                return "Yếu";
            else
                return "Kém";
        }

        private void ProcessStudentData(string input)
        {
            string[] parts = input.Split(',');

            // Lấy tên sinh viên
            string studentName = parts[0].Trim();
            textBox2.AppendText($"Họ và tên: {studentName}\r\n\r\n");

            // Lấy danh sách điểm
            List<double> scores = new List<double>();
            for (int i = 1; i < parts.Length; i++)
            {
                if (double.TryParse(parts[i].Trim(), out double score))
                {
                    scores.Add(score);
                }
            }

            // Hiển thị danh sách điểm
            textBox2.AppendText("DANH SÁCH ĐIỂM:\r\n");
            for (int i = 0; i < scores.Count; i++)
            {
                textBox2.AppendText($"Môn {i + 1}: {scores[i]}   ");
                if ((i + 1) % 4 == 0) // Xuống dòng sau mỗi 4 môn
                    textBox2.AppendText("\r\n");
            }
            textBox2.AppendText("\r\n\r\n");

            // Tính điểm trung bình
            double average = scores.Average();
            textBox2.AppendText($"Điểm Trung bình: {average:F2}\r\n");

            // Tìm điểm cao nhất, thấp nhất
            double maxScore = scores.Max();
            double minScore = scores.Min();
            textBox2.AppendText($"Điểm cao nhất: {maxScore}\r\n");
            textBox2.AppendText($"Điểm thấp nhất: {minScore}\r\n");

            // Đếm số môn đậu, không đậu
            int passed = scores.Count(score => score >= 5);
            int failed = scores.Count(score => score < 5);
            textBox2.AppendText($"Số môn đậu: {passed}\r\n");
            textBox2.AppendText($"Số môn không đậu: {failed}\r\n\r\n");

            // Xếp loại
            string classification = ClassifyStudent(scores, average);
            textBox2.AppendText($"XẾP LOẠI: {classification}");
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