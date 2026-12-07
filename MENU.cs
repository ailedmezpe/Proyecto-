using proyecto;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace caca
{
    public partial class MENU : Form
    {
        public MENU()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            albumess albumes = new albumess();
            albumes.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            jerseys jersey = new jerseys();
            jersey.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            cartass cartas = new cartass();
            cartas.Show();
            this.Hide();
        }
    }
}
