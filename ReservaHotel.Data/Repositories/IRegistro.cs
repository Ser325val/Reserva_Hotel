using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReservaHotel.Data.Repositories
{
    public interface IRegistro
    {
        int ObtenerCrearCliente(string nombre, string apellido, string dni, string numTelf, string email);
    }
}
