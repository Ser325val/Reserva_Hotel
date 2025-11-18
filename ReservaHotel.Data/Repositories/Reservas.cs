using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReservaHotel.Data.Repositories
{
    public class Reservas
    {
        private static readonly string conn = "Integrated Security = SSPI; Persist Security Info = False; Initial Catalog = Reserva_Hotel; Data Source = Sergio; TrustServerCertificate=True; Encrypt=False;";

        //public static string ReservarHabitacion()
        //{
        //    string descripcion = "Habitacion no encontrada";

        //    string consulta = "Select Descripcion from Tipo_Habitacion where ID_TipoHabitacion= @id";

        //    try
        //    {
        //        using (SqlConnection conexion = new SqlConnection(conn))
        //        {
        //            using (SqlCommand cmd = new SqlCommand(consulta, conexion))
        //            {
        //                cmd.Parameters.AddWithValue("@id", idregistro);
        //                conexion.Open();
        //                object resultado = cmd.ExecuteScalar();
        //                if (resultado != null && resultado != DBNull.Value)
        //                {
        //                    descripcion = resultado.ToString();
        //                }
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine("Error: " + ex.Message);
        //    }

        //    return descripcion;
        //}
    }
}
