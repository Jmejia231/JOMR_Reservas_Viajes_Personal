using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JOMR_Reservas_Viajes_Personal
{
    public class AlmacenamientoReserva : IReservaRepositorio
    {
        // Lista Privada donde se Almacenan las Reservas
        private readonly List<Reserva> _reservas = new List<Reserva>();
        private int _siguienteId = 1;

        // METODO: Agregar Reserva a Lista Privada
        public void Agregar(Reserva entidad)
        {
            if(entidad.Id == 0)
                entidad.Id = _siguienteId++;

            _reservas.Add(entidad);
        }

        // METODO: Actualizar Reserva por ID
        public void Actualizar(Reserva entidad)
        {
            for(int i = 0; i < _reservas.Count; i++)
            {
                if(_reservas[i].Id == entidad.Id)
                {
                    _reservas[i] = entidad;
                    break;
                }
            }
        }

        // METODO: Obtener la Reserva por ID
        public Reserva ObtenerPorId(int id)
        {
            for(int i = 0; i < _reservas.Count; i++)
            {
                if(_reservas[i].Id == id)
                    return _reservas[i];
            }
            return null;
        }

        // METODO: Devuelve Todas las Reservas Almacenadas
        public List<Reserva> ListarTodos()
        {
            return new List<Reserva>(_reservas);
        }

        // METODO: Elimina Reserva por Id
        public void Eliminar(int id)
        {
            for(int i = 0; i < _reservas.Count; i++)
            {
                if(_reservas[i].Id == id)
                {
                    _reservas.RemoveAt(i);
                    break; // Sale tras eliminar
                }
            }
        }

        // METODO: Listar Todas las Reservas en Estado Activo
        public List<Reserva> ListarActivas()
        {
            var resultado = new List<Reserva>();
            for(int i = 0; i < _reservas.Count; i++)
            {
                if(_reservas[i].Estado == "Activa")
                {
                    resultado.Add(_reservas[i]);
                }
            }
            return resultado;
        }

        // METODO: Listar Todas las Reservas en Estado Inactivo
        public List<Reserva> ListarCanceladas()
        {
            var resultado = new List<Reserva>();
            for(int i = 0; i < _reservas.Count; i++)
            {
                if(_reservas[i].Estado == "Cancelada")
                {
                    resultado.Add(_reservas[i]);
                }
            }
            return resultado;
        }

        // METODO: Devuelve la Reserva por Id
        public Reserva ObtenerPorSolicitudId(int idSolicitud)
        {
            for(int i = 0; i < _reservas.Count; i++)
            {
                // Se asume que Reserva.Solicitud no es null en este ejercicio.
                if(_reservas[i].Solicitud != null && _reservas[i].Solicitud.Id == idSolicitud)
                {
                    return _reservas[i];
                }
            }
            return null;
        }
    }
}
