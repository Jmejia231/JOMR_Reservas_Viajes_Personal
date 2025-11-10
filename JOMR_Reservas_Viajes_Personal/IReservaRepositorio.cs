using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JOMR_Reservas_Viajes_Personal
{
    // INTERFAZ: Almacenamiento de Reservas
    public interface IReservaRepositorio : IRepositorio<Reserva>
    {
        // METODO: Listar Todas las Reservas
        List<Reserva> ListarActivas();

        // METODO: Listar Todas las Reservas Canceladas
        List<Reserva> ListarCanceladas();

        // METODO: Buscador de Reserva por Id
        Reserva ObtenerPorSolicitudId(int idSolicitud);
    }
}
