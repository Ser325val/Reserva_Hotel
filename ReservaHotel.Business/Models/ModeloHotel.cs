using Microsoft.Data.SqlClient;
using ReservaHotel.Data.Entitys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReservaHotel.Business.Models
{
    public class ModeloHotel
    {
        private static readonly string conn = "Integrated Security = SSPI; Persist Security Info = False; Initial Catalog = Reserva_Hotel; Data Source = Sergio; TrustServerCertificate=True; Encrypt=False;";

        public static int ObtenerHabitacionIDAleatoria(int idTipoHabitacion)
        {
            int habitacionID = 0;

            // Consulta simplificada: No filtra por Estado = 'Disponible'
            string consulta = @"
                SELECT TOP 1 ID_Habitacion
                FROM Habitaciones
                WHERE ID_TipoHabitacion = @ID_TipoHabitacion
                ORDER BY NEWID()"; // NEWID() garantiza la selección aleatoria

            try
            {
                using (SqlConnection conexion = new SqlConnection(conn))
                using (SqlCommand cmd = new SqlCommand(consulta, conexion))
                {
                    cmd.Parameters.AddWithValue("@ID_TipoHabitacion", idTipoHabitacion);
                    conexion.Open();

                    object resultado = cmd.ExecuteScalar();

                    if (resultado != null && resultado != DBNull.Value)
                    {
                        habitacionID = (int)resultado;
                    }
                }
            }
            catch (Exception ex)
            {
                // En un entorno de producción, esto debería ser logueado.
                Console.WriteLine("Error al obtener ID de habitación aleatorio (sin verificar disponibilidad): " + ex.Message);
            }

            return habitacionID;
        }

        // Dentro de tu clase DatosBD.cs

        public static HabitacionDetalle ObtenerDetalleHabitacion(int idHabitacion)
        {
            HabitacionDetalle detalle = null;
            // Usar la cadena de conexión 'conn' centralizada
            string conn = "Integrated Security = SSPI; Persist Security Info = False; Initial Catalog = Reserva_Hotel; Data Source = Sergio; TrustServerCertificate=True; Encrypt=False;";

            string consulta = @"
        SELECT 
            H.ID_Habitacion, 
            H.Num_Habitacion, 
            TH.Nombre_Tipo, 
            TH.Precio,
            H.Estado 
        FROM Habitaciones AS H
        INNER JOIN Tipo_Habitacion AS TH ON H.ID_TipoHabitacion = TH.ID_TipoHabitacion
        WHERE H.ID_Habitacion = @idHabitacion";

            try
            {
                using (SqlConnection conexion = new SqlConnection(conn))
                using (SqlCommand cmd = new SqlCommand(consulta, conexion))
                {
                    cmd.Parameters.AddWithValue("@idHabitacion", idHabitacion);
                    conexion.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            detalle = new HabitacionDetalle
                            {
                                ID = reader.GetInt32(0),
                                Numero = reader.GetString(1),
                                Tipo = reader.GetString(2),
                                Precio = reader.GetDecimal(3),
                                Estado = reader.GetString(4)
                            };
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al obtener detalle de habitación: " + ex.Message);
            }
            return detalle;
        }

        // Dentro de DatosBD.cs, después de tus otros métodos:

        /// <summary>
        /// Inserta una nueva reserva en la BD y retorna el ID generado.
        /// </summary>
        public static int InsertarReserva(int idCliente, int idHabitacion, DateTime entrada, DateTime salida, string estado, decimal montoHabitacion, SqlConnection conexion, SqlTransaction transaccion)
        {
            string consulta = @"
            INSERT INTO Reservas (Fecha_Entrada, Fecha_Salida, Fecha_Reserva, Estado_Reserva, ID_Cliente, ID_Habitacion, Monto_Habitacion)
            VALUES (@Entrada, @Salida, @Reserva, @Estado, @ClienteID, @HabitacionID, @MontoHabitacion);
            SELECT SCOPE_IDENTITY();"; // Retorna el ID de la reserva recién insertada

            using (SqlCommand cmd = new SqlCommand(consulta, conexion, transaccion))
            {
                cmd.Parameters.AddWithValue("@Entrada", entrada);
                cmd.Parameters.AddWithValue("@Salida", salida);
                cmd.Parameters.AddWithValue("@Reserva", DateTime.Now.Date);
                cmd.Parameters.AddWithValue("@Estado", estado);
                cmd.Parameters.AddWithValue("@ClienteID", idCliente);
                cmd.Parameters.AddWithValue("@HabitacionID", idHabitacion);
                cmd.Parameters.AddWithValue("@MontoHabitacion", montoHabitacion);

                // Ejecuta la inserción y obtiene el ID generado
                object resultado = cmd.ExecuteScalar();

                // Retorna el ID como entero, o 0 si la inserción falló
                return (resultado != null && resultado != DBNull.Value) ? Convert.ToInt32(resultado) : 0;
            }
        }

        // Dentro de DatosBD.cs

        /// <summary>
        /// Obtiene el precio base por noche de una habitación específica a partir de su ID.
        /// </summary>
        public static decimal ObtenerPrecioPorHabitacionID(int idHabitacion)
        {
            decimal precio = 0m;
            string consulta = @"
            SELECT TH.Precio 
            FROM Habitaciones AS H 
            INNER JOIN Tipo_Habitacion AS TH ON H.ID_TipoHabitacion = TH.ID_TipoHabitacion
            WHERE H.ID_Habitacion = @ID_Habitacion";

            try
            {
                using (SqlConnection conexion = new SqlConnection(conn))
                using (SqlCommand cmd = new SqlCommand(consulta, conexion))
                {
                    cmd.Parameters.AddWithValue("@ID_Habitacion", idHabitacion);
                    conexion.Open();
                    object resultado = cmd.ExecuteScalar();

                    if (resultado != null && resultado != DBNull.Value)
                    {
                        precio = Convert.ToDecimal(resultado);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al obtener precio de habitación: " + ex.Message);
            }
            return precio;
        }

        public static decimal ObtenerMontoHabitacion(int idReserva)
        {
            decimal monto = 0m;
            // Selecciona el Monto_Habitacion guardado previamente en la tabla Reservas
            string consulta = "SELECT Monto_Habitacion FROM Reservas WHERE ID_Reserva = @ID_Reserva";

            try
            {
                using (SqlConnection conexion = new SqlConnection(conn))
                using (SqlCommand cmd = new SqlCommand(consulta, conexion))
                {
                    cmd.Parameters.AddWithValue("@ID_Reserva", idReserva);
                    conexion.Open();
                    object resultado = cmd.ExecuteScalar();

                    if (resultado != null && resultado != DBNull.Value)
                    {
                        monto = Convert.ToDecimal(resultado);
                    }
                }
            }
            catch (Exception ex)
            {
                // Esto debería ser manejado por la capa Business
                Console.WriteLine("Error al obtener Monto_Habitacion: " + ex.Message);
            }
            return monto;
        }

        public static decimal ObtenerMontoServicios(int idReserva)
        {
            // Suma la columna Precio_Total de todos los servicios asociados a esa reserva.
            // Usamos ISNULL para asegurar que si no hay servicios, el resultado sea 0, no NULL.
            string consulta = "SELECT ISNULL(SUM(Precio_Total), 0) FROM Detalles_Servicios WHERE ID_Reserva = @ID_Reserva";
            decimal monto = 0m;

            try
            {
                using (SqlConnection conexion = new SqlConnection(conn))
                using (SqlCommand cmd = new SqlCommand(consulta, conexion))
                {
                    cmd.Parameters.AddWithValue("@ID_Reserva", idReserva);
                    conexion.Open();
                    object resultado = cmd.ExecuteScalar();

                    if (resultado != null && resultado != DBNull.Value)
                    {
                        monto = Convert.ToDecimal(resultado);
                    }
                }
            }
            catch (Exception ex)
            {
                // Esto debería ser manejado por la capa Business
                Console.WriteLine("Error al obtener Monto Servicios: " + ex.Message);
            }
            return monto;
        }

        // Inserta el registro del pago en la tabla Pagos.
        public static void InsertarPago(int idReserva, decimal monto, string metodoPago)
        {
            // ID_Pago es IDENTITY, no lo incluimos. Fecha_Pago es DateTime.Now.
            string consulta = @"
        INSERT INTO Pagos (Fecha_Pago, Monto, Metodo_Pago, ID_Reserva)
        VALUES (GETDATE(), @Monto, @Metodo, @ID_Reserva)";

            // Asumimos que 'conn' está definido en DatosBD.cs
            using (SqlConnection conexion = new SqlConnection(conn))
            using (SqlCommand cmd = new SqlCommand(consulta, conexion))
            {
                cmd.Parameters.AddWithValue("@Monto", monto);
                cmd.Parameters.AddWithValue("@Metodo", metodoPago);
                cmd.Parameters.AddWithValue("@ID_Reserva", idReserva);

                conexion.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static void ActualizarEstadoReserva(int idReserva, string nuevoEstado)
        {
            // Consulta SQL para actualizar el campo Estado_Reserva en la tabla Reservas
            string consulta = @"
                UPDATE Reservas 
                SET Estado_Reserva = @NuevoEstado 
                WHERE ID_Reserva = @IDReserva";

            try
            {
                using (SqlConnection conexion = new SqlConnection(conn))
                using (SqlCommand cmd = new SqlCommand(consulta, conexion))
                {
                    cmd.Parameters.AddWithValue("@NuevoEstado", nuevoEstado);
                    cmd.Parameters.AddWithValue("@IDReserva", idReserva);

                    conexion.Open();
                    int filasAfectadas = cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error en la capa de datos al actualizar el estado de la reserva.", ex);
            }
        }


    }
}
