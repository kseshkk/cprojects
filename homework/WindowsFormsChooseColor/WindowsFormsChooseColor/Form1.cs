using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsChooseColor
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void radioButtonRed_CheckedChanged(object sender, EventArgs e)
        {
           
        }

        private void radioButtonGreen_CheckedChanged(object sender, EventArgs e)
        {
            
        }

        private void radioButtonBlue_CheckedChanged(object sender, EventArgs e)
        {
            
        }

        private void buttonConfirm_Click(object sender, EventArgs e)
        {
            if (radioButtonRed.Checked)
                this.BackColor = Color.Red;
            else if (radioButtonGreen.Checked)
                this.BackColor = Color.Green;
            else if (radioButtonBlue.Checked)
                this.BackColor = Color.Blue;
        }
    }
}
