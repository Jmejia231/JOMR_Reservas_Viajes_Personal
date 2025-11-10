using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JOMR_Reservas_Viajes_Personal
{
    public class GestorEmpleado: IGestorEmpleado
    {
        // Dependencia hacia el Repositorio por Abstraccion
        private readonly IEmpleadoRepositorio _repositorio;

        // CONSTRUCTOR: Inyeccion de Dependencias
        // Permite Cambiar la Implementación del Almacenamiento sin Modificar el Gestor.
        public GestorEmpleado(IEmpleadoRepositorio repositorio)
        {
            _repositorio = repositorio;
        }

        // METODO: Registra Nuevo Empleado con los Datos Proporcionados Manualmente
        public void RegistrarEmpleado(int id, string nombreCompleto, string dni, string cargo, string estado)
        {
            var empleado = new Empleado(id, nombreCompleto, dni, cargo, estado);
            _repositorio.Agregar(empleado);
        }

        // METODO: Modifica Unicamente Cargo y Estado del Empleado
        public void ModificarEmpleado(int id, string nuevoCargo, string nuevoEstado)
        {
            var empleado = _repositorio.ObtenerPorId(id);
            if(empleado == null) return;

            empleado.Cargo = nuevoCargo;
            empleado.Estado = nuevoEstado;

            _repositorio.Actualizar(empleado);
        }
        
        // METODO: Devuelve Lista de Empleados Activos
        public List<Empleado> ListarActivos()
        {
            return _repositorio.ListarActivos();
        }

        //METODO: Obtiene Empleado por Id
        public Empleado ObtenerPorId(int id)
        {
            return _repositorio.ObtenerPorId(id);
        }

        // METODO: Devuelve Todos los Empleados Registrados
        public List<Empleado> ListarTodos()
        {
            return _repositorio.ListarTodos();
        }
    }
}
