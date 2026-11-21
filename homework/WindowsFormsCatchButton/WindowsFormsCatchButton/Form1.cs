using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsCatchButton
{
    public partial class Form1 : Form
    {

        int score = 0;
        Random rnd = new Random();
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonCatch_Click(object sender, EventArgs e)
        {
            score++;
            label1.Text = "Счет: " + score.ToString();
        }

        private void buttonCatch_MouseEnter(object sender, EventArgs e)
        {
            int newX = rnd.Next(10, this.ClientSize.Width - buttonCatch.Width);
            int newY = rnd.Next(10, this.ClientSize.Height - buttonCatch.Height);
            buttonCatch.Location = new Point(newX, newY);
        }
    }
}
