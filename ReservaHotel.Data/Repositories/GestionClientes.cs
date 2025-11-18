using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReservaHotel.Data.Repositories
{
    public class GestionClientes:IGestionClientes
    {
        private static readonly string conn = "Integrated Security = SSPI; Persist Security Info = False; Initial Catalog = Reserva_Hotel; Data Source = Sergio; TrustServerCertificate=True; Encrypt=False;";

        // READ: Obtener todos los clientes
        public DataTable ObtenerTodosClientes()
        {
            // Se selecciona toda la información de la tabla Clientes
            string query = "SELECT ID_Cliente, Nombre, Apellido, Dni, Num_Telf, Email FROM Clientes";
            DataTable dt = new DataTable();
            using (SqlConnection connection = new SqlConnection(conn))
            using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
            {
                adapter.Fill(dt);
            }
            return dt;
        }

        //READ: Obtener la frecuencia de reservas de un cliente
        public int ContarReservasCliente(int idCliente)
        {
            // Usa la tabla Reservas para contar cuántas veces aparece el cliente.
            string query = "SELECT COUNT(ID_Reserva) FROM Reservas WHERE ID_Cliente = @IDCliente";
            int count = 0;
            using (SqlConnection connection = new SqlConnection(conn))
            using (SqlCommand cmd = new SqlCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@IDCliente", idCliente);
                connection.Open();
                // ExecuteScalar devuelve el primer valor de la primera fila (la cuenta)
                object result = cmd.ExecuteScalar();
                if (result != DBNull.Value)
                {
                    count = Convert.ToInt32(result);
                }
            }
            return count;
        }

        //CREATE/UPDATE: Guardar o Actualizar un cliente
        public void GuardarCliente(int idCliente, string nombre, string apellido, string dni, string telefono, string email)
        {
            string query;
            if (idCliente == 0) // CREATE
            {
                query = "INSERT INTO Clientes (Nombre, Apellido, Dni, Num_Telf, Email) VALUES (@Nombre, @Apellido, @Dni, @Telf, @Email)";
            }
            else // UPDATE
            {
                query = "UPDATE Clientes SET Nombre = @Nombre, Apellido = @Apellido, Dni = @Dni, Num_Telf = @Telf, Email = @Email WHERE ID_Cliente = @ID";
            }

            using (SqlConnection connection = new SqlConnection(conn))
            using (SqlCommand cmd = new SqlCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@ID", idCliente);
                cmd.Parameters.AddWithValue("@Nombre", nombre);
                cmd.Parameters.AddWithValue("@Apellido", apellido);
                cmd.Parameters.AddWithValue("@Dni", dni);
                cmd.Parameters.AddWithValue("@Telf", telefono);
                cmd.Parameters.AddWithValue("@Email", email);
                connection.Open();
                cmd.ExecuteNonQuery();
            }
        }

        //DELETE: Eliminar un cliente
        public void EliminarCliente(int idCliente)
        {
            // IMPORTANTE: Primero debe eliminar las reservas asociadas a este cliente
            // Por simplicidad, aquí solo eliminamos el cliente asumiendo que SQL lo permite 
            string query = "DELETE FROM Clientes WHERE ID_Cliente = @ID";
            using (SqlConnection connection = new SqlConnection(conn))
            using (SqlCommand cmd = new SqlCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@ID", idCliente);
                connection.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
