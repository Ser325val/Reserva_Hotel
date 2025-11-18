using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReservaHotel.Data.Repositories
{
    public class Reporte_OcupacionIngreso:IReporteOcupacionIngreso
    {
        private readonly string conn = "Integrated Security = SSPI; Persist Security Info = False; Initial Catalog = Reserva_Hotel; Data Source = Sergio; TrustServerCertificate=True; Encrypt=False;";
        
        //Obtener Ocupación (Tasa de Ocupación)
        public DataTable ObtenerOcupacion(DateTime fecha)
        {
            //Esta consulta está optimizada para una única fecha (típicamente, el día de hoy)
            string query = @"
            SELECT
                -- Cuenta las habitaciones que tienen una reserva confirmada activa en la fecha dada
                (SELECT COUNT(DISTINCT R.ID_Habitacion)
                 FROM Reservas R
                 WHERE R.Fecha_Entrada <= @Fecha AND R.Fecha_Salida > @Fecha
                   AND R.Estado_Reserva = 'Confirmada') AS HabitacionesOcupadas,

                -- Cuenta el total de habitaciones que tiene el hotel
                (SELECT COUNT(ID_Habitacion) FROM Habitaciones) AS TotalHabitaciones";

            DataTable dt = new DataTable();
            using (SqlConnection connection = new SqlConnection(conn))
            using (SqlCommand cmd = new SqlCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@Fecha", fecha.Date); //Fecha sin tiempo
                connection.Open();
                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    adapter.Fill(dt);
                }
            }
            return dt;
        }

        // Obtener Ingresos (Total y Detalle)
        // Calcula los ingresos totales generados por pagos dentro de un rango de fechas
        public DataTable ObtenerIngresos(DateTime fechaInicio, DateTime fechaFin)
        {
            // Suma el monto de los pagos, agrupándolos por el método de pago
            string query = @"
            SELECT
                SUM(Monto) AS IngresoTotal,
                Metodo_Pago,
                COUNT(ID_Pago) AS NumPagos
            FROM Pagos
            WHERE Fecha_Pago BETWEEN @FechaInicio AND @FechaFin
            GROUP BY Metodo_Pago
            ORDER BY IngresoTotal DESC";

            DataTable dt = new DataTable();
            using (SqlConnection connection = new SqlConnection(conn))
            using (SqlCommand cmd = new SqlCommand(query, connection))
            {
                // Nota: Es crucial usar .Date para comparar solo la parte de la fecha
                cmd.Parameters.AddWithValue("@FechaInicio", fechaInicio.Date);
                // Agregamos un día al final para incluir todo el día final (si la Fecha_Pago incluye tiempo)
                cmd.Parameters.AddWithValue("@FechaFin", fechaFin.Date.AddDays(1).AddSeconds(-1));

                connection.Open();
                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    adapter.Fill(dt);
                }
            }
            return dt;
        }
    }
}

