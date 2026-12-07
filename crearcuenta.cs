using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace caca
{
    public partial class crearcuenta : Form
    {
        public crearcuenta()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                Conexion conexion = new Conexion();

                using (NpgsqlConnection conn = conexion.Conectar())
                {
                    string consulta =
                    "INSERT INTO usuarios (correo, contrasena) VALUES (@correo, @contrasena)";

                    NpgsqlCommand cmd =
                    new NpgsqlCommand(consulta, conn);

                    cmd.Parameters.AddWithValue("@correo", textBox1.Text);
                    cmd.Parameters.AddWithValue("@contrasena", textBox2.Text);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Cuenta creada correctamente");

                    Forminisiosesion login = new Forminisiosesion();
                    login.Show();
                    this.Hide();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
