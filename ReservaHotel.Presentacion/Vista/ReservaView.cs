using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ReservaHotel.Business.Models;
using ReservaHotel.Data;
using ReservaHotel.Data.DataAcessor;

namespace ReservaHotel.Presentacion.Vista
{
    public partial class ReservaView : Form
    {
        public ReservaView()
        {
            InitializeComponent();
        }

        private void ReservaView_Load(object sender, EventArgs e)
        {
            int idBuscar1 = 1;
            string textodescrip1 = DatosBD.ObtenerDescripcion(idBuscar1);
            lblSimple.Text = textodescrip1;

            int idBuscar2 = 2;
            string textodescrip2 = DatosBD.ObtenerDescripcion(idBuscar2);
            lblDoble.Text = textodescrip2;

            int idBuscar3 = 3;
            string textodescrip3 = DatosBD.ObtenerDescripcion(idBuscar3);
            lblSuite.Text = textodescrip3;


            int idPrecio = 1;

            string textoprecio1 = DatosBD.ObtenerPrecio(idPrecio);
            lblPrecioSimple.Text = textoprecio1;

            int idPrecio2 = 2;
            string textoprecio2 = DatosBD.ObtenerPrecio(idPrecio2);
            lblPrecioDoble.Text = textoprecio2;

            int idPrecio3 = 3;
            string textoprecio3 = DatosBD.ObtenerPrecio(idPrecio3);
            lblPrecioSuite.Text = textoprecio3;

            dtpEntrada.MinDate = DateTime.Today;
            dtpSalida.MinDate = DateTime.Today;

        }

        private void lblDoble_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Owner.Show();
            this.Close();
        }

        private void btnSimple_Click(object sender, EventArgs e)
        {
            AbrirRegistroCliente(1);
        }

        private void dtpEntrada_ValueChanged(object sender, EventArgs e)
        {

        }

        private void AbrirRegistroCliente(int idTipoHabitacion)
        {
            // 1. Obtener una ID de Habitación ALEATORIA
            // La capa Data se encarga de seleccionar un ID_Habitacion que coincida con el ID_TipoHabitacion.
            int habitacionSeleccionadaID = ModeloHotel.ObtenerHabitacionIDAleatoria(idTipoHabitacion);

            if (habitacionSeleccionadaID > 0)
            {
                // 2. Abrir el formulario de registro y pasar el ID de la habitación seleccionada
                RegistroCliente registro = new RegistroCliente();
                registro.HabitacionID = habitacionSeleccionadaID; // Pasa el ID al formulario de registro
                registro.ShowDialog();
                //this.Close();
            }
            else
            {
                // Mensaje de advertencia si no se encontró ninguna habitación disponible (o si hubo un error de BD)
                MessageBox.Show("Error al asignar la habitación. No se encontró una habitación válida del tipo seleccionado.",
                                "Error de Asignación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnDoble_Click(object sender, EventArgs e)
        {
            AbrirRegistroCliente(2);
        }

        private void btnSuite_Click(object sender, EventArgs e)
        {
            AbrirRegistroCliente(3);
        }
    }
}
