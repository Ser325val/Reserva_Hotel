using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReservaHotel.Data.Entitys
{
    public class Tipo_Habitacion
    {
        public int ID_TipoHabitacion { get; set; }
        public string Nombre_Tipo { get; set; }
        public string Descripcion { get; set; }
        public decimal Precio { get; set; }

    }
}
