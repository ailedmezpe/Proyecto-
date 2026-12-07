using Npgsql;
using System;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace caca
{
    public partial class Forminisiosesion : Form
    {
        public Forminisiosesion()
        {
            InitializeComponent();
        }

        private void Forminisiosesion_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                Conexion conexion = new Conexion();

                using (NpgsqlConnection conn = conexion.Conectar())
                {
                    string consulta = "SELECT * FROM usuarios WHERE correo = @correo AND contrasena = @contrasena";

                    NpgsqlCommand cmd = new NpgsqlCommand(consulta, conn);

                    cmd.Parameters.AddWithValue("@correo", textBox1.Text);
                    cmd.Parameters.AddWithValue("@contrasena", textBox2.Text);

                    NpgsqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        MessageBox.Show("Inicio de sesión exitoso");

                        MENU menu = new MENU();
                        menu.Show();

                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Usuario o contraseña incorrectos");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void label5_Click(object sender, EventArgs e)
        {
            crearcuenta registro = new crearcuenta();
            registro.Show();

            this.Hide();
        }
    }
}