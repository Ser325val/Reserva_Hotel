using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ReservaHotel.Presentacion.Vista
{
    public partial class RegistroUsuario : Form
    {
        public RegistroUsuario()
        {
            InitializeComponent();
        }

        private void btnRegistrarUsuario_Click(object sender, EventArgs e)
        {
            string connectionString = "Integrated Security = SSPI; Persist Security Info = False; Initial Catalog = Reserva_Hotel; Data Source = Sergio; TrustServerCertificate=True; Encrypt=False;";

            string nombre = txtNombreRU.Text;
            string usuario = txtUsuarioRU.Text;
            string contraseña = txtContrasenaRU.Text;

            string tipoUsuario = "usuario";

            string query = "INSERT INTO Usuarios (Nombre, Usuario, Contraseña, Tipo_Usuario) " +
                           "VALUES (@Nombre, @Usuario, @Contraseña, @TipoUsuario)";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Nombre", nombre);
                cmd.Parameters.AddWithValue("@Usuario", usuario);
                cmd.Parameters.AddWithValue("@Contraseña", contraseña);
                cmd.Parameters.AddWithValue("@TipoUsuario", tipoUsuario);

                try
                {
                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();

                    if (rows > 0)
                    {
                        MessageBox.Show("Usuario registrado correctamente.", "Registro", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Abrir el formulario de login
                        Login login = new Login();
                        login.Show();

                        // Cerrar el formulario actual de registro
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("No se pudo registrar el usuario.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }
    }
}
