using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JOMR_Reservas_Viajes_Personal
{
    /// <summary>
    /// CLASE: Reserva de Viaje Para Empleado Con Solictud Aprobada
    /// Permite: 
    /// <li>Cambiar Destino</li>
    /// <li>Cancelar</li>
    /// <li>Calcular Total</li>
    /// </summary>
    public class Reserva : Identificable
    {
        /// <summary>
        /// ATRIBUTOS : PROPIEDADES
        /// <li>Solicitud de Viaje(Aprobada)</li>
        /// <li>Destino</li>
        /// <li>Estado</li>
        /// </summary>
        public SolicitudViaje Solicitud { get; set; }

        public Destino Destino { get; set; }

        public string Estado { get; set; } = "Activa";

        /// <summary>
        /// CONSTRUCTOR: Vacio por defecto
        /// </summary>
        public Reserva() { }

        /// <summary>
        /// CONSTRUCTOR: con Parametros
        /// </summary>
        /// <param name="id">Id Interno</param>
        /// <param name="solicitud">Solicitud(Aprobada)</param>
        /// <param name="destino">Destino Seleccionado</param>
        public Reserva(int id, SolicitudViaje solicitud, Destino destino)
        {
            Id = id;
            Solicitud = solicitud;
            Destino = destino;
            Estado = "Activa"; // Por defecto
        }

        /// <summary>
        /// METODO: Calcula Total de la Reserva
        /// </summary>
        /// <returns>El Total en Valor Decimal</returns>
        public decimal CalcularTotal()
        {
            return Destino.PrecioPorDia * Solicitud.Dias;
        }

        /// <summary>
        /// METODO: Cambia Destino de la Reserva y Precio
        /// </summary>
        /// <param name="nuevoDestino">Nuevo Destino</param>
        public void CambiarDestino(Destino nuevoDestino)
        {
            Destino = nuevoDestino;
        }

        /// <summary>
        /// METODO: Cancela la Reserva Seleccionada
        /// </summary>
        public void Cancelar()
        {
            Estado = "Cancelada";
        }

        /// <summary>
        /// Muestra el Detalle Completo de la Reserva
        /// </summary>
        public void MostrarDatos()
        {
            Console.WriteLine("<========================================================================================>");
            Console.WriteLine($"RESERVA #{Id}  |  Estado: {Estado}");
            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine($"Empleado: {Solicitud?.Empleado?.NombreCompleto} | ID Empleado: {Solicitud?.Empleado?.Id}");
            Console.WriteLine($"DNI: {Solicitud?.Empleado?.Dni} | Cargo: {Solicitud?.Empleado?.Cargo}");
            Console.WriteLine($"Motivo: {Solicitud?.Motivo} | Dias: {Solicitud?.Dias}");
            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine($"Destino: {Destino?.Nombre} ({Destino?.Codigo})");
            Console.WriteLine($"Aerolinea: {Destino?.Aerolinea}");
            Console.WriteLine($"Precio x Dia: {Destino?.PrecioPorDia}");
            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine($"TOTAL = {Destino?.PrecioPorDia} x {Solicitud?.Dias} = {CalcularTotal()}");
            Console.WriteLine("<=========================================================================================>");
        }
    }
}
