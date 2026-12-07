using System;
using System.Windows.Forms;
using caca;

namespace proyecto
{
    public partial class albumess : Form
    {
        public albumess()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Producto comprado: Album mundial de clubes 2025");

            comprafinal compra = new comprafinal();
            compra.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Producto comprado: Album mundial 2010");

            comprafinal compra = new comprafinal();
            compra.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Producto comprado: Album mundial 2026");

            comprafinal compra = new comprafinal();
            compra.Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {

        }
    }
}