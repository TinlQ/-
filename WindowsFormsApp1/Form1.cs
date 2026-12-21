using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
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
        }

        private void exit_Click(object sender, EventArgs e)
        {
            Environment.Exit(0);
        }

        private void выйтиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Environment.Exit(0);
        }

        private void очиститьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
        }

        private void оПрограммеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form2 newF = new Form2();
            newF.Show();
        }

        private void calculate_Click(object sender, EventArgs e)
        {
            try
            {
                if (int)
                double x, y;
                double v1, v2, v3, v4, v5, v6, v7, v8, v9, v10, v11;

                //Расчеты
                v1 = Math.PI;
                v2 = v1 * x;
                v3 = Math.Cos(v2);
                v4 = 1.0 / 7.0;
                v5 = Math.Exp(x);
                v6 = 0.314 * v5;
                v7 = Math.Sqrt(y);
                v8 = v6 * v7;
                v9 = v4 - v8;
                v10 = Math.Pow(v3, 2);
                v11 = v10 / v9;
            }
  
         
            }
        }
    }

