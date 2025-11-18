using Microsoft.Data.SqlClient;
using ReservaHotel.Business.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReservaHotel.Business
{
    public class ReservaService
    {
        // Se define la cadena de conexión para el manejo de la transacción
        private readonly string conn = "Integrated Security = SSPI; Persist Security Info = False; Initial Catalog = Reserva_Hotel; Data Source = Sergio; TrustServerCertificate=True; Encrypt=False;";

        /// <summary>
        /// Confirma la reserva, calcula el costo total de la habitación e inserta el registro en la BD.
        /// </summary>
        /// <param name="idCliente">ID del cliente que realiza la reserva.</param>
        /// <param name="idHabitacion">ID de la habitación asignada.</param>
        /// <param name="entrada">Fecha de entrada.</param>
        /// <param name="salida">Fecha de salida.</param>
        /// <param name="montoTotalHabitacion">Salida del monto total calculado.</param>
        /// <returns>El ID de la reserva generada.</returns>
        public int ConfirmarYCalcularReserva(int idCliente, int idHabitacion, DateTime entrada, DateTime salida, out decimal montoTotalHabitacion)
        {
            montoTotalHabitacion = 0m;
            int idReservaGenerada = 0;

            // 1. CÁLCULO DE DÍAS Y MONTO BASE
            TimeSpan diferencia = salida.Date - entrada.Date;
            int dias = diferencia.Days;

            if (dias <= 0)
            {
                throw new Exception("La fecha de salida debe ser posterior a la fecha de entrada.");
            }

            // Obtiene el precio por noche usando la capa Data
            decimal precioPorNoche = ModeloHotel.ObtenerPrecioPorHabitacionID(idHabitacion);

            if (precioPorNoche == 0)
            {
                throw new Exception("No se pudo determinar el precio base de la habitación. Verifique los datos en la BD.");
            }

            montoTotalHabitacion = precioPorNoche * dias;

            // 2. INSERCIÓN TRANSACCIONAL (Reservas)
            using (SqlConnection conexion = new SqlConnection(conn))
            {
                conexion.Open();
                SqlTransaction transaccion = conexion.BeginTransaction();

                try
                {
                    // Llama al método de Data para insertar la reserva y obtener el nuevo ID
                    idReservaGenerada = ModeloHotel.InsertarReserva(
                        idCliente,
                        idHabitacion,
                        entrada.Date,
                        salida.Date,
                        "Aceptado",            // <-- 5to argumento: ESTADO
                        montoTotalHabitacion,           // <-- 6to argumento: MONTO HABITACIÓN
                        conexion,
                        transaccion);

                    if (idReservaGenerada > 0)
                    {
                        // Commit solo si la inserción fue exitosa
                        transaccion.Commit();
                    }
                    else
                    {
                        throw new Exception("Error al insertar la reserva en la base de datos.");
                    }
                }
                catch (Exception ex)
                {
                    transaccion.Rollback();
                    throw new Exception($"Fallo en la confirmación de reserva: {ex.Message}");
                }
            }
            return idReservaGenerada;
        }
    }
}
