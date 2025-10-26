using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Timer
{
    public partial class Timer : Form
    {
        public Timer()
        {
            InitializeComponent();
        }

        private void Timer_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            timer1.Start();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            timer1.Stop();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            Random random = new Random();
            label9.Text = random.Next(1, 32).ToString("00");
            label2.Text = random.Next(1, 32).ToString("00");
            label3.Text = random.Next(1, 32).ToString("00");
            label4.Text = random.Next(1, 32).ToString("00");
            label5.Text = random.Next(1, 32).ToString("00");
            label8.Text = random.Next(1, 32).ToString("00");
            label7.Text = random.Next(1, 32).ToString("00");
        }
    }
}
