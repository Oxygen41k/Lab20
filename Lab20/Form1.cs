using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab20
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // 1. Отримуємо дані з текстових полів
            double a = double.Parse(textBox1.Text);
            double b = double.Parse(textBox2.Text);
            double c = double.Parse(textBox3.Text);

            // 2. Рахуємо дискримінант
            double d = b * b - 4 * a * c;

            // 3. Логіка розрахунку коренів
            if (d > 0)
            {
                double x1 = (-b + Math.Sqrt(d)) / (2 * a);
                double x2 = (-b - Math.Sqrt(d)) / (2 * a);
                MessageBox.Show($"x1 = {x1}; x2 = {x2}", "Результат");
            }
            else if (d == 0)
            {
                double x = -b / (2 * a);
                MessageBox.Show($"x = {x}", "Результат");
            }
            else
            {
                MessageBox.Show("Коренів немає (D < 0)", "Результат");
            }
        }
    }
}
