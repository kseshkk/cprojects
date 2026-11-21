using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WindowsFormsAppCalculator
{
    public partial class Form1 : Form
    {
        double firstNumber;
        string operation;
        bool newNumber = true;


        public Form1()
        {
            InitializeComponent();
        }

        private void buttonNumber_Click(object sender, EventArgs e)
        {
            System.Windows.Forms.Button button = (System.Windows.Forms.Button)sender;

            if (newNumber)
            {
                textBox1.Text = button.Text;
                newNumber = false;
            }
            else
            {
                textBox1.Text += button.Text;
            }
        }

        private void buttonOperation_Click(object sender, EventArgs e)
        {
            System.Windows.Forms.Button button = (System.Windows.Forms.Button)sender;

            firstNumber = Convert.ToDouble(textBox1.Text);

            operation = button.Text;

            newNumber = true;
        }

        private void buttonEqual_Click(object sender, EventArgs e)
        {
            double secondNumber = Convert.ToDouble(textBox1.Text);
            double result = 0;

            switch (operation)
            {
                case "+":
                    result = firstNumber + secondNumber;
                    break;

                case "-":
                    result = firstNumber - secondNumber;
                    break;

                case "×":
                    result = firstNumber * secondNumber;
                    break;

                case "÷":
                    if (secondNumber == 0)
                    {
                        MessageBox.Show("На ноль делить нельзя!");
                        return;
                    }

                    result = firstNumber / secondNumber;
                    break;
            }

            textBox1.Text = result.ToString();

            newNumber = true;
        }

        private void buttonClear_Click(object sender, EventArgs e)
        {
            textBox1.Text = "0";

            firstNumber = 0;
            operation = "";

            newNumber = true;
        }
    }
}
