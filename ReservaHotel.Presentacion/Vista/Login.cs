using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace ReservaHotel.Presentacion.Vista
{
    public partial class Login : Form
    {
        public string TipoUsuario { get; set; }
        public string NombreUsuario { get; set; }

        public Login()
        {
            InitializeComponent();
        }
        SqlConnection conn = new SqlConnection("Integrated Security = SSPI; Persist Security Info = False; Initial Catalog = Reserva_Hotel; Data Source = Sergio; TrustServerCertificate=True; Encrypt=False;");

        public void Logear(string usuario, string contraseña)
        {
            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("Select Nombre, Tipo_Usuario from Usuarios where usuario=@usuario and contraseña=@contra", conn);
                cmd.Parameters.AddWithValue("@usuario", usuario);
                cmd.Parameters.AddWithValue("@contra", contraseña);
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);

                if (dt.Rows.Count == 1)
                {
                    // Almacenar los datos
                    this.NombreUsuario = dt.Rows[0][0].ToString();
                    this.TipoUsuario = dt.Rows[0][1].ToString();

                    // Establecer el resultado del diálogo y cerrar
                    this.DialogResult = DialogResult.OK;
                    this.Close(); // Cierra el formulario de Login

                    // **Elimina la lógica de apertura de FrmAdmin/FrmUsuario1 de aquí.**
                }

                else
                {
                    MessageBox.Show("Error usuario y/o contraseña son incorrectas", "Error login", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error" + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Logear(this.txtUsuario.Text, this.txtContraseña.Text);
        }

        private void Login_Load(object sender, EventArgs e)
        {

        }

        private void btnRegistro_Click(object sender, EventArgs e)
        {
            RegistroUsuario registroForm = new RegistroUsuario();
            registroForm.ShowDialog();
        }
    }
}
