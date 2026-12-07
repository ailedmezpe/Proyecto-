using proyecto;

namespace caca
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            Application.Run(new Forminisiosesion());

            Application.Run(new crearcuenta());

            Application.Run(new albumess());
        }
    }
}