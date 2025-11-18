using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReservaHotel.Data.Entitys
{
    public class HabitacionDetalle
    {
        public int ID { get; set; }
        public string Numero { get; set; }
        public string Tipo { get; set; }
        public decimal Precio { get; set; }
        public string Estado { get; set; } // Estado de la habitación (e.g., Disponible)
    }
}
