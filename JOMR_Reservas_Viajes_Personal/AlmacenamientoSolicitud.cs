using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JOMR_Reservas_Viajes_Personal
{
    // CLASE: Almacenamiento para Solicitudes de Viaje
    public class AlmacenamientoSolicitud : ISolicitudRepositorio
    {
        // Lista Donde se Almacenan las Solicitudes
        private readonly List<SolicitudViaje> _solicitudes = new List<SolicitudViaje>();
        private int _siguienteId = 1;

        // METODOS HEREDADOS

        // METODO: Agrega una Nueva Solicitud
        public void Agregar(SolicitudViaje entidad)
        {
            if(entidad.Id == 0)
                entidad.Id = _siguienteId++;

            _solicitudes.Add(entidad);
        }

        // METODO: Actualiza Solicitud Existente Segun su Id
        public void Actualizar(SolicitudViaje entidad)
        {
            for(int i = 0; i < _solicitudes.Count; i++)
            {
                if(_solicitudes[i].Id == entidad.Id)
                {
                    _solicitudes[i] = entidad;
                    break;
                }
            }
        }

        // METODO: Obtiene Solicitud Especifica por su Id
        public SolicitudViaje ObtenerPorId(int id)
        {
            for(int i = 0; i < _solicitudes.Count; i++)
            {
                if(_solicitudes[i].Id == id)
                    return _solicitudes[i];
            }
            return null; 
        }

        // METODO: Devuelve Todas las Solicitudes Registradas
        public List<SolicitudViaje> ListarTodos()
        {
            return new List<SolicitudViaje>(_solicitudes);
        }

        // METODO: Elimina Solicitud segun su Id
        public void Eliminar(int id)
        {
            for(int i = 0; i < _solicitudes.Count; i++)
            {
                if(_solicitudes[i].Id == id)
                {
                    _solicitudes.RemoveAt(i);
                    break; // Sale del bucle tras eliminar
                }
            }
        }

        // METODO PROPIO

        // METODO: Lista Solicitudes Dependiendo del Estado Incicado
        public List<SolicitudViaje> ListarPorEstado(string estado)
        {
            var result = new List<SolicitudViaje>();

            for(int i = 0; i < _solicitudes.Count; i++)
            {
                if(_solicitudes[i].Estado == estado)
                    result.Add(_solicitudes[i]);
            }

            return result;
        }
    }
}
