using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReservaHotel.Data.Repositories
{
    public interface IServiciosAdicional
    {
        DataTable MostrarServicios();
        void GuardarServicio(int idServicio, string nombre, decimal precio);
        void EliminarServicio(int idServicio);
    }
}
