using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JOMR_Reservas_Viajes_Personal
{

    /// <summary>
    /// CLASE BASE: para que Todos Compartan Atributo de ID Dentro del Sistema
    /// Evita repetir la propiedad de: Id (Identificador Unico)
    /// </summary>
    public abstract class Identificable
    {
        /// <summary>
        /// PROPIEDAD: Identificador Unico Interno del Sistema
        /// </summary>
        public int Id { get; set; }
    }
}
