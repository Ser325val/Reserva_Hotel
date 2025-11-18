using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReservaHotel.Data.Entitys
{
    public class Habitaciones
    {
        public int ID_Habitacion { get; set; }
        public string Num_Habitacion { get; set; }
        public string Estado { get; set; }
        public int ID_TipoHabitacion { get; set; }
    }
}
