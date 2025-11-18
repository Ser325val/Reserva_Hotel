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
    public partial class FrmUsuario1 : Form
    {
        public FrmUsuario1(string nombre)
        {
            InitializeComponent();
            lblUsua.Text = nombre;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Gracias por su visita, vuelva pronto!!","Agradecimiento",MessageBoxButtons.OK,MessageBoxIcon.Information);
            this.Close();
        }

        private void btnComprarServicio_Click(object sender, EventArgs e)
        {
            // Crear una instancia del formulario de servicios adicionales
            FrmNuevaInterfaz serviciosForm = new FrmNuevaInterfaz();

            // Mostrar el formulario
            serviciosForm.Show();
        }

        private void btnDisponibilidad_Click(object sender, EventArgs e)
        {
            ReservaView nuevoform = new ReservaView();
            nuevoform.Owner=this;
            nuevoform.Show();
            this.Hide();
        }
    }
}
