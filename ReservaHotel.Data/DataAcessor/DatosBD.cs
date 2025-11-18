using Microsoft.Data.SqlClient;
using ReservaHotel.Data.Entitys;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReservaHotel.Data.DataAcessor
{
    public class DatosBD
    {
        // Cadena de conexión centralizada
        private static readonly string conn = "Integrated Security = SSPI; Persist Security Info = False; Initial Catalog = Reserva_Hotel; Data Source = Sergio; TrustServerCertificate=True; Encrypt=False;";

        // -----------------------------------------------------------
        // Métodos de Obtención de Precios/Descripciones (EXISTENTES)
        // -----------------------------------------------------------

        public static string ObtenerDescripcion(int idregistro)
        {
            // ... (Tu código existente para ObtenerDescripcion) ...
            string descripcion = "Descripcion no encontrada de la habitacion";
            string consulta = "Select Descripcion from Tipo_Habitacion where ID_TipoHabitacion= @id";
            try
            {
                using (SqlConnection conexion = new SqlConnection(conn))
                {
                    using (SqlCommand cmd = new SqlCommand(consulta, conexion))
                    {
                        cmd.Parameters.AddWithValue("@id", idregistro);
                        conexion.Open();
                        object resultado = cmd.ExecuteScalar();
                        if (resultado != null && resultado != DBNull.Value)
                        {
                            descripcion = resultado.ToString();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            return descripcion;
        }

        public static string ObtenerPrecio(int idprecio)
        {
            // ... (Tu código existente para ObtenerPrecio) ...
            decimal precio = 0m;
            string precionuevo = "Precio no encontrado S/ 0.00";
            string consulta = "Select Precio from Tipo_Habitacion where ID_TipoHabitacion= @idprecio";
            try
            {
                using (SqlConnection conexion = new SqlConnection(conn))
                {
                    using (SqlCommand cmd = new SqlCommand(consulta, conexion))
                    {
                        cmd.Parameters.AddWithValue("@idprecio", idprecio);
                        conexion.Open();
                        object resultado = cmd.ExecuteScalar();
                        if (resultado != null && resultado != DBNull.Value)
                        {
                            precio = Convert.ToDecimal(resultado);
                            precionuevo = precio.ToString("C");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            return precionuevo;
        }

        public static string ObtenerPrecioServicio(int idServicio)
        {
            // ... (Tu código existente para ObtenerPrecioServicio) ...
            string precioFormateado = "Precio no encontrado S/ 0.00";
            string consulta = "SELECT Precio FROM [dbo].[Servicios_Adicionales] WHERE ID_ServiciosAd = @idServicio";

            try
            {
                using (SqlConnection conexion = new SqlConnection(conn))
                {
                    using (SqlCommand cmd = new SqlCommand(consulta, conexion))
                    {
                        cmd.Parameters.AddWithValue("@idServicio", idServicio);
                        conexion.Open();
                        object resultado = cmd.ExecuteScalar();

                        if (resultado != null && resultado != DBNull.Value)
                        {
                            decimal precio = Convert.ToDecimal(resultado);
                            precioFormateado = precio.ToString("C");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al obtener precio del servicio: " + ex.Message);
            }
            return precioFormateado;
        }

        // -----------------------------------------------------------
        // Métodos de Validación y Transacción (NUEVOS)
        // -----------------------------------------------------------

        /// <summary>
        /// Verifica si existe una reserva con el ID proporcionado.
        /// </summary>
        public static bool VerificarExisteReserva(int idReserva) // MODIFICADO: Eliminamos string connectionString
        {
            string consulta = "SELECT COUNT(*) FROM Reservas WHERE ID_Reserva = @ID_Reserva";

            using (SqlConnection conexion = new SqlConnection(conn))
            {
                using (SqlCommand cmd = new SqlCommand(consulta, conexion))
                {
                    cmd.Parameters.AddWithValue("@ID_Reserva", idReserva);
                    conexion.Open();

                    int count = (int)cmd.ExecuteScalar();
                    return count > 0;
                }
            }
        }

        /// <summary>
        /// Inserta múltiples detalles de servicio dentro de una transacción activa.
        /// </summary>
        public static void InsertarDetallesServicios(List<Detalles_Servicios> detalles, SqlConnection conexion, SqlTransaction transaccion)
        {
            string consulta = @"
            INSERT INTO Detalles_Servicios (Cantidad, Precio_Venta, Precio_Total, ID_ServiciosAd, ID_Reserva)
            VALUES (@Cantidad, @Precio_Venta, @Precio_Total, @ID_ServiciosAd, @ID_Reserva)";

            foreach (var detalle in detalles)
            {
                // Usa la conexión y la transacción pasadas como parámetros
                using (SqlCommand cmd = new SqlCommand(consulta, conexion, transaccion))
                {
                    cmd.Parameters.AddWithValue("@Cantidad", detalle.Cantidad);
                    cmd.Parameters.AddWithValue("@Precio_Venta", detalle.Precio_Venta);
                    cmd.Parameters.AddWithValue("@Precio_Total", detalle.Precio_Total);
                    cmd.Parameters.AddWithValue("@ID_ServiciosAd", detalle.ID_ServiciosAd);
                    cmd.Parameters.AddWithValue("@ID_Reserva", detalle.ID_Reserva);

                    cmd.ExecuteNonQuery();
                }
            }
        }

    }
}