using caca;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace proyecto
{
    public partial class cartass : Form
    {
        public cartass()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Producto comprado: Topps UEFA Champions League 24/25 ");

            comprafinal compra = new comprafinal();
            compra.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Producto comprado: Topps  Chrome UEFA 25/26 ");

            comprafinal compra = new comprafinal();
            compra.Show();
            this.Hide();
        }

      

        private void button3_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Producto comprado: Topps UEFA Champions League 25");
            comprafinal compra = new comprafinal();
            compra.Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {
            button1_Click(sender, e);
        }

        private void label10_Click(object sender, EventArgs e)
        {
            button2_Click(sender, e);
        }

       
    }
}
