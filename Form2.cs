using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;

namespace Gra1
{
    public partial class Form2 : Form
    {
        Point gracz = new Point(0, 0);
        int r = 30;
        int vX = 5;
        int vY = 5;
        bool statTogle = true;
        int zadaneFps = 120;
        double speedX;
        double speedY;
        int sredniaZIluKlatek = 1;
        int odbicia = 0;
        double najwyzszeFps = 0;
        double najnizszeFps = double.MaxValue;
        bool isRunning = true;
        public Form2()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            pictureBox1.Paint += Rysuj;
            pictureBox1.Invalidate();
            this.KeyPress += KeyTogle;
            this.FormClosing += Stop;
            Thread thread = new Thread(new ThreadStart(WatekPoboczny));
            thread.Start();
        }

        private void Rysuj(object sender, PaintEventArgs e)
        {
            Brush brush = new SolidBrush(Color.LightSkyBlue);
            e.Graphics.FillEllipse(brush, gracz.X, gracz.Y, r, r);
        }

        private void Stop(object sender, FormClosingEventArgs e)
        {
            isRunning = false;
        }
        public void KeyTogle(object sender,KeyPressEventArgs e)
        {
            if (e.KeyChar == 'i')
            {
                if (statTogle)
                {
                    statTogle = false;
                    Invoke(new Action(() => fpsMax.Text = ""));
                    Invoke(new Action(() => odbiciaLabel.Text = ""));
                    Invoke(new Action(() => fpsMin.Text = ""));
                    Invoke(new Action(() => fpsLabel.Text = ""));
                    Invoke(new Action(() => odbiciaLabel.Text = ""));
                    Invoke(new Action(() => SpeedX.Text = ""));
                    Invoke(new Action(() => SpeedY.Text = ""));
                    Invoke(new Action(() => label1.Text = ""));
                    Invoke(new Action(() => label2.Text = ""));
                    Invoke(new Action(() => label3.Text = ""));
                    Invoke(new Action(() => label4.Text = ""));
                    Invoke(new Action(() => label5.Text = ""));
                    Invoke(new Action(() => label6.Text = ""));
                }
                else
                {
                    statTogle = true;
                    Invoke(new Action(() => label1.Text = "Fps :"));
                    Invoke(new Action(() => label2.Text = "MaxFps :"));
                    Invoke(new Action(() => label3.Text = "MinFps :"));
                    Invoke(new Action(() => label4.Text = "Odbicia :"));
                    Invoke(new Action(() => label5.Text = "SpeedX :"));
                    Invoke(new Action(() => label6.Text = "SpeedY :"));
                }
            }
        }
        private void WatekPoboczny()
        {
            Stopwatch sw = new Stopwatch();
            Stopwatch sw2 = new Stopwatch();
            double fps = 0;
            double korekcja = 0;
            for (int j = 0; j < 1; j++)
            {
                try
                {
                    Invoke(new Action(() => zadaneFpsLabel.Text = zadaneFps.ToString()));
                }
                catch 
                {
                    j--;
                }
            }
            int i = sredniaZIluKlatek;
            while (isRunning)
            {

                if (i >= sredniaZIluKlatek - 1 && statTogle)
                {
                    fps = Fps(sw);
                    sw.Restart();
                    i = 0;
                }
                else if (i >= sredniaZIluKlatek - 1)
                {
                    sw.Restart();
                    i = 0;
                }
                gracz.X += vX;
                gracz.Y += vY;

                if ((1000.0 * sredniaZIluKlatek) / sw.Elapsed.TotalMilliseconds > zadaneFps)
                {
                    while ((1000.0 * sredniaZIluKlatek) / sw.Elapsed.TotalMilliseconds > zadaneFps + korekcja)
                    {
                    }
                    if (fps < zadaneFps - 0.009)
                    {
                        korekcja += 0.01;
                    }
                    else if (fps > zadaneFps + 0.6)
                    {
                        korekcja -= 0.0001;
                    }

                }

                if (gracz.Y + r > pictureBox1.Height)
                {
                    vY *= -1;
                    odbicia++;
                }
                if (gracz.Y < 0)
                {
                    vY *= -1;
                    odbicia++;
                }
                if (gracz.X + r > pictureBox1.Width)
                {
                    vX *= -1;
                    odbicia++;
                }
                if (gracz.X < 0)
                {
                    vX *= -1;
                    odbicia++;
                }
                i++;
                try
                {
                    if (statTogle)
                    {
                        Invoke(new Action(() => odbiciaLabel.Text = odbicia.ToString()));
                    }
                }
                catch 
                {

                }
                pictureBox1.Invalidate();
            }
            
        }
        private double Fps(Stopwatch sw)
        {
            
            if (sw.Elapsed.TotalMilliseconds > 0)
            {
                double fps = (1000.0 * sredniaZIluKlatek) / sw.Elapsed.TotalMilliseconds;
                

                try
                {
                    if (fps > najwyzszeFps)
                    {
                        najwyzszeFps = fps;
                    }
                    else if (fps < najnizszeFps)
                    {
                        najnizszeFps = fps;
                    }
                    Invoke(new Action(() => fpsLabel.Text = fps.ToString()));
                    Invoke(new Action(() => fpsMax.Text = najwyzszeFps.ToString()));
                    Invoke(new Action(() => fpsMin.Text = najnizszeFps.ToString()));
                    Invoke(new Action(() => SpeedX.Text = (vX * fps).ToString() + " px/s"));
                    Invoke(new Action(() => SpeedY.Text = (vY * fps).ToString() + " px/s"));

                }
                catch 
                {
                        
                }
                return fps;
            }
            return 0;
        }
    }
}

