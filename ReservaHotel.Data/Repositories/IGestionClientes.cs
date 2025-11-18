using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReservaHotel.Data.Repositories
{
    public interface IGestionClientes
    {
        DataTable ObtenerTodosClientes();
        int ContarReservasCliente(int idCliente);
        void GuardarCliente(int idCliente, string nombre, string apellido, string dni, string telefono, string email);
        void EliminarCliente(int idCliente);
    }
}
