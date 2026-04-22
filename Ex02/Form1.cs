using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ex02
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            radioButton1.Checked = true;
            label2.Text = "Polegada:";
            textBox1.Text = "0,0";
            textBox2.Text = "0,0";
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            label2.Text = "Polegada:";
            textBox2.Text = "0,0";
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            label2.Text = "Pés:";
            textBox2.Text = "0,0";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (radioButton1.Checked)
            {
                if (double.TryParse(textBox1.Text, out double value))
                {
                    value /= 2.54;
                    textBox2.Text = value.ToString();
                }
                else
                {
                    MessageBox.Show("Entre com um valor válido!");
                }
            }
            if (radioButton2.Checked)
            {
                if (double.TryParse(textBox1.Text, out double value))
                {
                    value /= 30.48;
                    textBox2.Text = value.ToString();
                }
                else
                {
                    MessageBox.Show("Entre com um valor válido!");
                }
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
