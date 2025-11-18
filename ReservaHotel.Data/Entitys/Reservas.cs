using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReservaHotel.Data.Entitys
{
    public class Reservas
    {
        public int ID_Reserva { get; set; }
        public int MyProperty { get; set; }
        public DateTime Fecha_Entrada { get; set; }
        public DateTime Fecha_Salida { get; set; }
        public DateTime Fecha_Reserva { get; set; }
        public string Estado_Reserva { get; set; }
        public int ID_Cliente { get; set; }
        public int ID_Habitacion { get; set; }
    }
}
