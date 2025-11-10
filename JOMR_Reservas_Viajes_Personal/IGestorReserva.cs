using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JOMR_Reservas_Viajes_Personal
{
    // INTERFAZ: Gestiona Todo de Reservas 
    public interface IGestorReserva
    {
        // METODO: Crear Nueva Reserva
        void RealizarReserva(int idReserva, SolicitudViaje solicitud, Destino destino);

        // METODO: Modificar Destino de una Reserva
        void ModificarDestino(int idReserva, Destino nuevoDestino);

        // METODO: Cancelar una Reserva
        void CancelarReserva(int idReserva);

        // METODO: Obtner Reserva por Id
        Reserva ObtenerPorId(int idReserva);

        // METODO: Listar Todas las Reservas
        List<Reserva> ListarTodas();

        // METODO: Listr las Reservas con estado Activo
        List<Reserva> ListarActivas();

        // METODO: Listar las Reservas con estado Cancelado
        List<Reserva> ListarCanceladas();

        // METODO: Obtener Reserva por Id
        Reserva ObtenerPorSolicitudId(int idSolicitud);
    }
}
