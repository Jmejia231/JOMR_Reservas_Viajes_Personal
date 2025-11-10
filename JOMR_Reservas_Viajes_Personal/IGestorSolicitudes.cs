using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JOMR_Reservas_Viajes_Personal
{
    // INTERFAZ: Gestiona las Peticiones de Viajes por los Empleados
    public interface IGestorSolicitudes
    {
        // METODO: Crea Nueva Solicitud de Viaje Asociada a Empleado
        void CrearSolicitud(int idSolicitud, Empleado empleado, string motivo, int dias);

        // METODO: Cambiar Estado de la Solicitud
        void AprobarSolicitud(int idSolicitud);

        // METODO: Cambiar el Estado de la Solicitud
        void NegarSolicitud(int idSolicitud);

        // METODO: Listar Todas las Solicitudes
        List<SolicitudViaje> ListarTodas();

        // METODO: Listar Solicitudes con Estado Seleccionado
        List<SolicitudViaje> ListarPorEstado(string estado);

        // METODO: Buscar Solicitud por Id
        SolicitudViaje ObtenerPorId(int idSolicitud);

    }
}
