using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ReservaHotel.Data;
using ReservaHotel.Data.Repositories;

namespace ReservaHotel.Presentacion.Vista
{
    public partial class RegistroCliente : Form
    {
        Registro registro = new Registro();
        public int HabitacionID { get; set; }
        public RegistroCliente()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string nombre = txtNombre.Text.Trim();
                string apellido = txtApellido.Text.Trim();
                string dni = txtDni.Text.Trim();
                string numtelf = txtNumtelf.Text.Trim();
                string email = txtEmail.Text.Trim();

                int id = registro.ObtenerCrearCliente(
                    nombre,
                    apellido,
                    dni,
                    numtelf,
                    email);

                if (id > 0)
                {
                    MessageBox.Show("Cliente Registrado Exitosamente con ID: " + id,
                                    "Registro con éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Limpiar campos para nuevo registro
                    txtNombre.Clear();
                    txtApellido.Clear();
                    txtDni.Clear();
                    txtNumtelf.Clear();
                    txtEmail.Clear();

                    //Fechas desde ReservaView si está abierta
                    var reservaView = Application.OpenForms.OfType<ReservaView>().FirstOrDefault();
                    DateTime entrada = DateTime.Now;
                    DateTime salida = DateTime.Now;

                    if (reservaView != null)
                    {
                        entrada = reservaView.dtpEntrada.Value;
                        salida = reservaView.dtpSalida.Value;
                    }

                    //Abrir el formulario ReservaHabitacion con parámetros
                    frmReservaHabitacion reservaForm = new frmReservaHabitacion(id, entrada, salida, this.HabitacionID);
                    reservaForm.Show();
                    // Cerrar el formulario actual de RegistroCliente
                    this.Close();
                    reservaView.Close();
                }
                else
                {
                    MessageBox.Show("No se pudo registrar el cliente. Revisa la conexión o los datos.",
                                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar cliente: " + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RegistroCliente_Load(object sender, EventArgs e)
        {

        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            // Buscar una instancia abierta de LoginForm
            var openReservaView = Application.OpenForms.OfType<ReservaView>().FirstOrDefault();

            if (openReservaView != null)
            {
                // Si existe, mostrarla y traerla al frente
                openReservaView.Show();
                openReservaView.BringToFront();
            }
            else
            {
                // Si no existe, crear una nueva instancia y mostrarla
                var ReservaView = new ReservaView();
                ReservaView.Show();
            }

            // Cerrar el formulario de Registro (libera recursos)
            this.Close();
        }

    }
}
