using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReservaHotel.Data.Repositories
{
    public class Gestion_Habitaciones:IGestion_Habitaciones
    {
        private static readonly string conn = "Integrated Security = SSPI; Persist Security Info = False; Initial Catalog = Reserva_Hotel; Data Source = Sergio; TrustServerCertificate=True; Encrypt=False;";

        public DataTable CargarTipoHab()
        {
            string query = "Select ID_TipoHabitacion,Descripcion from Tipo_Habitacion";

            DataTable dt = new DataTable();
            using (SqlConnection connection=new SqlConnection(conn))
            using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
            {
                adapter.Fill(dt);
            }
            return dt;
        }
        
        public DataTable InventarioHab()
        {
            string query = "select h.ID_Habitacion,h.Num_Habitacion,t.Nombre_Tipo as Tipo,h.Estado from Habitaciones h\r\ninner join Tipo_Habitacion t on h.ID_TipoHabitacion=t.ID_TipoHabitacion";

            DataTable dt = new DataTable();
            using (SqlConnection connection = new SqlConnection(conn))
            using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
            {
                adapter.Fill(dt);
            }
            
            return dt;
        }

        public void ModificarHab(int idhabitacion, string numhab, int idtipohab, string nuevoestado)
        {
            string query;

            if (idhabitacion==0)
            {
                query = "Insert into Habitaciones (Num_Habitacion, ID_TipoHabitacion, Estado) values (@numhab,@idtipohab,@nuevoestado)";
            }
            else
            {
                query = "UPDATE Habitaciones SET Num_Habitacion=@numhab, Estado=@nuevoestado, ID_TipoHabitacion=@idtipohab WHERE ID_Habitacion=@idhabitacion";
            }

            using (SqlConnection connection = new SqlConnection(conn))
            using (SqlCommand cmd=new SqlCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@idhabitacion",idhabitacion);
                cmd.Parameters.AddWithValue("@numhab",numhab);
                cmd.Parameters.AddWithValue("@idtipohab",idtipohab);
                cmd.Parameters.AddWithValue("@nuevoestado",nuevoestado);
                connection.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void EliminarHab(int idhab)
        {
            string query = "Delete from Habitaciones where ID_Habitacion=@idhab";

            using (SqlConnection connection = new SqlConnection(conn))
            using (SqlCommand cmd = new SqlCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@idhab", idhab);
                connection.Open();
                cmd.ExecuteNonQuery();
            }

        }
    }
}
