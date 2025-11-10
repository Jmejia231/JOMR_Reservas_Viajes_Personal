using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JOMR_Reservas_Viajes_Personal
{
    // CLASE: Gestor de Peticiones de Viajes
    public class GestorSolicitudes : IGestorSolicitudes
    {
        private readonly ISolicitudRepositorio _repo;

        // CONSTRUCTOR: Inyeccion de Dependencias 
        public GestorSolicitudes(ISolicitudRepositorio repo)
        {
            _repo = repo;
        }

        // METODO: Crear Nueva Solicitud
        public void CrearSolicitud(int idSolicitud, Empleado empleado, string motivo, int dias)
        {
            var solicitud = new SolicitudViaje(idSolicitud, empleado, motivo, dias);

            _repo.Agregar(solicitud);
        }

        // METODO: Aprobar Estado de Solicitud
        public void AprobarSolicitud(int idSolicitud)
        {
            var s = _repo.ObtenerPorId(idSolicitud);
            if(s == null) return;

            s.Estado = "Aprobada";

            _repo.Actualizar(s);
        }

        // METODO: Negar Estado de Solicitud
        public void NegarSolicitud(int idSolicitud)
        {
            var s = _repo.ObtenerPorId(idSolicitud);
            if(s == null) return;

            s.Estado = "Negada";
            _repo.Actualizar(s);
        }

        // Muestra Todas las Solicitudes
        public List<SolicitudViaje> ListarTodas()
        {
            return _repo.ListarTodos();
        }

        // Muestra Solicitudes por Estado Seleccionado
        public List<SolicitudViaje> ListarPorEstado(string estado)
        {
            return _repo.ListarPorEstado(estado);
        }

        // Mostrar Solicitud Especifica
        public SolicitudViaje ObtenerPorId(int idSolicitud)
        {
            return _repo.ObtenerPorId(idSolicitud);
        }
    }
}
