using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.WebSockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            textBox1.Text = "250";
            textBox2.Text = (pictureBox1.Width / 2).ToString();
            textBox3.Text = (pictureBox1.Height / 2).ToString();
            bmp = new Bitmap(pictureBox1.Width, pictureBox1.Height);
            grp = Graphics.FromImage(bmp);
        }

        Bitmap bmp;
        Graphics grp;
        Random rnd = new Random();

        private void button1_Click(object sender, EventArgs e)
        {
            grp.Clear(pictureBox1.BackColor);
            int num_of_dots = int.Parse(textBox1.Text);
            Point[] points = new Point[num_of_dots];

            for (int i = 0; i < num_of_dots; i++)
            {
                points[i] = new Point(rnd.Next(2, pictureBox1.Width - 2), rnd.Next(2, pictureBox1.Height - 2));
                grp.FillEllipse(new SolidBrush(Color.Blue), points[i].X - 2, points[i].Y - 2, 4, 4);
            }

            Point minPoint = new Point(pictureBox1.Width, pictureBox1.Height);
            Point maxPoint = new Point(0, 0);

            for (int i = 0; i < num_of_dots; i++)
            {
                if (points[i].X < minPoint.X)
                    minPoint.X = points[i].X;
                if (points[i].Y < minPoint.Y)
                    minPoint.Y = points[i].Y;
                if (points[i].X > maxPoint.X)
                    maxPoint.X = points[i].X;
                if (points[i].Y > maxPoint.Y)
                    maxPoint.Y = points[i].Y;
            }

            grp.DrawRectangle(Pens.Red, minPoint.X - 2, minPoint.Y - 2, maxPoint.X - minPoint.X + 2, maxPoint.Y - minPoint.Y + 2);
            pictureBox1.Image = bmp;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            grp.Clear(pictureBox1.BackColor);

            int red_dots = int.Parse(textBox1.Text) / 2;
            int blue_dots = int.Parse(textBox1.Text) / 2;

            Point[] red_points = new Point[red_dots];
            Point[] blue_points = new Point[blue_dots];

            for (int i = 0; i < red_dots; i++)
            {
                red_points[i] = new Point(rnd.Next(2, pictureBox1.Width - 2), rnd.Next(2, pictureBox1.Height - 2));
                grp.FillEllipse(new SolidBrush(Color.Red), red_points[i].X - 2, red_points[i].Y - 2, 4, 4);
            }

            for (int i = 0; i < blue_dots; i++)
            {
                blue_points[i] = new Point(rnd.Next(2, pictureBox1.Width - 2), rnd.Next(2, pictureBox1.Height - 2));
                grp.FillEllipse(new SolidBrush(Color.Blue), blue_points[i].X - 2, blue_points[i].Y - 2, 4, 4);
                Point closest = red_points[0];
                int closest_distance = int.MaxValue;

                for (int j = 0; j < red_dots; j++)
                {
                    int red_distance = (int)Math.Pow(red_points[j].X - blue_points[i].X, 2) + (int)Math.Pow(red_points[j].Y - blue_points[i].Y, 2);

                    if (red_distance < closest_distance)
                    {
                        closest_distance = (int)red_distance;
                        closest = red_points[j];
                    }
                }

                grp.DrawLine(Pens.Green, closest, blue_points[i]);
            }

            pictureBox1.Image = bmp;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            grp.Clear(pictureBox1.BackColor);

            Point main = new Point(int.Parse(textBox2.Text), int.Parse(textBox3.Text));
            grp.FillEllipse(new SolidBrush(Color.Red), main.X - 2, main.Y - 2, 4, 4);

            int num_of_dots = int.Parse(textBox1.Text);
            Point[] points = new Point[num_of_dots];

            int min_distance = int.MaxValue;

            for (int i = 0; i < num_of_dots; i++)
            {
                points[i] = new Point(rnd.Next(2, pictureBox1.Width - 2), rnd.Next(2, pictureBox1.Height - 2));
                grp.FillEllipse(new SolidBrush(Color.Blue), points[i].X - 2, points[i].Y - 2, 4, 4);
                int distance = (int)Math.Pow(main.X - points[i].X, 2) + (int)Math.Pow(main.Y - points[i].Y, 2);
                distance = (int)Math.Sqrt(distance);
                if (distance < min_distance)
                {
                    min_distance = distance;
                }
            }

            min_distance -= 2;
            grp.DrawEllipse(Pens.Green, main.X - min_distance, main.Y - min_distance, min_distance * 2, min_distance * 2);

            pictureBox1.Image = bmp;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            textBox1.Text = "250";
            textBox2.Text = (pictureBox1.Width / 2).ToString();
            textBox3.Text = (pictureBox1.Height / 2).ToString();
            grp.Clear(pictureBox1.BackColor);
            pictureBox1.Image = bmp;
        }
    }
}
