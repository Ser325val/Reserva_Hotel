using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReservaHotel.Data.Repositories
{
    public interface IReporteOcupacionIngreso
    {
        DataTable ObtenerOcupacion(DateTime fecha);
        DataTable ObtenerIngresos(DateTime fechaInicio, DateTime fechaFin);
    }
}
