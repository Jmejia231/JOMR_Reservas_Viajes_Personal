using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JOMR_Reservas_Viajes_Personal
{
    // INTERFAZ: Generica que Define los Metodos de un Repositorio
    public interface IRepositorio<T>
    {
        // METODO: Crea o Agrega una Entidad al Repositorio.
        void Agregar(T entidad);

        // METODO: Modifica una Entidad Existente
        void Actualizar(T entidad);

        // METODO: Obtiene una Entidad por su Id
        T ObtenerPorId(int id);

        // Devuelve todas las entidades.
        List<T> ListarTodos();

        // Elimina una entidad por Id.
        void Eliminar(int id);
    }
}
