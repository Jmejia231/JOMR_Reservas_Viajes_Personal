using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JOMR_Reservas_Viajes_Personal
{
    // INTERFAZ: Define Metodos de la Gestion Empleados
    public interface IGestorEmpleado
    {
        // METODO: Registrar Empleado
        void RegistrarEmpleado(int id, string nombreCompleto, string dni, string cargo, string estado);

        // METODO: Modificar Empleado
        void ModificarEmpleado(int id, string nuevoCargo, string nuevoEstado);

        // METODO: Listar empleados activos
        List<Empleado> ListarActivos();

        // METODO: Obtener empleado por Id
        Empleado ObtenerPorId(int id);

        // METODO: Listar todos los empleados
        List<Empleado> ListarTodos();
    }
}
