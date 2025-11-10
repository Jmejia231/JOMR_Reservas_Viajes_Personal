using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JOMR_Reservas_Viajes_Personal
{
    // INTERFAZ: para el Manejo de Empleados Heredando de Repositorio Empleado
    public interface IEmpleadoRepositorio : IRepositorio<Empleado>
    {
        // METODO: listar Empleados con Estado Activo
        List<Empleado> ListarActivos();
    }
}
