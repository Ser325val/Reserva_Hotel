using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReservaHotel.Data.Repositories
{
    public class ServiciosAdicional:IServiciosAdicional
    {
        private static readonly string conn = "Integrated Security = SSPI; Persist Security Info = False; Initial Catalog = Reserva_Hotel; Data Source = Sergio; TrustServerCertificate=True; Encrypt=False;";

        public DataTable MostrarServicios()
        {
            string query = "SELECT ID_ServiciosAd, Nombre_Servicio, Precio FROM Servicios_Adicionales";
            DataTable dt = new DataTable();
            using (SqlConnection connection = new SqlConnection(conn))
            using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
            {
                adapter.Fill(dt);
            }
            return dt;
        }

        //CREATE/UPDATE: Guardar o Actualizar un servicio
        public void GuardarServicio(int idServicio, string nombre, decimal precio)
        {
            string query;
            if (idServicio == 0) // CREATE
            {
                query = "INSERT INTO Servicios_Adicionales (Nombre_Servicio, Precio) VALUES (@Nombre, @Precio)";
            }
            else // UPDATE
            {
                query = "UPDATE Servicios_Adicionales SET Nombre_Servicio = @Nombre, Precio = @Precio WHERE ID_ServiciosAd = @ID";
            }

            using (SqlConnection connection = new SqlConnection(conn))
            using (SqlCommand cmd = new SqlCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@ID", idServicio);
                cmd.Parameters.AddWithValue("@Nombre", nombre);
                cmd.Parameters.AddWithValue("@Precio", precio); // El tipo decimal/money se maneja aquí
                connection.Open();
                cmd.ExecuteNonQuery();
            }
        }

        //Eliminar un servicio
        public void EliminarServicio(int idServicio)
        {
            string query = "DELETE FROM Servicios_Adicionales WHERE ID_ServiciosAd = @ID";
            using (SqlConnection connection = new SqlConnection(conn))
            using (SqlCommand cmd = new SqlCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@ID", idServicio);
                connection.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
