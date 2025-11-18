using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ReservaHotel.Data;
using ReservaHotel.Data.DataAcessor;
using ReservaHotel.Data.Entitys;

namespace ReservaHotel.Business
{
    public class ServicioAdicionalService
    {
        public record ServicioInput(int idServicio, decimal precioVenta, int cantidad, bool estaChequeado);
        /// <summary>
        /// Procesa la selección de servicios, verifica la reserva e inserta los detalles.
        /// </summary>
        /// <param name="idReserva">ID de la reserva validado.</param>
        /// <param name="servicioInputs">Lista de datos crudos recolectados del formulario.</param>
        public void ProcesarYGuardarServicios(int idReserva, List<ServicioInput> servicioInputs)
        {
            // 1. VERIFICACIÓN DE EXISTENCIA DE LA RESERVA
            if (!DatosBD.VerificarExisteReserva(idReserva))
            {
                // Lanza excepción si la reserva no existe
                throw new Exception($"La reserva con código {idReserva} no existe.");
            }

            // 2. RECOLECCIÓN Y CÁLCULO DE DETALLES (Lógica de Business)
            List<Detalles_Servicios> detallesParaGuardar = new List<Detalles_Servicios>();

            foreach (var input in servicioInputs)
            {
                if (input.estaChequeado && input.cantidad > 0)
                {
                    detallesParaGuardar.Add(new Detalles_Servicios
                    {
                        ID_Reserva = idReserva,
                        ID_ServiciosAd = input.idServicio,
                        Cantidad = input.cantidad,
                        Precio_Venta = input.precioVenta,
                        Precio_Total = input.precioVenta * input.cantidad // Cálculo aquí
                    });
                }
            }

            if (detallesParaGuardar.Count == 0)
            {
                throw new Exception("No se seleccionó ningún servicio con cantidad mayor a cero para guardar.");
            }

            // 3. INSERCIÓN TRANSACCIONAL (Coordinación de DataAcessor)
            using (SqlConnection conexion = new SqlConnection("Integrated Security = SSPI; Persist Security Info = False; Initial Catalog = Reserva_Hotel; Data Source = Sergio; TrustServerCertificate=True; Encrypt=False;"))
            {
                conexion.Open();
                SqlTransaction transaccion = conexion.BeginTransaction();

                try
                {
                    // Llama al método de inserción en la capa Data
                    DatosBD.InsertarDetallesServicios(detallesParaGuardar, conexion, transaccion);
                    transaccion.Commit();
                }
                catch (Exception ex)
                {
                    transaccion.Rollback();
                    throw new Exception($"Fallo en la base de datos al guardar los servicios: {ex.Message}");
                }
            }
        }
    }
}
