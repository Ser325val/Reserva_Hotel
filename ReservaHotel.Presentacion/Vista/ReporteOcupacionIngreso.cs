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
    public partial class ReporteOcupacionIngreso : Form
    {
        Reporte_OcupacionIngreso reporte = new Reporte_OcupacionIngreso();
        public ReporteOcupacionIngreso()
        {
            InitializeComponent();
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            this.Owner.Show();
            this.Close();
        }

        private void btnGenerarReporte_Click(object sender, EventArgs e)
        {
            DateTime fechainicio = dtpFechaInicio.Value;
            DateTime fechafin = dtpFechaFin.Value;

            try
            {
                DataTable dtIngresos = reporte.ObtenerIngresos(fechainicio, fechafin);
                DataTable dtOcupacion = reporte.ObtenerOcupacion(fechainicio);

                if (dtIngresos.Rows.Count > 0)
                {
                    decimal ingresototal = Convert.ToDecimal(dtIngresos.Compute("SUM(IngresoTotal)", string.Empty));
                    lblIngresoTotal.Text = ingresototal.ToString("C");
                    dgvDetallesIngresos.DataSource = dtIngresos;
                }
                if (dtOcupacion.Rows.Count > 0)
                {
                    int ocupadas = Convert.ToInt32(dtOcupacion.Rows[0]["HabitacionesOcupadas"]);
                    int total = Convert.ToInt32(dtOcupacion.Rows[0]["TotalHabitaciones"]);
                    decimal tasa = (decimal)ocupadas / total * 100;
                    lblTasaOcupacion.Text = $"{tasa:N2}% ({ocupadas} / ({total}))";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al generar reportes" + ex.Message);
            }
        }

        private void dgvDetallesIngresos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void ReporteOcupacionIngreso_Load(object sender, EventArgs e)
        {
            dtpFechaInicio.MinDate= DateTime.Today;
            dtpFechaFin.MinDate= DateTime.Today;
            dgvDetallesIngresos.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
            dgvDetallesIngresos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
    }
}
