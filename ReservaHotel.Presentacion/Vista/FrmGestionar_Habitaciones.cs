using Azure.Core;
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
    public partial class FrmGestionar_Habitaciones : Form
    {
        private Gestion_Habitaciones gestionhab = new Gestion_Habitaciones();
        private int idhabselec = 0;
        public FrmGestionar_Habitaciones()
        {
            InitializeComponent();
            CargarEstado();
            CargarTipo();
            CargarInventario();
        }

        private void CargarTipo()
        {
            cmbTipoHab.DataSource = gestionhab.CargarTipoHab();
            cmbTipoHab.DisplayMember = "Tipo_Habitacion";
            cmbTipoHab.ValueMember = "ID_TipoHabitacion";
        }

        private void CargarInventario()
        {
            dgvHabitaciones.DataSource = gestionhab.InventarioHab();
            dgvHabitaciones.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
            dgvHabitaciones.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            LimpiarPantalla();
        }

        private void LimpiarPantalla()
        {
            txtNumHab.Text = string.Empty;
            cmbTipoHab.SelectedIndex = -1;
            cmbEstado.SelectedItem = "Disponible";
            cmbEstado.SelectedIndex = 0;
            idhabselec = 0;
        }
        private void FrmGestionar_Habitaciones_Load(object sender, EventArgs e)
        {

        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string numhab = txtNumHab.Text;
            int idtipo;
            string estado;

            if (cmbTipoHab.SelectedValue == null)
            {
                MessageBox.Show("Debe seleccionar un tipo de habitacion", "Validacion", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            idtipo = (int)cmbTipoHab.SelectedValue;

            if (cmbEstado.SelectedItem == null)
            {
                MessageBox.Show("Debe seleccionar el estado de la habitacion", "Validacion", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            estado = cmbEstado.SelectedItem.ToString();
            if (string.IsNullOrWhiteSpace(numhab))
            {
                MessageBox.Show("El numero de habitacion no puede estar vacio", "Validacion", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            try
            {
                gestionhab.ModificarHab(idhabselec, numhab, idtipo, estado);

                MessageBox.Show("Se guardo con exito", "Exito al guardar", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarInventario();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar" + ex.Message);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idhabselec > 0)
            {
                if (MessageBox.Show("Esta seguro de eliminar esta habitacion?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    try
                    {
                        gestionhab.EliminarHab(idhabselec);
                        MessageBox.Show("La habitacion fue eliminada", "Habitacion Eliminada", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CargarInventario();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error al eliminar" + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Seleccione una habitacion de la lista para eliminar");
            }
        }

        private void dgvHabitaciones_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarPantalla();
        }

        private void CargarEstado()
        {
            cmbEstado.Items.Clear();
            cmbEstado.Items.Add("Disponible");
            cmbEstado.Items.Add("Ocupado");
            cmbEstado.Items.Add("Mantenimiento");
            cmbEstado.SelectedIndex = 0;
        }

        private void btnRegreso_Click(object sender, EventArgs e)
        {
            this.Owner.Show();
            this.Close();
        }

        private void cmbTipoHab_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dgvHabitaciones_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvHabitaciones.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvHabitaciones.SelectedRows[0];

                idhabselec = Convert.ToInt32(row.Cells["ID_Habitacion"].Value);
                txtNumHab.Text = row.Cells["Num_Habitacion"].Value?.ToString() ??string.Empty;
                cmbEstado.SelectedItem = row.Cells["Estado"].Value.ToString();
            }
        }
    }
}
