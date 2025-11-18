using ReservaHotel.Data.Repositories;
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
    public partial class FrmGestionar_Servicios : Form
    {
        ServiciosAdicional servicio = new ServiciosAdicional();
        private int idServicioSeleccionado = 0;
        public FrmGestionar_Servicios()
        {
            InitializeComponent();
            CargarInventarioServicios();
        }
        private void CargarInventarioServicios()
        {
            try
            {
                dgvServicios.DataSource = servicio.MostrarServicios();
                dgvServicios.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
                dgvServicios.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                LimpiarPantalla();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar servicios: " + ex.Message);
            }
        }

        // Método de Limpieza (Nuevo)
        private void LimpiarPantalla()
        {
            txtNombreServ.Text = string.Empty;
            txtPrecio.Text = string.Empty;
            idServicioSeleccionado = 0; // Prepara para la inserción
            txtNombreServ.Focus();
        }

        // Lógica para el botón Nuevo


        private void btnRegresar_Click(object sender, EventArgs e)
        {
            this.Owner.Show();
            this.Close();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string nombre = txtNombreServ.Text;
            decimal precio;

            //Validaciones
            if (string.IsNullOrWhiteSpace(nombre))
            {
                MessageBox.Show("El nombre del servicio no puede estar vacío.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            //Validación y conversión del precio
            if (!decimal.TryParse(txtPrecio.Text, out precio))
            {
                MessageBox.Show("Ingrese un precio válido (solo números)", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                //Llama a la Capa de Datos
                servicio.GuardarServicio(idServicioSeleccionado, nombre, precio);

                MessageBox.Show("Servicio guardado con éxito", "Exito al guardar", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarInventarioServicios(); // Refrescar la vista
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            // Verificamos que haya un servicio seleccionado (idServicioSeleccionado > 0)
            if (idServicioSeleccionado > 0)
            {
                // Pedir confirmación al usuario
                DialogResult result = MessageBox.Show(
                    $"¿Está seguro de eliminar el servicio con ID {idServicioSeleccionado}?",
                    "Confirmar Eliminación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        // Llamamos al método de la Capa de Datos
                        servicio.EliminarServicio(idServicioSeleccionado);

                        MessageBox.Show("Servicio eliminado con éxito", "Eliminación", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CargarInventarioServicios(); // Refrescar la vista
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error al eliminar el servicio: " + ex.Message, "Error de BD");
                    }
                }
            }
            else
            {
                MessageBox.Show("Seleccione un servicio de la lista para eliminar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void dgvServicios_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void btnNuevo_Click_1(object sender, EventArgs e)
        {
            LimpiarPantalla();
        }

        private void FrmGestionar_Servicios_Load(object sender, EventArgs e)
        {

        }

        private void dgvServicios_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvServicios.SelectedRows.Count>0)
            {
                DataGridViewRow fila = dgvServicios.SelectedRows[0];

                // 1. Capturamos el ID del servicio seleccionado
                // Esto le indica al botón Guardar que debe hacer un UPDATE
                idServicioSeleccionado = Convert.ToInt32(fila.Cells["ID_ServiciosAd"].Value);

                // 2. Cargamos los valores en los TextBoxes
                txtNombreServ.Text = fila.Cells["Nombre_Servicio"].Value.ToString();

                // El precio podría ser un decimal, lo cargamos como string
                txtPrecio.Text = fila.Cells["Precio"].Value.ToString();
            }
        }
    }
}
