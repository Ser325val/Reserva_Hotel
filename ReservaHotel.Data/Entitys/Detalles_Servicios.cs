using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReservaHotel.Data.Entitys
{
    public class Detalles_Servicios
    {
        public int ID_Detalles { get; set; }
        public int Cantidad { get; set; }
        public decimal Precio_Venta { get; set; }
        public decimal Precio_Total { get; set; }
        public int ID_ServiciosAd { get; set; }
        public int ID_Reserva { get; set; }
    }
}
