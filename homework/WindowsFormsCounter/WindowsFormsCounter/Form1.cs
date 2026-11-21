using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsCounter
{
    public partial class Form1 : Form
    {
        int counter = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void labelUserNum_Click(object sender, EventArgs e)
        {

        }

        private void buttonPlus_Click(object sender, EventArgs e)
        {
            counter++;
            labelUserNum.Text = counter.ToString();
        }

        private void buttonMinus_Click(object sender, EventArgs e)
        {
            counter--;
            labelUserNum.Text = counter.ToString();
        }
    }
}
