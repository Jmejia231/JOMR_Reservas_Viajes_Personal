using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JOMR_Reservas_Viajes_Personal
{
    // INTERFAZ: Define Metodos a Utilizar Heredados de Interfaz Repositorio
    public interface ISolicitudRepositorio: IRepositorio<SolicitudViaje>
    {
        // METODO: Listar por Estado
        List<SolicitudViaje> ListarPorEstado(string estado);
    }
}
