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
using ReservaHotel.Data.DataAcessor;
using ReservaHotel.Data.Entitys;

namespace ReservaHotel.Presentacion.Vista
{
    public partial class FrmNuevaInterfaz : Form
    {
        private static readonly string conn = "Integrated Security = SSPI; Persist Security Info = False; Initial Catalog = Reserva_Hotel; Data Source = Sergio; TrustServerCertificate=True; Encrypt=False;";

        public FrmNuevaInterfaz()
        {
            InitializeComponent();

            // Llama al método de configuración para vincular los eventos
            ConfigurarEventosCantidad();
        }
        private void ConfigurarEventosCantidad()
        {
            // Asignar el mismo manejador a todos los TextBox de cantidad

            // Los TextBoxes de los servicios anteriores a la imagen:
            txtCantComida.TextChanged += Cantidad_TextChanged;
            txtCantSpaMasajes.TextChanged += Cantidad_TextChanged;
            txtCantPiscinaJacuzzi.TextChanged += Cantidad_TextChanged;
            txtCantYogaGym.TextChanged += Cantidad_TextChanged;

            // Los TextBoxes de la imagen actual:
            txtCantBarLounge.TextChanged += Cantidad_TextChanged;
            txtCantTransporte.TextChanged += Cantidad_TextChanged;
            txtCantAlojamiento.TextChanged += Cantidad_TextChanged;
            txtCantWifiPremiun.TextChanged += Cantidad_TextChanged;

            chbComida.CheckedChanged += Control_ValorCambiado;
            chbSpaOMasajes.CheckedChanged += Control_ValorCambiado;
            chbPiscinaOJacuzzi.CheckedChanged += Control_ValorCambiado;
            chbYogaOGym.CheckedChanged += Control_ValorCambiado;
            chbBarOLounge.CheckedChanged += Control_ValorCambiado;
            chbTransporte.CheckedChanged += Control_ValorCambiado;
            chbMascotas.CheckedChanged += Control_ValorCambiado;
            chbWifiPremiun.CheckedChanged += Control_ValorCambiado;

        }
        private void Control_ValorCambiado(object sender, EventArgs e)
        {
            // Llama a la función que contiene la lógica de suma actualizada
            CalcularTotalPagar();
        }

        // Único manejador de eventos que solo llama a la función de cálculo
        private void Cantidad_TextChanged(object sender, EventArgs e)
        {
            CalcularTotalPagar();
        }


        private decimal ObtenerValorPrecio(Label lblPrecio)
        {
            // Obtiene el texto de la etiqueta
            string textoPrecio = lblPrecio.Text;
            decimal valorPrecio = 0m;

            // Intenta parsear el valor. Usa NumberStyles.Currency para manejar el símbolo de moneda.
            // Asume la cultura de tu sistema, que debería manejar "S/".
            if (decimal.TryParse(textoPrecio,
                                 System.Globalization.NumberStyles.Currency,
                                 System.Globalization.CultureInfo.CurrentCulture,
                                 out valorPrecio))
            {
                return valorPrecio;
            }

            // Si falla el parseo (precio no encontrado o mal formato), retorna 0.
            return 0m;
        }
        private int ObtenerCantidad(TextBox txtCantidad)
        {
            int cantidad = 0;
            // Intenta parsear el texto a entero. Si tiene éxito, actualiza 'cantidad'.
            int.TryParse(txtCantidad.Text, out cantidad);

            // Si el parseo falló o el valor es negativo, retorna 0.
            return Math.Max(0, cantidad);
        }

        private void CalcularTotalPagar()
        {
            decimal total = 0m;

            // 1. COMIDA: Solo sumar si chkComida está marcado
            if (chbComida.Checked)
            {
                total += ObtenerValorPrecio(lblPrecioComida) * ObtenerCantidad(txtCantComida);
            }

            // 2. SPA: Solo sumar si chkSpaMasajes está marcado
            if (chbSpaOMasajes.Checked)
            {
                total += ObtenerValorPrecio(lblPrecioSpaMasajes) * ObtenerCantidad(txtCantSpaMasajes);
            }

            // 3. PISCINA: Solo sumar si chkPiscinaJacuzzi está marcado
            if (chbPiscinaOJacuzzi.Checked)
            {
                total += ObtenerValorPrecio(lblPrecioPiscinaJacuzzi) * ObtenerCantidad(txtCantPiscinaJacuzzi);
            }

            // 4. YOGA: Solo sumar si chkYogaGym está marcado
            if (chbYogaOGym.Checked)
            {
                total += ObtenerValorPrecio(lblPrecioYogaGym) * ObtenerCantidad(txtCantYogaGym);
            }

            // 5. BAR: Solo sumar si chkBarLounge está marcado
            if (chbBarOLounge.Checked)
            {
                total += ObtenerValorPrecio(lblPrecioBarLounge) * ObtenerCantidad(txtCantBarLounge);
            }

            // 6. TRANSPORTE: Solo sumar si chkTransporte está marcado
            if (chbTransporte.Checked)
            {
                total += ObtenerValorPrecio(lblPrecioTransporte) * ObtenerCantidad(txtCantTransporte);
            }

            // 7. MASCOTAS: Solo sumar si chkAlojamiento está marcado
            if (chbMascotas.Checked)
            {
                total += ObtenerValorPrecio(lblPrecioAlojamiento) * ObtenerCantidad(txtCantAlojamiento);
            }

            // 8. WIFI: Solo sumar si chkWifiPremiun está marcado
            if (chbWifiPremiun.Checked)
            {
                total += ObtenerValorPrecio(lblPrecioWifiPremiun) * ObtenerCantidad(txtCantWifiPremiun);
            }

            // Mostrar el resultado en el TextBox txtTotalPagar, formateado como moneda.
            txtTotalPagar.Text = total.ToString("C");
        }

        private void FrmNuevaInterfaz_Load_1(object sender, EventArgs e)
        {
            // --- Obtener y mostrar precios de Servicios Adicionales ---

            // ID 1: Comida
            lblPrecioComida.Text = DatosBD.ObtenerPrecioServicio(1);

            // ID 2: Spa o Masajes
            lblPrecioSpaMasajes.Text = DatosBD.ObtenerPrecioServicio(2);

            // ID 3: Piscina o Jacuzzi
            lblPrecioPiscinaJacuzzi.Text = DatosBD.ObtenerPrecioServicio(3);

            // ID 4: Yoga o Gimnasio
            lblPrecioYogaGym.Text = DatosBD.ObtenerPrecioServicio(4);

            // ID 5: Bar o Lounge
            lblPrecioBarLounge.Text = DatosBD.ObtenerPrecioServicio(5);

            // ID 6: Transporte
            lblPrecioTransporte.Text = DatosBD.ObtenerPrecioServicio(6);

            // ID 7: Alojamiento Mascotas
            lblPrecioAlojamiento.Text = DatosBD.ObtenerPrecioServicio(7);

            // ID 8: WIFI Premium
            lblPrecioWifiPremiun.Text = DatosBD.ObtenerPrecioServicio(8);
        }

        // Modificación en FrmNuevaInterfaz.cs
        public List<Detalles_Servicios> ObtenerDetallesServicios(int idReserva)
        {
            var listaDetalles = new List<Detalles_Servicios>();

            // Definición de servicios (ID de la BD y sus controles) -
            var servicios = new List<(int id, Label lblPrecio, TextBox txtCant, CheckBox chb)>
    {
        // ID de la BD |  Precio Label      | Cantidad TextBox   | CheckBox
        (1, lblPrecioComida, txtCantComida, chbComida),
        (2, lblPrecioSpaMasajes, txtCantSpaMasajes, chbSpaOMasajes),
        (3, lblPrecioPiscinaJacuzzi, txtCantPiscinaJacuzzi, chbPiscinaOJacuzzi),
        (4, lblPrecioYogaGym, txtCantYogaGym, chbYogaOGym),
        (5, lblPrecioBarLounge, txtCantBarLounge, chbBarOLounge),
        (6, lblPrecioTransporte, txtCantTransporte, chbTransporte),
        (7, lblPrecioAlojamiento, txtCantAlojamiento, chbMascotas),
        (8, lblPrecioWifiPremiun, txtCantWifiPremiun, chbWifiPremiun)
    };

            foreach (var servicio in servicios)
            {
                if (servicio.chb.Checked)
                {
                    int cantidad = ObtenerCantidad(servicio.txtCant);

                    if (cantidad > 0)
                    {
                        decimal precioVenta = ObtenerValorPrecio(servicio.lblPrecio);
                        decimal precioTotal = precioVenta * cantidad;

                        var detalle = new Detalles_Servicios
                        {
                            ID_Reserva = idReserva, // Usa el parámetro validado
                            ID_ServiciosAd = servicio.id,
                            Cantidad = cantidad,
                            Precio_Venta = precioVenta,
                            Precio_Total = precioTotal
                        };

                        listaDetalles.Add(detalle);
                    }
                }
            }
            return listaDetalles;
        }

        private void btnAgregarServicios_Click(object sender, EventArgs e)
        {
            int idReserva;

            // 1. VALIDACIÓN DE ENTRADA (txtIDReserva)
            if (!int.TryParse(txtIDReserva.Text, out idReserva) || idReserva <= 0)
            {
                MessageBox.Show("Por favor, ingrese un Código de Reserva válido (solo números).", "Error de Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtIDReserva.Focus();
                return;
            }

            // Asumiendo que 'conn' es tu cadena de conexión (connectionString)
            string connectionString = conn;

            try
            {
                // 2. VERIFICAR EXISTENCIA DE LA RESERVA EN LA BD
                if (!DatosBD.VerificarExisteReserva(idReserva))
                {
                    MessageBox.Show($"La reserva con código {idReserva} no existe. Por favor, verifique el código.", "Reserva No Encontrada", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtIDReserva.Focus();
                    return;
                }

                // 3. RECOLECCIÓN DE SERVICIOS
                List<Detalles_Servicios> detallesParaGuardar = ObtenerDetallesServicios(idReserva);

                if (detallesParaGuardar.Count == 0)
                {
                    MessageBox.Show("No se seleccionó ningún servicio con cantidad mayor a cero para guardar.", "Información");
                    return;
                }

                // 4. INSERCIÓN CON TRANSACCIÓN
                using (SqlConnection conexion = new SqlConnection(connectionString))
                {
                    conexion.Open();
                    SqlTransaction transaccion = conexion.BeginTransaction();

                    try
                    {
                        // Se llama al método para insertar cada detalle en la BD
                        DatosBD.InsertarDetallesServicios(detallesParaGuardar, conexion, transaccion);

                        // Si todo fue bien, confirmamos los cambios
                        transaccion.Commit();

                        MessageBox.Show($"Servicios adicionales guardados exitosamente para la Reserva ID: {idReserva}.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Cierra la ventana y limpia la interfaz
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    catch (Exception exTrans)
                    {
                        // Si hay un fallo en la inserción, revertimos todo
                        transaccion.Rollback();
                        MessageBox.Show($"Error de Base de Datos al guardar los servicios: {exTrans.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception exGlobal)
            {
                MessageBox.Show($"Ocurrió un error: {exGlobal.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRegreso_Click(object sender, EventArgs e)
        {
            // Buscar una instancia abierta de LoginForm
            var openLogin = Application.OpenForms.OfType<Login>().FirstOrDefault();

            if (openLogin != null)
            {
                // Si existe, mostrarla y traerla al frente
                openLogin.Show();
                openLogin.BringToFront();
            }
            else
            {
                // Si no existe, crear una nueva instancia y mostrarla
                var login = new Login();
                login.Show();
            }

            // Cerrar el formulario de Registro (libera recursos)
            this.Close();
        }
    }
}
