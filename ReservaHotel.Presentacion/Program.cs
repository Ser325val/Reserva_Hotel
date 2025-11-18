using ReservaHotel.Presentacion.Vista;

namespace ReservaHotel.Presentacion
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Creamos la instancia del formulario de Login.
            Login loginForm = new Login();

            // Mostramos el login como un diálogo modal. El código se detiene aquí hasta que se cierra.
            if (loginForm.ShowDialog() == DialogResult.OK)
            {
                Form nextForm = null;

                // Decidimos qué formulario abrir basándonos en el TipoUsuario guardado
                if (loginForm.TipoUsuario == "admin")
                {
                    // Creamos el formulario de Admin
                    nextForm = new FrmAdmin(loginForm.NombreUsuario);
                }
                else if (loginForm.TipoUsuario == "usuario")
                {
                    // Creamos el formulario de Usuario (el que quieres que aparezca)
                    nextForm = new FrmUsuario1(loginForm.NombreUsuario);
                }

                // Si se seleccionó un formulario, lo ejecutamos como el nuevo formulario principal.
                if (nextForm != null)
                {
                    Application.Run(nextForm);
                }
            }

        }
    }
}