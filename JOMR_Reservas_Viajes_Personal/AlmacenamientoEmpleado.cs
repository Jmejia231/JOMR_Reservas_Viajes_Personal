using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JOMR_Reservas_Viajes_Personal
{
    // CLASE: Almacenamiento de Datos de Empleados cumpliendo con la Interfaz Empleado Repositorio
    public class AlmacenamientoEmpleado : IEmpleadoRepositorio
    {
        // Lista Privada Almacena los Empleados.
        private readonly List<Empleado> _empleados = new List<Empleado>();

        // Contador Interno para los Ids
        private int _siguienteId = 1;

        // METODO: Agrega un Nuevo Empleado
        public void Agregar(Empleado entidad)
        {
            if(entidad.Id == 0)
                entidad.Id = _siguienteId++;

            _empleados.Add(entidad);
        }
        
        // METODO: Actualiza un Empleado Existente
        public void Actualizar(Empleado entidad)
        {
            for(int i = 0; i < _empleados.Count; i++)
            {
                if(_empleados[i].Id == entidad.Id)
                {
                    _empleados[i] = entidad;
                    break;
                }
            }
        }

        // METODO: Devuelve Empleado con el Id Indicado
        public Empleado ObtenerPorId(int id)
        {
            for(int i = 0; i < _empleados.Count; i++)
            {
                if(_empleados[i].Id == id)
                    return _empleados[i];
            }
            return null;
        }

        // METODO: Devuelve Lista con Todos los Empleados
        public List<Empleado> ListarTodos()
        {
            return new List<Empleado>(_empleados);
        }

        // METODO: Elimina Empleado por su Id
        public void Eliminar(int id)
        {
            for(int i = 0; i < _empleados.Count; i++)
            {
                if(_empleados[i].Id == id)
                {
                    _empleados.RemoveAt(i);
                    break;
                }
            }
        }

        // METODO: Devuelve Lista de los Empleados en Estado Activo
        public List<Empleado> ListarActivos()
        {
            var activos = new List<Empleado>();
            for(int i = 0; i < _empleados.Count; i++)
            {
                if(_empleados[i].Estado == "Activo")
                {
                    activos.Add(_empleados[i]);
                }
            }
            return activos;
        }


    }
}
