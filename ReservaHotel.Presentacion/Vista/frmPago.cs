using ReservaHotel.Business;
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
    public partial class frmPago : Form
    {
        private PagoService _pagoService = new PagoService();
        public frmPago()
        {
            InitializeComponent();
            txtCodigoReserva.TextChanged += txtCodigoReserva_TextChanged_1;
        }

        private void frmPago_Load(object sender, EventArgs e)
        {

        }

        private void btnRealizarPago_Click(object sender, EventArgs e)
        {
            // TODO: Aquí iría la lógica para procesar el pago y registrarlo en la tabla Pagos
            // 1. RECOGER DATOS Y VALIDAR

            if (!int.TryParse(txtCodigoReserva.Text, out int idReserva) || idReserva <= 0)
            {
                MessageBox.Show("Ingrese un Código de Reserva válido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!decimal.TryParse(txtMonto.Text.Replace("S/", "").Trim(), out decimal montoTotal) || montoTotal <= 0)
            {
                MessageBox.Show("El monto a pagar es inválido o cero.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Determinar el método de pago seleccionado
            string metodoPago = "";
            if (rdbTarjeta.Checked) metodoPago = "Tarjeta de credito o debito";
            else if (rdbBilletera.Checked) metodoPago = "Billeteras digitales";
            else if (rdbTransferencia.Checked) metodoPago = "Transferencia bancaria";
            else
            {
                MessageBox.Show("Debe seleccionar un método de pago.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. LLAMAR AL SERVICIO Y PROCESAR
            try
            {
                _pagoService.ProcesarYRegistrarPago(idReserva, montoTotal, metodoPago);

                MessageBox.Show($"Pago por {montoTotal.ToString("C")} registrado con éxito para la Reserva #{idReserva}.",
                                "Pago Exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Close();
                FrmUsuario1 usuario = new FrmUsuario1("de nuevo");
                usuario.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Fallo al registrar el pago: {ex.Message}", "Error de Procesamiento", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void txtCodigoReserva_TextChanged_1(object sender, EventArgs e)
        {
            txtMonto.Clear(); // Limpiar el monto al cambiar el ID

            if (int.TryParse(txtCodigoReserva.Text, out int idReserva))
            {
                if (idReserva > 0)
                {
                    try
                    {
                        // Llama al servicio para obtener la suma de los dos montos
                        decimal montoTotal = _pagoService.CalcularMontoTotalReserva(idReserva);

                        // Rellena el campo Monto con el total formateado como moneda
                        txtMonto.Text = montoTotal.ToString("C");
                    }
                    catch (Exception ex)
                    {
                        // Captura la excepción lanzada por PagoService (ej: Reserva no existe o Monto es 0)
                        txtMonto.Text = "N/A";
                        MessageBox.Show(ex.Message, "Error de Cálculo"); // Opcional para debug
                    }
                }
            }
        }

        private void txtMonto_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
