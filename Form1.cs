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

namespace Gra1
{
    public partial class Form1 : Form
    {
        Point gracz = new Point(100,100);
        int speed = 25;
        public Form1()
        {
            InitializeComponent();
            this.DoubleBuffered = false;
            this.KeyDown += KeyClick;
            pictureBox1.Paint += Rysuj;
            pictureBox1.Invalidate();
        }
        private void KeyClick(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.W)
            {
                gracz.Y -= speed;
            }
            else if (e.KeyCode == Keys.S)
            {
                gracz.Y += speed;
            }
            else if (e.KeyCode == Keys.A)
            {
                gracz.X -= 1;
            }
            else if (e.KeyCode == Keys.D)
            {
                gracz.X += 1;
            }
        }
        private void Rysuj(object sender, PaintEventArgs e)
        {
            Brush brush =new SolidBrush(Color.Chartreuse);
            e.Graphics.FillRectangle(brush, gracz.X, gracz.Y, 50, 50);
        }
        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
