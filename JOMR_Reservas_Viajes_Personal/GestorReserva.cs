using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JOMR_Reservas_Viajes_Personal
{
    public class GestorReserva : IGestorReserva
    {
        // Guardar Datos al Repositorio de Reservas
        private readonly IReservaRepositorio _repos;

        // Permite Modificar el Tipo de Almacenamiento
        public GestorReserva(IReservaRepositorio repos)
        {
            _repos = repos;
        }

        // METODO: Permite Crear Nueva Reserva Activa
        public void RealizarReserva(int idReserva, SolicitudViaje solicitud, Destino destino)
        {
            var reserva = new Reserva(idReserva, solicitud, destino);
            _repos.Agregar(reserva);
        }

        // METODO: Permite Modificar Destino de la Reserva
        public void ModificarDestino(int idReserva, Destino nuevoDestino)
        {
            var r = _repos.ObtenerPorId(idReserva);
            if(r == null) return;      // Mantener simple
            r.CambiarDestino(nuevoDestino);
            _repos.Actualizar(r);
        }

        // METODO: Permite Cancelar Reserva
        public void CancelarReserva(int idReserva)
        {
            var r = _repos.ObtenerPorId(idReserva);
            if(r == null) return;
            r.Cancelar();
            _repos.Actualizar(r);
        }

        // METODOS DE CONSULTAS

        public Reserva ObtenerPorId(int idReserva)
        {
            return _repos.ObtenerPorId(idReserva);
        }

        public List<Reserva> ListarTodas()
        {
            return _repos.ListarTodos();
        }

        public List<Reserva> ListarActivas()
        {
            return _repos.ListarActivas();
        }

        public List<Reserva> ListarCanceladas()
        {
            return _repos.ListarCanceladas();
        }

        public Reserva ObtenerPorSolicitudId(int idSolicitud)
        {
            return _repos.ObtenerPorSolicitudId(idSolicitud);
        }
    }
}
