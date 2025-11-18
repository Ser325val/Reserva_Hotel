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
    public partial class frmGestionarCliente : Form
    {
        GestionClientes gestion = new GestionClientes();
        private int idClienteSeleccionado = 0;
        public frmGestionarCliente()
        {
            InitializeComponent();
            CargarInventarioClientes();
            LimpiarCampos();
        }

        private void CargarInventarioClientes()
        {
            try
            {
                dgvClientes.DataSource = gestion.ObtenerTodosClientes();
                // Asegurar que las columnas se ajusten bien
                dgvClientes.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar clientes: " + ex.Message);
            }
        }
        private void LimpiarCampos()
        {
            txtNombre.Text = string.Empty;
            txtApellido.Text = string.Empty;
            txtDni.Text = string.Empty;
            txtNumero.Text = string.Empty;
            txtEmail.Text = string.Empty;
            lblFrecuencia.Text = "Reservas Realizadas: 0"; // Reiniciar la métrica
            idClienteSeleccionado = 0;
            txtNombre.Focus();
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            this.Owner.Show();
            this.Close();
        }

        private void dgvClientes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        //    if (e.RowIndex >= 0)
        //    {
        //        // Obtener el ID y cargar campos para edición
        //        DataGridViewRow row = dgvClientes.Rows[e.RowIndex];

        //        // 1. Asignar el ID de control
        //        idClienteSeleccionado = Convert.ToInt32(row.Cells["ID_Cliente"].Value);

        //        // 2. Cargar los campos de edición
        //        txtNombre.Text = row.Cells["Nombre"].Value.ToString();
        //        txtApellido.Text = row.Cells["Apellido"].Value.ToString();
        //        txtDni.Text = row.Cells["Dni"].Value.ToString();
        //        txtNumero.Text = row.Cells["Num_Telf"].Value.ToString();
        //        txtEmail.Text = row.Cells["Email"].Value.ToString();

        //        // 3. Actualizar la métrica de frecuencia para el cliente seleccionado

        }
        //}
        // 1. Evento al hacer clic en una fila del DataGridView


        // 3. Método para obtener y mostrar la frecuencia
        private void ActualizarFrecuencia()
        {
            if (idClienteSeleccionado > 0)
            {
                // Llama a la Capa de Datos para contar las reservas
                int numReservas = gestion.ContarReservasCliente(idClienteSeleccionado);

                string nivel = "\n(Nivel regular)";
                if (numReservas >= 5)
                {
                    nivel = " (Nivel GOLD)";
                }
                else if (numReservas >= 2)
                {
                    nivel = " (Nivel Silver)";
                }

                lblFrecuencia.Text = $"Reservas Realizadas: {numReservas}{nivel}";
            }
            else
            {
                lblFrecuencia.Text = "Reservas: 0";
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            // 1. Captura de datos
            string nombre = txtNombre.Text;
            string apellido = txtApellido.Text;
            string dni = txtDni.Text;
            string telefono = txtNumero.Text;
            string email = txtEmail.Text;

            // 2. Validación básica
            if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(dni))
            {
                MessageBox.Show("El Nombre y DNI son campos obligatorios.", "Validación");
                return;
            }

            try
            {
                // 3. Llamada a la Capa de Datos (maneja INSERT o UPDATE según idClienteSeleccionado)
                gestion.GuardarCliente(idClienteSeleccionado, nombre, apellido, dni, telefono, email);

                MessageBox.Show("Cliente guardado con éxito.");
                CargarInventarioClientes(); // Refrescar el DGV
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar cliente: " + ex.Message);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idClienteSeleccionado > 0)
            {
                DialogResult result = MessageBox.Show($"¿Está seguro de eliminar al cliente con ID {idClienteSeleccionado}?", "Confirmar Eliminación", MessageBoxButtons.YesNo);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        gestion.EliminarCliente(idClienteSeleccionado);
                        MessageBox.Show("Cliente eliminado con éxito.");
                        CargarInventarioClientes();
                        LimpiarCampos();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error al eliminar cliente. Posiblemente existan reservas asociadas: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Seleccione un cliente de la lista para eliminar.", "Advertencia");
            }
        }

        private void frmGestionarCliente_Load(object sender, EventArgs e)
        {

        }

        private void dgvClientes_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvClientes.SelectedRows.Count > 0)
            {
                // Obtener la primera fila seleccionada (asumiendo selección de una sola fila).
                // Se usa SelectedRows[0] porque es la primera fila del grupo seleccionado.
                DataGridViewRow row = dgvClientes.SelectedRows[0];

                // -----------------------------------------------------
                // El bloque de código de tu CellContentClick adaptado empieza aquí
                // -----------------------------------------------------

                // 1. Asignar el ID de control
                // Se usa ?.ToString() ?? string.Empty para manejar valores nulos de forma segura.
                idClienteSeleccionado = Convert.ToInt32(row.Cells["ID_Cliente"].Value);

                // 2. Cargar los campos de edición
                txtNombre.Text = row.Cells["Nombre"].Value?.ToString() ?? string.Empty;
                txtApellido.Text = row.Cells["Apellido"].Value?.ToString() ?? string.Empty;
                txtDni.Text = row.Cells["Dni"].Value?.ToString() ?? string.Empty;
                txtNumero.Text = row.Cells["Num_Telf"].Value?.ToString() ?? string.Empty;
                txtEmail.Text = row.Cells["Email"].Value?.ToString() ?? string.Empty;

                // 3. Actualizar la métrica de frecuencia para el cliente seleccionado
                // (Tu código para este punto)
                ActualizarFrecuencia();
            }
            else
            {
                // Opcional: Limpiar los campos si no hay ninguna fila seleccionada
                txtNombre.Text = string.Empty;
                txtApellido.Text= string.Empty;
                txtDni.Text= string.Empty;
                txtNumero.Text= string.Empty;
                txtEmail.Text= string.Empty;
            }
            
        }
    }
}
