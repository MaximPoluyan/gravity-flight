using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace _1_ая_лабораторная
{
    public partial class Form1 : Form
    {
        double alpha;
        public double h0;
        public double v0;

        public double sin;
        public double cos;
        double D;
        public const double g = 9.81;

        public double L;
        public double T;
        public double H;

        Graphics graph1;

        Bitmap bm1 = new Bitmap(1920, 1080);

        Pen pen1 = new Pen(Color.Red, 3);
        Pen pen2 = new Pen(Color.Blue, 2);
        Pen pen3 = new Pen(Color.Gray, 2);

        SolidBrush br1 = new SolidBrush(Color.Blue);

        double t;
        public double dt;
        double x;
        double y;
        double kx;
        double ky;
        double K;
        double k_max;
        double k_min;
        public double Vmax;

        int x_begin;
        int y_begin;
        int x_end;
        int y_end;
        bool flag = false;

        public static Form1 Fr1;
        public static Form2 Fr2;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Fr1 = this;

            graph1 = Graphics.FromImage(bm1);

            pictureBox1.Image = bm1;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            v0 = double.Parse(textBox1.Text);
            alpha = double.Parse(textBox2.Text) * Math.PI / 180;
            h0 = double.Parse(textBox3.Text);

            sin = Math.Sin(alpha);
            cos = Math.Cos(alpha);
            D = v0 * v0 * sin * sin + 2 * g * h0;

            T = (v0 * sin + Math.Sqrt(D)) / g;
            L = v0 * cos * T;
            H = D / (2 * g);
            Vmax = Math.Sqrt(v0 * v0 + 2 * g * h0);

            L = Math.Round(L, 4);
            T = Math.Round(T, 4);
            H = Math.Round(H, 4);

            textBox4.Text = L.ToString();
            textBox5.Text = T.ToString();
            textBox6.Text = H.ToString();

            for (int k = 0; k <= 10; k++)
            {
                graph1.DrawLine(pen3, 20, 20 + k * (pictureBox1.Height - 40) / 10, pictureBox1.Width - 20, 20 + k * (pictureBox1.Height - 40) / 10);
                graph1.DrawLine(pen3, 20 + k * (pictureBox1.Width - 40) / 10, 20, 20 + k * (pictureBox1.Width - 40) / 10, pictureBox1.Height - 20);
            }

            t = 0;
            dt = T / 1000;

            kx = (pictureBox1.Width - 40) / L;
            ky = (pictureBox1.Height - 40) / H;

            if (kx < ky) K = kx; else K = ky;
            k_min = K / 3;
            k_max = 3 * K;
            flag = true;

            DrawPicture();

            timer1.Enabled = true;
            button1.Enabled = false;
            button2.Enabled = true;

            listBox1.Items.Clear();
            listBox1.Items.Add("Текущее время, с:\tКоордината X и Y, м:");
            listBox1.Items.Add("");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            timer1.Enabled = !timer1.Enabled;
            if (timer1.Enabled)
            {
                button1.Enabled = false;
                button2.Text = "Стоп";
                пускToolStripMenuItem.Enabled = false;
                стопToolStripMenuItem.Text = "Стоп";
            }
            else
            {
                button1.Enabled = true;
                button2.Text = "Продолжить";
                пускToolStripMenuItem.Enabled = true;
                стопToolStripMenuItem.Text = "Продолжить";
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            t++;

            textBox7.Text = (t * dt).ToString();
            listBox1.Items.Add(string.Format("t = {0:f12}\tx = {1:f12}\ty = {2:f12}", t * dt, x, y));

            DrawPicture();

            if (t >= 1000)
            {
                timer1.Enabled = false;
                button1.Enabled = true;
                button2.Enabled = false;
                MessageBox.Show("Движение завершенно", "Уведомление", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
            else
            {
                x_begin = x_end;
                y_begin = y_end;
            }
        }

        private void pictureBox1_MouseEnter(object sender, EventArgs e)
        {
            if (!flag) return;
            label10.Visible = true;
        }

        private void pictureBox1_MouseLeave(object sender, EventArgs e)
        {
            if (!flag) return;
            label10.Visible = false;
        }

        private void pictureBox1_MouseMove(object sender, MouseEventArgs e)
        {
            if (!flag) return;
            label10.Left = pictureBox1.Left + (e.X + 10);
            label10.Top = pictureBox1.Top + (e.Y + 10);
            label10.Text = string.Format("( {0:f3}; {1:f3})", (e.X - 20) / K, (pictureBox1.Height - 20 - e.Y) / K);
        }

        private void показатьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Fr2 = new Form2();
            Fr2.Visible = true;
            показатьToolStripMenuItem.Enabled = false;

            Fr2.DrawGraphic1();
            Fr2.DrawGraphic2();
            Fr2.DrawGraphic3();
            Fr2.DrawGraphic4();
            Fr2.DrawGraphic5();
            Fr2.DrawGraphic6();
            Fr2.DrawGraphic7();
            Fr2.DrawGraphic8();

            Fr2.SizeChange();
        }

        private void pictureBox1_Resize(object sender, EventArgs e)
        {
            if (!flag) return;
            kx = (pictureBox1.Width - 40) / L;
            ky = (pictureBox1.Height - 40) / H;
            if (kx < ky) K = kx; else K = ky;
            k_min = K / 3;
            k_max = 3 * K;

            DrawPicture();
        }

        private void pictureBox1_MouseWheel(object sender, MouseEventArgs e)
        {
            if (!flag) return;
            K *= Math.Pow(1.1, e.Delta / 100);
            if (K < k_min) K = k_min;
            if (K > k_max) K = k_max;

            label10.Text = string.Format("( {0:f3}, {1:f3})", (e.X - 20) / K, (pictureBox1.Height - 20 - e.Y) / K);

            DrawPicture();
        }

        private void DrawPicture()
        {
            graph1.Clear(pictureBox1.BackColor);
            for (int k = 0; k <= 10; k++)
            {
                graph1.DrawLine(pen3, 20, 20 + k * (pictureBox1.Height - 40) / 10, pictureBox1.Width - 20, 20 + k * (pictureBox1.Height - 40) / 10);
                graph1.DrawLine(pen3, 20 + k * (pictureBox1.Width - 40) / 10, 20, 20 + k * (pictureBox1.Width - 40) / 10, pictureBox1.Height - 20);
            }

            int i = 0;
            x_begin = 20;
            y_begin = (int)(pictureBox1.Height - 20 - K * h0);

            while (i <= t)
            {
                i++;
                x = v0 * cos * (i * dt);
                y = h0 + v0 * sin * (i * dt) - g * (i * dt) * (i * dt) / 2;
                x_end = (int)(20 + K * x);
                y_end = (int)(pictureBox1.Height - 20 - K * y);
                graph1.DrawLine(pen1, x_begin, y_begin, x_end, y_end);
                x_begin = x_end;
                y_begin = y_end;
            }

            graph1.FillEllipse(br1, x_end - 10, y_end - 10, 21, 21);
            graph1.DrawEllipse(pen2, x_end - 10, y_end - 10, 21, 21);
            pictureBox1.Refresh();
        }

        private void пускToolStripMenuItem_Click(object sender, EventArgs e)
        {
            v0 = double.Parse(textBox1.Text);
            alpha = double.Parse(textBox2.Text) * Math.PI / 180;
            h0 = double.Parse(textBox3.Text);

            sin = Math.Sin(alpha);
            cos = Math.Cos(alpha);
            D = v0 * v0 * sin * sin + 2 * g * h0;

            T = (v0 * sin + Math.Sqrt(D)) / g;
            L = v0 * cos * T;
            H = D / (2 * g);
            Vmax = Math.Sqrt(v0 * v0 + 2 * g * h0);

            L = Math.Round(L, 4);
            T = Math.Round(T, 4);
            H = Math.Round(H, 4);

            textBox4.Text = L.ToString();
            textBox5.Text = T.ToString();
            textBox6.Text = H.ToString();

            for (int k = 0; k <= 10; k++)
            {
                graph1.DrawLine(pen3, 20, 20 + k * (pictureBox1.Height - 40) / 10, pictureBox1.Width - 20, 20 + k * (pictureBox1.Height - 40) / 10);
                graph1.DrawLine(pen3, 20 + k * (pictureBox1.Width - 40) / 10, 20, 20 + k * (pictureBox1.Width - 40) / 10, pictureBox1.Height - 20);
            }

            t = 0;
            dt = T / 100;

            kx = (pictureBox1.Width - 40) / L;
            ky = (pictureBox1.Height - 40) / H;

            if (kx < ky) K = kx; else K = ky;
            k_min = K / 3;
            k_max = 3 * K;
            flag = true;

            DrawPicture();

            timer1.Enabled = true;
            button1.Enabled = false;
            button2.Enabled = true;

            listBox1.Items.Clear();
            listBox1.Items.Add("Текущее время, с:\tКоордината X и Y, м:");
            listBox1.Items.Add("");
        }

        private void стопToolStripMenuItem_Click(object sender, EventArgs e)
        {
            timer1.Enabled = !timer1.Enabled;
            if (timer1.Enabled)
            {
                button1.Enabled = false;
                button2.Text = "Стоп";
                пускToolStripMenuItem.Enabled = false;
                стопToolStripMenuItem.Text = "Стоп";
            }
            else
            {
                button1.Enabled = true;
                button2.Text = "Продолжить";
                пускToolStripMenuItem.Enabled = true;
                стопToolStripMenuItem.Text = "Продолжить";
            }
        }

        private void выходToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
