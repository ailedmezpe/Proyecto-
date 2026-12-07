using Npgsql;

namespace caca
{
    internal class Conexion
    {
        private string cadena =
            "Host=localhost;Port=5433;Username=postgres;Password=tucontrasena;Database=golcollec";

        public NpgsqlConnection Conectar()
        {
            NpgsqlConnection conexion = new NpgsqlConnection(cadena);
            conexion.Open();
            return conexion;
        }
    }
}
