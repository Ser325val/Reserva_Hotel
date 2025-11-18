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
    public partial class FrmAdmin : Form
    {
        public FrmAdmin(string nombre)
        {
            InitializeComponent();
            lblAdmi.Text = nombre;
        }

        private void lblAdmi_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Vuelva pronto Administrador!!","Agradecimiento",MessageBoxButtons.OK,MessageBoxIcon.Information);
            this.Close();
        }

        private void btnGestionarHabitacion_Click(object sender, EventArgs e)
        {
            FrmGestionar_Habitaciones nuevoform = new FrmGestionar_Habitaciones();
            nuevoform.Owner = this;
            nuevoform.Show();
            this.Hide();
        }

        private void btnGestionarServicioAd_Click(object sender, EventArgs e)
        {
            FrmGestionar_Servicios nuevoform = new FrmGestionar_Servicios();
            nuevoform.Owner = this;
            nuevoform.Show();
            this.Hide();
        }

        private void btnReporteOcupIngr_Click(object sender, EventArgs e)
        {
            ReporteOcupacionIngreso nuevoform = new ReporteOcupacionIngreso();
            nuevoform.Owner = this;
            nuevoform.Show();
            this.Hide();
        }

        private void btnGestionarCliente_Click(object sender, EventArgs e)
        {
            frmGestionarCliente nuevoform = new frmGestionarCliente();
            nuevoform.Owner = this;
            nuevoform.Show();
            this.Hide();
        }
    }
}
