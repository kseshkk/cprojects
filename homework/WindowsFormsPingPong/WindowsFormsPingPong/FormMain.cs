using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsPingPong
{
    public partial class FormMain : Form
    {

        Rectangle ball;

        Rectangle paddleLeft, paddleRight;

        Bitmap bitmap;
        Graphics graphics;

        int ballDx;
        int ballDy;

        int paddleDy;

        int scoreLeft = 0;
        int scoreRight = 0;


        private void FormMain_Load(object sender, EventArgs e)
        {
            bitmap = new Bitmap(pictureBoxField.Width, pictureBoxField.Height);
            graphics = Graphics.FromImage(bitmap);

            ball = new Rectangle(pictureBoxField.Width / 2 - 10, pictureBoxField.Height / 2 - 10, 20, 20);
           
            paddleLeft = new Rectangle(10, pictureBoxField.Height / 2 - 50, 10, 100);
            paddleRight = new Rectangle(pictureBoxField.Width - 20, pictureBoxField.Height / 2 - 50, 10, 100);

            ballDx = 5;
            ballDy = 5;
            paddleDy = 10;

        }

        private void timerGame_Tick(object sender, EventArgs e)
        {
            ball.X += ballDx;
            ball.Y += ballDy;

            if (ball.Y + ball.Height >= bitmap.Height)
            {
                ballDy = -ballDy;
                ball.Y -= 5;
            }

            if (ball.Y <= 0)
            {
                ballDy = -ballDy;
                ball.Y += 5;
            }

            if(ball.X + ball.Width >= bitmap.Width)
            {

                scoreLeft++;
                labelLeft.Text = scoreLeft.ToString();

                ball.X = bitmap.Width / 2 - 10;
                ball.Y = bitmap.Height / 2 - 10;

                ballDx = -ballDx;
                ball.X -= 5;
            }

            if (ball.X <= 0)
            {
                scoreRight++;
                labelRight.Text = scoreRight.ToString();

                ball.X = bitmap.Width / 2 - 10;
                ball.Y = bitmap.Height / 2 - 10;

                ballDx = -ballDx;
                ball.X += 5;
            }

         
            if (ball.IntersectsWith(paddleLeft))
            {
                ballDx = -ballDx;
                ball.X = paddleLeft.X + paddleLeft.Width;
            }

         
            if (ball.IntersectsWith(paddleRight))
            {
                ballDx = -ballDx;
                ball.X = paddleRight.X - ball.Width;
            }

            graphics.Clear(Color.White);
            graphics.FillRectangle(Brushes.Red, ball);
            graphics.FillRectangle(Brushes.Black, paddleLeft);
            graphics.FillRectangle(Brushes.Black, paddleRight);
            pictureBoxField.Image = bitmap;
        }

        private void FormMain_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.W)
            {
                paddleLeft.Y -= paddleDy;
                            }
                if (paddleLeft.Y < 0)
                {
                    paddleLeft.Y = 0;
                }

            if (e.KeyCode == Keys.S)
            {
                paddleLeft.Y += paddleDy;
            }
                if (paddleLeft.Y + paddleLeft.Height > bitmap.Height)
                {
                    paddleLeft.Y = bitmap.Height - paddleLeft.Height;
                }

            if (e.KeyCode == Keys.Up)
            {
                paddleRight.Y -= paddleDy;
            }
            if (paddleRight.Y < 0)
            {
                paddleRight.Y = 0;
            }

            if (e.KeyCode == Keys.Down)
            {
                paddleRight.Y += paddleDy;
            }
            if (paddleRight.Y + paddleRight.Height > bitmap.Height)
            {
                paddleRight.Y = bitmap.Height - paddleRight.Height;
            }


            }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        public FormMain()
        {
            InitializeComponent();
        }
    }
}
