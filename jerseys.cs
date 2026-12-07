using caca;

namespace proyecto
{
    public partial class jerseys : Form
    {
        public jerseys()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Producto comprado: Jersey Chivas Local 2026-2027");

            comprafinal compra = new comprafinal();
            compra.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Producto comprado: Jersey Juárez Local 2026-2027");

            comprafinal compra = new comprafinal();
            compra.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Producto comprado: Jersey Tigres Local 2026-2027");

            comprafinal compra = new comprafinal();
            compra.Show();
            this.Hide();
        }

        private void label12_Click(object sender, EventArgs e)
        {
            button1_Click(sender, e);
        }

        private void label10_Click(object sender, EventArgs e)
        {
            button2_Click(sender, e);
        }

        private void label11_Click(object sender, EventArgs e)
        {
            button3_Click(sender, e);
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}