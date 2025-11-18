using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReservaHotel.Data.Repositories
{
    public interface IGestion_Habitaciones
    {
        DataTable CargarTipoHab();
        DataTable InventarioHab();
        void ModificarHab(int idhabitacion, string numhab, int idtipohab, string nuevoestado);
        void EliminarHab(int idhab);
    }
}
