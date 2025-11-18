using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ReservaHotel.Business.Models;
using ReservaHotel.Data;
using ReservaHotel.Data.DataAcessor;

namespace ReservaHotel.Business
{
    public class PagoService
    {
        /// <summary>
        /// Verifica la existencia de la reserva y calcula el monto total a pagar (Habitación + Servicios).
        /// </summary>
        /// <param name="idReserva">ID de la reserva ingresada por el usuario.</param>
        /// <returns>Monto total (decimal).</returns>
        public decimal CalcularMontoTotalReserva(int idReserva)
        {
            // 1. Verificación de existencia de la reserva (Regla de Negocio)
            if (!DatosBD.VerificarExisteReserva(idReserva))
            {
                throw new Exception($"La reserva con código {idReserva} no existe. Verifique el código.");
            }

            // 2. Obtener y sumar los montos
            decimal montoHabitacion = ModeloHotel.ObtenerMontoHabitacion(idReserva);
            decimal montoServicios = ModeloHotel.ObtenerMontoServicios(idReserva);

            if (montoHabitacion == 0)
            {
                // Si la reserva existe pero el Monto_Habitacion es 0, podría ser un error de BD.
                // Aunque podría ser un caso válido, forzamos un error para revisión.
                throw new Exception($"La reserva {idReserva} no tiene un monto base asignado.");
            }

            return montoHabitacion + montoServicios;
        }

        public void ProcesarYRegistrarPago(int idReserva, decimal monto, string metodoPago)
        {
            // 1. Inserción del pago
            ModeloHotel.InsertarPago(idReserva, monto, metodoPago);

            // 2. Actualización de la Reserva (Regla de Negocio)
            // Opcional: Si quieres actualizar el estado de la reserva de 'Pendiente de Pago' a 'Confirmada'
            ModeloHotel.ActualizarEstadoReserva(idReserva, "Confirmada");
        }

    }
}
