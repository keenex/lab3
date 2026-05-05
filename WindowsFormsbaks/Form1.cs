using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsbaks
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            double x, y;

            bool b1 = double.TryParse(textBox1.Text, out x);
            bool b2 = double.TryParse(textBox2.Text, out y);

            if(!b1 || !b2)
            {
                MessageBox.Show("Неверный формат чисел");
                return;
            }

            double result = 2 * (Math.Sin(x) + Math.Cos(y));
            label2.Text = result.ToString();
        }
    }
}
