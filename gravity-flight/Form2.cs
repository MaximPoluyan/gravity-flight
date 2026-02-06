using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _1_ая_лабораторная
{
    public partial class Form2 : Form
    {
        Graphics graph1;
        Graphics graph2;
        Graphics graph3;
        Graphics graph4;
        Graphics graph5;
        Graphics graph6;
        Graphics graph7;
        Graphics graph8;

        Bitmap bm1 = new Bitmap(540, 540);
        Bitmap bm2 = new Bitmap(540, 540);
        Bitmap bm3 = new Bitmap(540, 540);
        Bitmap bm4 = new Bitmap(540, 540);
        Bitmap bm5 = new Bitmap(540, 540);
        Bitmap bm6 = new Bitmap(540, 540);
        Bitmap bm7 = new Bitmap(540, 540);
        Bitmap bm8 = new Bitmap(540, 540);

        Pen pen0 = new Pen(Color.Gray, 1);
        Pen pen1 = new Pen(Color.Red, 2);
        Pen pen2 = new Pen(Color.Red, 2);
        Pen pen3 = new Pen(Color.Red, 2);
        Pen pen4 = new Pen(Color.Red, 2);
        Pen pen5 = new Pen(Color.Red, 2);
        Pen pen6 = new Pen(Color.Red, 2);
        Pen pen7 = new Pen(Color.Red, 2);
        Pen pen8 = new Pen(Color.Red, 2);

        double kh1, kh2, kh3, kh4, kh5, kh6, kh7, kh8;
        double kv1, kv2, kv3, kv4, kv5, kv6, kv7, kv8;
        double t;
        double x;
        double y;
        double Vx, Vy;
        double V;
        double S_int;
        double Ekin;
        double Ep;
        double k1 = 1, k2 = 1, k3 = 1, k4 = 1, k5 = 1, k6 = 1, k7 = 1, k8 = 1;
        double k_min = 0.1, k_max = 10;

        int x_begin;
        int y_begin;
        int x_end;
        int y_end;

        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            graph1 = Graphics.FromImage(bm1);
            graph2 = Graphics.FromImage(bm2);
            graph3 = Graphics.FromImage(bm3);
            graph4 = Graphics.FromImage(bm4);
            graph5 = Graphics.FromImage(bm5);
            graph6 = Graphics.FromImage(bm6);
            graph7 = Graphics.FromImage(bm7);
            graph8 = Graphics.FromImage(bm8);
        }

        public void SizeChange()
        {
            groupBox1.Left = 20;
            groupBox1.Top = 20;
            groupBox1.Width = (this.Width - 200) / 4;
            groupBox1.Height = (this.Height - 120) / 2;

            pictureBox1.Left = 10;
            pictureBox1.Top = 20;
            pictureBox1.Width = groupBox1.Width - 70;
            pictureBox1.Height = groupBox1.Height - 80;

            button2.Left = 10;
            button2.Top = 20;
            button2.Width = groupBox1.Width - 70;
            button2.Height = groupBox1.Height - 80;

            trackBar1.Left = 10;
            trackBar1.Top = groupBox1.Height - 50;
            trackBar1.Width = pictureBox1.Width;

            trackBar2.Top = 20;
            trackBar2.Left = pictureBox1.Width + 20;
            trackBar2.Height = pictureBox1.Height;

            DrawGraphic1();

            groupBox2.Left = 40 + (this.Width - 200) / 4;
            groupBox2.Top = 20;
            groupBox2.Width = (this.Width - 200) / 4;
            groupBox2.Height = (this.Height - 120) / 2;

            button3.Left = 10;
            button3.Top = 20;
            button3.Width = groupBox1.Width - 70;
            button3.Height = groupBox1.Height - 80;

            pictureBox2.Left = 10;
            pictureBox2.Top = 20;
            pictureBox2.Width = groupBox1.Width - 70;
            pictureBox2.Height = groupBox1.Height - 80;

            trackBar4.Left = 10;
            trackBar4.Top = groupBox2.Height - 50;
            trackBar4.Width = pictureBox2.Width;

            trackBar3.Top = 20;
            trackBar3.Left = pictureBox2.Width + 20;
            trackBar3.Height = pictureBox2.Height;

            DrawGraphic2();

            groupBox3.Left = 10 + (this.Width - 100) / 2;
            groupBox3.Top = 20;
            groupBox3.Width = (this.Width - 200) / 4;
            groupBox3.Height = (this.Height - 120) / 2;

            button4.Left = 10;
            button4.Top = 20;
            button4.Width = groupBox1.Width - 70;
            button4.Height = groupBox1.Height - 80;

            pictureBox3.Left = 10;
            pictureBox3.Top = 20;
            pictureBox3.Width = groupBox3.Width - 70;
            pictureBox3.Height = groupBox3.Height - 80;

            trackBar6.Left = 10;
            trackBar6.Top = groupBox3.Height - 50;
            trackBar6.Width = pictureBox3.Width;

            trackBar5.Top = 20;
            trackBar5.Left = pictureBox3.Width + 20;
            trackBar5.Height = pictureBox3.Height;

            DrawGraphic3();

            groupBox4.Left = 40 + 3 * (this.Width - 160) / 4;
            groupBox4.Top = 20;
            groupBox4.Width = (this.Width - 200) / 4;
            groupBox4.Height = (this.Height - 120) / 2;

            button5.Left = 10;
            button5.Top = 20;
            button5.Width = groupBox1.Width - 70;
            button5.Height = groupBox1.Height - 80;

            pictureBox4.Left = 10;
            pictureBox4.Top = 20;
            pictureBox4.Width = groupBox4.Width - 70;
            pictureBox4.Height = groupBox4.Height - 80;

            trackBar8.Left = 10;
            trackBar8.Top = groupBox4.Height - 50;
            trackBar8.Width = pictureBox4.Width;

            trackBar7.Top = 20;
            trackBar7.Left = pictureBox4.Width + 20;
            trackBar7.Height = pictureBox4.Height;

            DrawGraphic4();

            groupBox5.Left = 20;
            groupBox5.Top = 20 + (this.Height - 120) / 2;
            groupBox5.Width = (this.Width - 200) / 4;
            groupBox5.Height = (this.Height - 120) / 2;

            button6.Left = 10;
            button6.Top = 20;
            button6.Width = groupBox1.Width - 70;
            button6.Height = groupBox1.Height - 80;

            pictureBox5.Left = 10;
            pictureBox5.Top = 20;
            pictureBox5.Width = groupBox1.Width - 70;
            pictureBox5.Height = groupBox1.Height - 80;

            trackBar10.Left = 10;
            trackBar10.Top = groupBox5.Height - 50;
            trackBar10.Width = pictureBox5.Width;

            trackBar9.Top = 20;
            trackBar9.Left = pictureBox5.Width + 20;
            trackBar9.Height = pictureBox5.Height;

            DrawGraphic5();

            groupBox6.Left = 40 + (this.Width - 200) / 4;
            groupBox6.Top = 20 + (this.Height - 120) / 2;
            groupBox6.Width = (this.Width - 200) / 4;
            groupBox6.Height = (this.Height - 120) / 2;

            button7.Left = 10;
            button7.Top = 20;
            button7.Width = groupBox1.Width - 70;
            button7.Height = groupBox1.Height - 80;

            pictureBox6.Left = 10;
            pictureBox6.Top = 20;
            pictureBox6.Width = groupBox1.Width - 70;
            pictureBox6.Height = groupBox1.Height - 80;

            trackBar12.Left = 10;
            trackBar12.Top = groupBox6.Height - 50;
            trackBar12.Width = pictureBox6.Width;

            trackBar11.Top = 20;
            trackBar11.Left = pictureBox6.Width + 20;
            trackBar11.Height = pictureBox6.Height;

            DrawGraphic6();

            groupBox7.Left = 10 + (this.Width - 100) / 2;
            groupBox7.Top = 20 + (this.Height - 120) / 2;
            groupBox7.Width = (this.Width - 200) / 4;
            groupBox7.Height = (this.Height - 120) / 2;

            button8.Left = 10;
            button8.Top = 20;
            button8.Width = groupBox1.Width - 70;
            button8.Height = groupBox1.Height - 80;

            pictureBox7.Left = 10;
            pictureBox7.Top = 20;
            pictureBox7.Width = groupBox1.Width - 70;
            pictureBox7.Height = groupBox1.Height - 80;

            trackBar14.Left = 10;
            trackBar14.Top = groupBox7.Height - 50;
            trackBar14.Width = pictureBox7.Width;

            trackBar13.Top = 20;
            trackBar13.Left = pictureBox7.Width + 20;
            trackBar13.Height = pictureBox7.Height;

            DrawGraphic7();

            groupBox8.Left = 40 + 3 * (this.Width - 160) / 4;
            groupBox8.Top = 20 + (this.Height - 120) / 2;
            groupBox8.Width = (this.Width - 200) / 4;
            groupBox8.Height = (this.Height - 120) / 2;

            button9.Left = 10;
            button9.Top = 20;
            button9.Width = groupBox1.Width - 70;
            button9.Height = groupBox1.Height - 80;

            pictureBox8.Left = 10;
            pictureBox8.Top = 20;
            pictureBox8.Width = groupBox8.Width - 70;
            pictureBox8.Height = groupBox8.Height - 80;

            trackBar16.Left = 10;
            trackBar16.Top = groupBox7.Height - 50;
            trackBar16.Width = pictureBox7.Width;

            trackBar15.Top = 20;
            trackBar15.Left = pictureBox8.Width + 20;
            trackBar15.Height = pictureBox8.Height;

            DrawGraphic8();

            button1.Left = (Width - 300) / 2;
        }

        private void Form2_Resize(object sender, EventArgs e)
        {
            SizeChange();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            pictureBox1.Visible = false;
            button2.Visible = true;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            pictureBox1.Visible = true;
            button2.Visible = false;
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            pictureBox2.Visible = false;
            button3.Visible = true;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            pictureBox2.Visible = true;
            button3.Visible = false;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            pictureBox3.Visible = true;
            button4.Visible = false;
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            pictureBox3.Visible = false;
            button4.Visible = true;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            pictureBox4.Visible = true;
            button5.Visible = false;
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            pictureBox4.Visible = false;
            button5.Visible = true;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            pictureBox5.Visible = true;
            button6.Visible = false;
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            pictureBox5.Visible = false;
            button6.Visible = true;
        }

        private void button7_Click(object sender, EventArgs e)
        {
            pictureBox6.Visible = true;
            button7.Visible = false;
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            pictureBox6.Visible = false;
            button7.Visible = true;
        }

        private void button8_Click(object sender, EventArgs e)
        {
            pictureBox7.Visible = true;
            button8.Visible = false;
        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {
            pictureBox7.Visible = false;
            button8.Visible = true;
        }

        private void button9_Click(object sender, EventArgs e)
        {
            pictureBox8.Visible = true;
            button9.Visible = false;
        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {
            pictureBox8.Visible = false;
            button9.Visible = true;
        }

        private void pictureBox1_MouseEnter(object sender, EventArgs e)
        {
            label1.Visible = true;
        }

        private void pictureBox1_MouseLeave(object sender, EventArgs e)
        {
            label1.Visible = false;
        }

        private void pictureBox1_MouseMove(object sender, MouseEventArgs e)
        {
            label1.Left = pictureBox1.Left + e.X + 5;
            label1.Top = pictureBox1.Top + e.Y + 5;
            label1.Text = string.Format("( {0:f2}; {1:f2})", (e.X - 20) / kh1, (pictureBox1.Height - 20 - e.Y) / kv1);
        }

        private void pictureBox1_MouseWheel(object sender, MouseEventArgs e)
        {
            k1 *= Math.Pow(1.1, e.Delta / 100);
            if (k1 < k_min) k1 = k_min;
            if (k1 > k_max) k1 = k_max;
            DrawGraphic1();
            label1.Text = string.Format("( {0:f2}; {1:f2})", (e.X - 20) / kh1, (pictureBox1.Height - 20 - e.Y) / kv1);
        }

        private void pictureBox2_MouseEnter(object sender, EventArgs e)
        {
            label2.Visible = true;
        }

        private void pictureBox2_MouseLeave(object sender, EventArgs e)
        {
            label2.Visible = false;
        }

        private void pictureBox2_MouseMove(object sender, MouseEventArgs e)
        {
            label2.Left = pictureBox2.Left + e.X + 5;
            label2.Top = pictureBox2.Top + e.Y + 5;
            label2.Text = string.Format("( {0:f2}; {1:f2})", (e.X - 20) / kh2, (pictureBox2.Height - 20 - e.Y) / kv2);
        }

        private void pictureBox2_MouseWheel(object sender, MouseEventArgs e)
        {
            k2 *= Math.Pow(1.1, e.Delta / 100);
            if (k2 < k_min) k2 = k_min;
            if (k2 > k_max) k2 = k_max;
            DrawGraphic2();
            label2.Text = string.Format("( {0:f2}; {1:f2})", (e.X - 20) / kh2, (pictureBox2.Height - 20 - e.Y) / kv2);
        }

        private void pictureBox3_MouseEnter(object sender, EventArgs e)
        {
            label3.Visible = true;
        }

        private void pictureBox3_MouseLeave(object sender, EventArgs e)
        {
            label3.Visible = false;
        }

        private void pictureBox3_MouseMove(object sender, MouseEventArgs e)
        {
            label3.Left = pictureBox3.Left + e.X + 5;
            label3.Top = pictureBox3.Top + e.Y + 5;
            label3.Text = string.Format("( {0:f2}; {1:f2})", (e.X - 20) / kh3, (pictureBox3.Height - 20 - e.Y) / kv3);
        }

        private void pictureBox3_MouseWheel(object sender, MouseEventArgs e)
        {
            k3 *= Math.Pow(1.1, e.Delta / 100);
            if (k3 < k_min) k3 = k_min;
            if (k3 > k_max) k3 = k_max;
            DrawGraphic3();
            label3.Text = string.Format("( {0:f2}; {1:f2})", (e.X - 20) / kh3, (pictureBox3.Height - 20 - e.Y) / kv3);
        }

        private void pictureBox4_MouseEnter(object sender, EventArgs e)
        {
            label4.Visible = true;
        }

        private void pictureBox4_MouseLeave(object sender, EventArgs e)
        {
            label4.Visible = false;
        }

        private void pictureBox4_MouseMove(object sender, MouseEventArgs e)
        {
            label4.Left = pictureBox4.Left + e.X + 5;
            label4.Top = pictureBox4.Top + e.Y + 5;
            label4.Text = string.Format("( {0:f2}; {1:f2})", (e.X - 20) / kh4, (pictureBox4.Height - 20 - e.Y) / kv4);
        }

        private void pictureBox4_MouseWheel(object sender, MouseEventArgs e)
        {
            k4 *= Math.Pow(1.1, e.Delta / 100);
            if (k4 < k_min) k4 = k_min;
            if (k4 > k_max) k4 = k_max;
            DrawGraphic4();
            label4.Text = string.Format("( {0:f2}; {1:f2})", (e.X - 20) / kh4, (pictureBox4.Height - 20 - e.Y) / kv4);
        }

        private void pictureBox5_MouseEnter(object sender, EventArgs e)
        {
            label5.Visible = true;
        }

        private void pictureBox5_MouseLeave(object sender, EventArgs e)
        {
            label5.Visible = false;
        }

        private void pictureBox5_MouseMove(object sender, MouseEventArgs e)
        {
            label5.Left = pictureBox5.Left + e.X + 5;
            label5.Top = pictureBox5.Top + e.Y + 5;
            label5.Text = string.Format("( {0:f2}; {1:f2})", (e.X - 20) / kh5, (pictureBox5.Height - 20 - e.Y) / kv5);
        }

        private void pictureBox5_MouseWheel(object sender, MouseEventArgs e)
        {
            k5 *= Math.Pow(1.1, e.Delta / 100);
            if (k5 < k_min) k5 = k_min;
            if (k5 > k_max) k5 = k_max;
            DrawGraphic5();
            label5.Text = string.Format("( {0:f2}; {1:f2})", (e.X - 20) / kh5, (pictureBox5.Height - 20 - e.Y) / kv5);
        }

        private void pictureBox6_MouseEnter(object sender, EventArgs e)
        {
            label6.Visible = true;
        }

        private void pictureBox6_MouseLeave(object sender, EventArgs e)
        {
            label6.Visible = false;
        }

        private void pictureBox6_MouseMove(object sender, MouseEventArgs e)
        {
            label6.Left = pictureBox6.Left + e.X + 5;
            label6.Top = pictureBox6.Top + e.Y + 5;
            label6.Text = string.Format("( {0:f2}; {1:f2})", (e.X - 20) / kh6, (pictureBox6.Height - 20 - e.Y) / kv6);
        }

        private void pictureBox6_MouseWheel(object sender, MouseEventArgs e)
        {
            k6 *= Math.Pow(1.1, e.Delta / 100);
            if (k6 < k_min) k6 = k_min;
            if (k6 > k_max) k6 = k_max;
            DrawGraphic6();
            label6.Text = string.Format("( {0:f2}; {1:f2})", (e.X - 20) / kh6, (pictureBox6.Height - 20 - e.Y) / kv6);
        }

        private void pictureBox7_MouseEnter(object sender, EventArgs e)
        {
            label7.Visible = true;
        }

        private void pictureBox7_MouseLeave(object sender, EventArgs e)
        {
            label7.Visible = false;
        }

        private void pictureBox7_MouseMove(object sender, MouseEventArgs e)
        {
            label7.Left = pictureBox7.Left + e.X + 5;
            label7.Top = pictureBox7.Top + e.Y + 5;
            label7.Text = string.Format("( {0:f2}; {1:f2})", (e.X - 20) / kh7, (pictureBox7.Height - 20 - e.Y) / kv7);
        }

        private void pictureBox7_MouseWheel(object sender, MouseEventArgs e)
        {
            k7 *= Math.Pow(1.1, e.Delta / 100);
            if (k7 < k_min) k7 = k_min;
            if (k7 > k_max) k7 = k_max;
            DrawGraphic7();
            label7.Text = string.Format("( {0:f2}; {1:f2})", (e.X - 20) / kh7, (pictureBox7.Height - 20 - e.Y) / kv7);
        }

        private void pictureBox8_MouseEnter(object sender, EventArgs e)
        {
            label8.Visible = true;
        }

        private void pictureBox8_MouseLeave(object sender, EventArgs e)
        {
            label8.Visible = false;
        }

        private void pictureBox8_MouseMove(object sender, MouseEventArgs e)
        {
            label8.Left = pictureBox8.Left + e.X + 5;
            label8.Top = pictureBox8.Top + e.Y + 5;
            label8.Text = string.Format("( {0:f2}; {1:f2})", (e.X - 20) / kh8, (pictureBox8.Height - 20 - e.Y) / kv8);
        }

        private void pictureBox8_MouseWheel(object sender, MouseEventArgs e)
        {
            k8 *= Math.Pow(1.1, e.Delta / 100);
            if (k8 < k_min) k8 = k_min;
            if (k8 > k_max) k8 = k_max;
            DrawGraphic8();
            label8.Text = string.Format("( {0:f2}; {1:f2})", (e.X - 20) / kh8, (pictureBox8.Height - 20 - e.Y) / kv8);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1.Fr2.Dispose();
            Form1.Fr1.показатьToolStripMenuItem.Enabled = true;
        }

        private void Form2_FormClosed(object sender, FormClosedEventArgs e)
        {
            button1_Click(sender, e);
        }

        public void DrawGraphic1()
        {
            graph1.Clear(pictureBox1.BackColor);
            for (int k = 0; k <= 10; k++)
            {
                graph1.DrawLine(pen0, 20, 20 + k * (pictureBox1.Height - 40) / 10, pictureBox1.Width - 20, 20 + k * (pictureBox1.Height - 40) / 10);
                graph1.DrawLine(pen0, 20 + k * (pictureBox1.Width - 40) / 10, 20, 20 + k * (pictureBox1.Width - 40) / 10, pictureBox1.Height - 20);
            }

            kh1 = k1 * ((pictureBox1.Width - 40) / Form1.Fr1.T) * Math.Pow(1.5, trackBar1.Value);
            kv1 = k1 * ((pictureBox1.Height - 40) / Form1.Fr1.L) * Math.Pow(1.5, trackBar2.Value);

            x_begin = 20;
            y_begin = pictureBox1.Height - 20;
            for (int i = 21; i <= pictureBox1.Width - 20; i++)
            {
                x_end = i;
                t = (x_end - 20) / kh1;
                if (t <= Form1.Fr1.T)
                {
                    x = Form1.Fr1.v0 * Form1.Fr1.cos * t;
                }
                else
                {
                    x = Form1.Fr1.L;
                }
                y_end = (int)(pictureBox1.Height - 20 - kv1 * x);
                graph1.DrawLine(pen1, x_begin, y_begin, x_end, y_end);
                x_begin = x_end;
                y_begin = y_end;
            }

            pictureBox1.Image = bm1;
            pictureBox1.Refresh();
        }

        public void DrawGraphic2()
        {
            graph2.Clear(pictureBox2.BackColor);
            for (int k = 0; k <= 10; k++)
            {
                graph2.DrawLine(pen0, 20, 20 + k * (pictureBox2.Height - 40) / 10, pictureBox2.Width - 20, 20 + k * (pictureBox2.Height - 40) / 10);
                graph2.DrawLine(pen0, 20 + k * (pictureBox2.Width - 40) / 10, 20, 20 + k * (pictureBox2.Width - 40) / 10, pictureBox2.Height - 20);
            }

            kh2 = k2 * ((pictureBox2.Width - 40) / Form1.Fr1.T) * Math.Pow(1.5, trackBar3.Value);
            kv2 = k2 * ((pictureBox2.Height - 40) / Form1.Fr1.H) * Math.Pow(1.5, trackBar4.Value);

            x_begin = 20;
            y_begin = (int)(pictureBox2.Height - 20 - kv2 * Form1.Fr1.h0);
            for (int i = 21; i <= pictureBox2.Width - 20; i++)
            {
                x_end = i;
                t = (x_end - 20) / kh2;
                if (t <= Form1.Fr1.T)
                {
                    y = Form1.Fr1.h0 + Form1.Fr1.v0 * Form1.Fr1.sin * t - Form1.g * t * t / 2;
                }
                else
                {
                    y = 0;
                }
                y_end = (int)(pictureBox2.Height - 20 - kv2 * y);
                graph2.DrawLine(pen2, x_begin, y_begin, x_end, y_end);
                x_begin = x_end;
                y_begin = y_end;
            }

            pictureBox2.Image = bm2;
            pictureBox2.Refresh();
        }

        public void DrawGraphic3()
        {
            graph3.Clear(pictureBox3.BackColor);
            for (int k = 0; k <= 10; k++)
            {
                graph3.DrawLine(pen0, 20, 20 + k * (pictureBox3.Height - 40) / 10, pictureBox3.Width - 20, 20 + k * (pictureBox3.Height - 40) / 10);
                graph3.DrawLine(pen0, 20 + k * (pictureBox3.Width - 40) / 10, 20, 20 + k * (pictureBox3.Width - 40) / 10, pictureBox3.Height - 20);
            }

            kh3 = k3 * ((pictureBox3.Width - 40) / Form1.Fr1.T) * Math.Pow(1.5, trackBar5.Value);
            kv3 = k3 * ((pictureBox3.Height - 40) / Form1.Fr1.Vmax) * Math.Pow(1.5, trackBar6.Value);

            x_begin = 20;
            y_begin = (int)(pictureBox3.Height - 20 - kv3 * Form1.Fr1.v0 * Form1.Fr1.cos);
            for (int i = 21; i <= pictureBox3.Width - 20; i++)
            {
                x_end = i;
                t = (x_end - 20) / kh3;
                if (t <= Form1.Fr1.T)
                {
                    Vx = Form1.Fr1.v0 * Form1.Fr1.cos;
                }
                else
                {
                    Vx = 0;
                }
                y_end = (int)(pictureBox3.Height - 20 - kv3 * Vx);
                graph3.DrawLine(pen3, x_begin, y_begin, x_end, y_end);
                x_begin = x_end;
                y_begin = y_end;
            }

            pictureBox3.Image = bm3;
            pictureBox3.Refresh();
        }

        public void DrawGraphic4()
        {
            graph4.Clear(pictureBox4.BackColor);
            for (int k = 0; k <= 10; k++)
            {
                graph4.DrawLine(pen0, 20, 20 + k * (pictureBox4.Height - 40) / 10, pictureBox4.Width - 20, 20 + k * (pictureBox4.Height - 40) / 10);
                graph4.DrawLine(pen0, 20 + k * (pictureBox4.Width - 40) / 10, 20, 20 + k * (pictureBox4.Width - 40) / 10, pictureBox4.Height - 20);
            }

            kh4 = k4 * ((pictureBox4.Width - 40) / Form1.Fr1.T) * Math.Pow(1.5, trackBar7.Value);
            kv4 = k4 * ((pictureBox4.Height - 40) / (2 * Form1.Fr1.Vmax)) * Math.Pow(1.5, trackBar8.Value);

            x_begin = 20;
            y_begin = (int)(pictureBox4.Height / 2 - kv4 * Form1.Fr1.v0 * Form1.Fr1.sin);
            for (int i = 21; i <= pictureBox4.Width - 20; i++)
            {
                x_end = i;
                t = (x_end - 20) / kh4;
                if (t <= Form1.Fr1.T)
                {
                    Vy = Form1.Fr1.v0 * Form1.Fr1.sin - Form1.g * t;
                }
                else
                {
                    Vy = 0;
                }
                y_end = (int)(pictureBox4.Height / 2 - kv4 * Vy);
                graph4.DrawLine(pen4, x_begin, y_begin, x_end, y_end);
                x_begin = x_end;
                y_begin = y_end;
            }

            pictureBox4.Image = bm4;
            pictureBox4.Refresh();
        }

        public void DrawGraphic5()
        {
            graph5.Clear(pictureBox5.BackColor);
            for (int k = 0; k <= 10; k++)
            {
                graph5.DrawLine(pen0, 20, 20 + k * (pictureBox5.Height - 40) / 10, pictureBox5.Width - 20, 20 + k * (pictureBox5.Height - 40) / 10);
                graph5.DrawLine(pen0, 20 + k * (pictureBox5.Width - 40) / 10, 20, 20 + k * (pictureBox5.Width - 40) / 10, pictureBox5.Height - 20);
            }

            kh5 = k5 * ((pictureBox5.Width - 40) / Form1.Fr1.T) * Math.Pow(1.5, trackBar9.Value);
            kv5 = k5 * ((pictureBox5.Height - 40) / Form1.Fr1.Vmax) * Math.Pow(1.5, trackBar10.Value);

            x_begin = 20;
            y_begin = (int)(pictureBox5.Height - 20 - kv5 * Form1.Fr1.v0);
            for (int i = 21; i <= pictureBox5.Width - 20; i++)
            {
                x_end = i;
                t = (x_end - 20) / kh5;
                if (t <= Form1.Fr1.T)
                {
                    Vx = Form1.Fr1.v0 * Form1.Fr1.cos;
                    Vy = Form1.Fr1.v0 * Form1.Fr1.sin - Form1.g * t;
                    V = Math.Sqrt(Vx * Vx + Vy * Vy);
                }
                else
                {
                    V = 0;
                }
                y_end = (int)(pictureBox5.Height - 20 - kv5 * V);
                graph5.DrawLine(pen5, x_begin, y_begin, x_end, y_end);
                x_begin = x_end;
                y_begin = y_end;
            }

            pictureBox5.Image = bm5;
            pictureBox5.Refresh();
        }

        public void DrawGraphic6()
        {
            graph6.Clear(pictureBox6.BackColor);
            for (int k = 0; k <= 10; k++)
            {
                graph6.DrawLine(pen0, 20, 20 + k * (pictureBox6.Height - 40) / 10, pictureBox6.Width - 20, 20 + k * (pictureBox6.Height - 40) / 10);
                graph6.DrawLine(pen0, 20 + k * (pictureBox6.Width - 40) / 10, 20, 20 + k * (pictureBox6.Width - 40) / 10, pictureBox6.Height - 20);
            }

            kh6 = k6 * ((pictureBox6.Width - 40) / Form1.Fr1.T) * Math.Pow(1.5, trackBar11.Value);
            kv6 = k6 * ((pictureBox6.Height - 40) / Form1.Fr1.H) * Math.Pow(1.5, trackBar12.Value);

            x_begin = 20;
            y_begin = pictureBox6.Height - 20;

            S_int = 0;

            for (int i = 21; i <= pictureBox6.Width - 20; i++)
            {
                x_end = i;
                t = (x_end - 20) / kh6;

                if (t <= Form1.Fr1.T)
                {
                    Vx = Form1.Fr1.v0 * Form1.Fr1.cos;
                    Vy = Form1.Fr1.v0 * Form1.Fr1.sin - Form1.g * t;
                    S_int += (Math.Sqrt((Vx * Vx) + (Vy * Vy))) * Form1.Fr1.dt;
                    y = S_int;
                }

                y_end = (int)(pictureBox6.Height - 20 - kv6 * y);
                graph6.DrawLine(pen6, x_begin, y_begin, x_end, y_end);
                x_begin = x_end;
                y_begin = y_end;
            }

            pictureBox6.Image = bm6;
            pictureBox6.Refresh();
        }

        public void DrawGraphic7()
        {
            graph7.Clear(pictureBox7.BackColor);
            for (int k = 0; k <= 10; k++)
            {
                graph7.DrawLine(pen0, 20, 20 + k * (pictureBox7.Height - 40) / 10, pictureBox7.Width - 20, 20 + k * (pictureBox7.Height - 40) / 10);
                graph7.DrawLine(pen0, 20 + k * (pictureBox7.Width - 40) / 10, 20, 20 + k * (pictureBox7.Width - 40) / 10, pictureBox7.Height - 20);
            }

            kh7 = k7 * ((pictureBox7.Width - 40) / Form1.Fr1.T) * Math.Pow(1.5, trackBar13.Value);
            kv7 = k7 * ((pictureBox7.Height - 40) / (Form1.Fr1.Vmax * Form1.Fr1.Vmax / 2)) * Math.Pow(1.5, trackBar14.Value);

            x_begin = 20;
            y_begin = (int)(pictureBox7.Height - 20 - kv7 * Form1.Fr1.v0 * Form1.Fr1.v0 / 2);
            for (int i = 21; i <= pictureBox7.Width - 20; i++)
            {
                x_end = i;
                t = (x_end - 20) / kh7;
                if (t <= Form1.Fr1.T)
                {
                    Vx = Form1.Fr1.v0 * Form1.Fr1.cos;
                    Vy = Form1.Fr1.v0 * Form1.Fr1.sin - Form1.g * t;
                    Ekin = (Vx * Vx + Vy * Vy) / 2;
                }
                else
                {
                    Ekin = 0;
                }
                y_end = (int)(pictureBox7.Height - 20 - kv7 * Ekin);
                graph7.DrawLine(pen7, x_begin, y_begin, x_end, y_end);
                x_begin = x_end;
                y_begin = y_end;
            }

            pictureBox7.Image = bm7;
            pictureBox7.Refresh();
        }

        public void DrawGraphic8()
        {
            graph8.Clear(pictureBox8.BackColor);
            for (int k = 0; k <= 10; k++)
            {
                graph8.DrawLine(pen0, 20, 20 + k * (pictureBox8.Height - 40) / 10, pictureBox8.Width - 20, 20 + k * (pictureBox8.Height - 40) / 10);
                graph8.DrawLine(pen0, 20 + k * (pictureBox8.Width - 40) / 10, 20, 20 + k * (pictureBox8.Width - 40) / 10, pictureBox8.Height - 20);
            }

            kh8 = k8 * ((pictureBox8.Width - 40) / Form1.Fr1.T) * Math.Pow(1.5, trackBar15.Value);
            kv8 = k8 * ((pictureBox8.Height - 40) / (Form1.g * Form1.Fr1.H)) * Math.Pow(1.5, trackBar16.Value);

            x_begin = 20;
            y_begin = (int)(pictureBox8.Height - 20 - kv8 * Form1.g * Form1.Fr1.h0);
            for (int i = 21; i <= pictureBox8.Width - 20; i++)
            {
                x_end = i;
                t = (x_end - 20) / kh8;
                if (t <= Form1.Fr1.T)
                {
                    Ep = Form1.g * (Form1.Fr1.h0 + Form1.Fr1.v0 * Form1.Fr1.sin * t - Form1.g * t * t / 2);
                }
                else
                {
                    Ep = 0;
                }
                y_end = (int)(pictureBox8.Height - 20 - kv8 * Ep);
                graph8.DrawLine(pen8, x_begin, y_begin, x_end, y_end);
                x_begin = x_end;
                y_begin = y_end;
            }

            pictureBox8.Image = bm8;
            pictureBox8.Refresh();
        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            DrawGraphic1();
        }
        private void trackBar2_Scroll(object sender, EventArgs e)
        {
            DrawGraphic1();
        }

        private void trackBar4_Scroll(object sender, EventArgs e)
        {
            DrawGraphic2();
        }
        private void trackBar3_Scroll(object sender, EventArgs e)
        {
            DrawGraphic2();
        }

        private void trackBar6_Scroll(object sender, EventArgs e)
        {
            DrawGraphic3();
        }
        private void trackBar5_Scroll(object sender, EventArgs e)
        {
            DrawGraphic3();
        }

        private void trackBar8_Scroll(object sender, EventArgs e)
        {
            DrawGraphic4();
        }
        private void trackBar7_Scroll(object sender, EventArgs e)
        {
            DrawGraphic4();
        }

        private void trackBar10_Scroll(object sender, EventArgs e)
        {
            DrawGraphic5();
        }
        private void trackBar9_Scroll(object sender, EventArgs e)
        {
            DrawGraphic5();
        }

        private void trackBar11_Scroll(object sender, EventArgs e)
        {
            DrawGraphic6();
        }
        private void trackBar12_Scroll(object sender, EventArgs e)
        {
            DrawGraphic6();
        }

        private void trackBar14_Scroll(object sender, EventArgs e)
        {
            DrawGraphic7();
        }
        private void trackBar13_Scroll(object sender, EventArgs e)
        {
            DrawGraphic7();
        }

        private void trackBar16_Scroll(object sender, EventArgs e)
        {
            DrawGraphic8();
        }
        private void trackBar15_Scroll(object sender, EventArgs e)
        {
            DrawGraphic8();
        }
    }
}
