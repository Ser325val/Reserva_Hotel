using ReservaHotel.Business;
using ReservaHotel.Business.Models;
using ReservaHotel.Data.DataAcessor;
using ReservaHotel.Data.Entitys;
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
    public partial class frmReservaHabitacion : Form
    {
        private int idCliente;
        private DateTime fechaEntrada;
        private DateTime fechaSalida;
        private int _habitacionID;
        public frmReservaHabitacion(int clienteId, DateTime entrada, DateTime salida, int habitacionID)
        {
            InitializeComponent();

            // Guardar en variables privadas
            idCliente = clienteId;
            fechaEntrada = entrada;
            fechaSalida = salida;
            _habitacionID = habitacionID;
        }

        private void frmReservaHabitacion_Load(object sender, EventArgs e)
        {
            lblClienteId.Text = idCliente.ToString();
            txtEntrada.Text = fechaEntrada.ToString("yyyy-MM-dd");
            txtSalida.Text = fechaSalida.ToString("yyyy-MM-dd");
            txtFechaReserva.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
            CargarDatosHabitacion();
            lblEstado.Text = "aceptado";
        }

        private void CargarDatosHabitacion()
        {
            // Usar el ID de habitación aleatorio asignado
            HabitacionDetalle detalle = ModeloHotel.ObtenerDetalleHabitacion(this._habitacionID);

            if (detalle != null)
            {
                // Asignación a los Labels de la UI
                lblIDHabitacion.Text = detalle.ID.ToString();
                lblNumHabitacion.Text = detalle.Numero;
                lblTipoHabitacion.Text = detalle.Tipo;
                lblPrecio.Text = detalle.Precio.ToString("C"); // Precio base por noche
                                                               // Aquí puedes usar el Estado de la habitación (e.g., Disponible) si es relevante.
            }
            else
            {
                MessageBox.Show("Error crítico: La habitación asignada no pudo ser encontrada.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblIDHabitacion.Text = "N/A";
                lblPrecio.Text = "N/A";
            }
        }

        private void btnConfirmarReserva_Click(object sender, EventArgs e)
        {
            try
            {
                var reservaService = new ReservaService();
                decimal montoCalculado;

                // 1. Llamada a la capa Business para procesar la reserva
                int idReserva = reservaService.ConfirmarYCalcularReserva(
                    idCliente,
                    _habitacionID,
                    fechaEntrada,
                    fechaSalida,
                    out montoCalculado);

                if (idReserva > 0)
                {
                    // Cálculo de días para mostrar en el mensaje
                    TimeSpan diferencia = fechaSalida.Date - fechaEntrada.Date;
                    int dias = diferencia.Days;

                    MessageBox.Show($"Reserva #{idReserva} confirmada exitosamente.\nMonto total de la habitación ({dias} días): {montoCalculado.ToString("C")}",
                                    "Confirmación Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // TODO: Puedes redirigir al formulario de Pago aquí, pasándole idReserva y montoCalculado.
                    // Ejemplo: FrmPago pagoForm = new FrmPago(idReserva, montoCalculado); pagoForm.Show();
                    frmPago pago = new frmPago();
                    pago.Show();
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                // Captura excepciones de la capa Business/Data
                MessageBox.Show(ex.Message, "Error al Confirmar Reserva", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
