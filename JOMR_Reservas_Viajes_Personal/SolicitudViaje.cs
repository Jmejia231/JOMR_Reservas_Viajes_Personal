using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JOMR_Reservas_Viajes_Personal
{
    /// <summary>
    /// CLASE: Solicitud de Viaje Realizada por un <see cref="Empleado">
    /// Ingresar Motivo, Dias y Estado
    /// </summary>
    public class SolicitudViaje : Identificable
    {
        /// <summary>
        /// Empleado Solicitante
        /// Empleado Solicitante
        /// <li>Justificacion</li>
        /// <li>Numero de Dias</li>
        /// <li>Estado</li>
        /// </summary>
        public Empleado Empleado { get; set; } 
        
        public string Motivo { get; set; }
        
        public int Dias { get; set; }

        public string Estado { get; set; } = "Pendiente";

        /// <summary>
        /// CONSTRUCTOR: Vacio por Defecto
        /// </summary>
        public SolicitudViaje() { }

        /// <summary>
        /// CONSTRUCTOR: Con Parametros
        /// </summary>
        /// <param name="id">Id Interno</param>
        /// <param name="empleado">Empleado Solicitante</param>
        /// <param name="motivo">Motivo del Viaje</param>
        /// <param name="dias">Dias Requeridos</param>
        public SolicitudViaje(int id, Empleado empleado, string motivo, int dias)
        {
            Id = id;
            Empleado = empleado;
            Motivo = motivo;
            Dias = dias;
            Estado = "Pendiente";
        }

        /// <summary>
        /// METODO: Muestra el Detalle de la Solicitud
        /// </summary>
        public void MostrarDatos()
        {
            Console.WriteLine("<================================================>");
            Console.WriteLine($"SOLICITUD #{Id}  |  Estado: {Estado}");
            Console.WriteLine($"ID Empleado: {Empleado?.Id} Empleado: {Empleado?.NombreCompleto}");
            Console.WriteLine($"DNI: {Empleado?.Dni}  |  Cargo: {Empleado?.Cargo}");
            Console.WriteLine($"Motivo: {Motivo}");
            Console.WriteLine($"Días Solicitados: {Dias}");
            Console.WriteLine("<================================================>");
        }
    }
}
