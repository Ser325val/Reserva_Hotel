using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReservaHotel.Data.Entitys
{
    public class Servicio_Adicional
    {
        public int ID_ServiciosAd { get; set; }
        public string Nombre_Servicio { get; set; }
        public decimal Precio { get; set; }
    }
}
