using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReservaHotel.Data.Repositories
{
    public class Registro:IRegistro
    {
        private static readonly string conn = "Integrated Security = SSPI; Persist Security Info = False; Initial Catalog = Reserva_Hotel; Data Source = Sergio; TrustServerCertificate=True; Encrypt=False;";

        private int RegistrarCliente(string nombre, string apellido, string dni, string numtelf, string email)
        {
            int idcliente = 0;

            string consulta = "INSERT INTO Clientes (Nombre, Apellido, Dni, Num_Telf, Email) " +
                      "VALUES (@nombre, @apellido, @dni, @telf, @email); " +
                      "SELECT SCOPE_IDENTITY();"; 

            using (SqlConnection conexion = new SqlConnection(conn))
            using (SqlCommand cmd = new SqlCommand(consulta, conexion))
            {
                // Parámetros de la consulta
                cmd.Parameters.AddWithValue("@nombre", nombre);
                cmd.Parameters.AddWithValue("@apellido", apellido);
                cmd.Parameters.AddWithValue("@dni", dni);
                cmd.Parameters.AddWithValue("@telf", numtelf);
                cmd.Parameters.AddWithValue("@email", email);

                conexion.Open();

                // ExecuteScalar() ejecuta la inserción y devuelve el ID generado por SCOPE_IDENTITY()
                object resultado = cmd.ExecuteScalar();

                if (resultado != null && resultado != DBNull.Value)
                {
                    // Convertir el resultado (que viene como numeric/decimal) a int
                    idcliente = Convert.ToInt32(resultado);
                }
            }
            return idcliente;
        }

        private static int BuscarClientePorDNI(string dni)
        {
            string consulta = "SELECT ID_Cliente FROM Clientes WHERE Dni = @dni;";
            int id = 0;

            using (SqlConnection conexion = new SqlConnection(conn))
            using (SqlCommand cmd = new SqlCommand(consulta, conexion))
            {
                cmd.Parameters.AddWithValue("@dni", dni);
                conexion.Open();

                object resultado = cmd.ExecuteScalar();

                if (resultado != null && resultado != DBNull.Value)
                {
                    // Convertir el resultado a int si se encontró un registro
                    id = Convert.ToInt32(resultado);
                }
            }
            return id;
        }

        public int ObtenerCrearCliente(string nombre, string apellido, string dni, string numTelf, string email)
        {
            int idCliente = 0;

            try
            {
                //Intentar buscar cliente existente por DNI
                idCliente = BuscarClientePorDNI(dni);

                //Si no existe (ID sigue siendo 0), crearlo
                if (idCliente == 0)
                {
                    // El cliente no existe, procedemos a insertarlo
                    idCliente = RegistrarCliente(nombre, apellido,dni , numTelf, email);
                }

                //Devolver el ID (existente o recién creado)
                return idCliente;
            }
            catch (Exception ex)
            {
                //Manejo de errores generales de conexión o lógica
                Console.WriteLine("Error crítico en ObtenerCrearCliente: " + ex.Message);
                return 0;
            }
        }
    }
}
