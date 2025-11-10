using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JOMR_Reservas_Viajes_Personal
{
    /// <summary>
    /// CLASE PADRE: Abstracta Para Representar Toda Persona Dentro Del Sistema
    /// Heredando de <see cref="Identificable"/> agregando datos comunes (Id)
    /// </summary>
    public abstract class Persona : Identificable 
    {
        /// <summary>
        /// PROPIEDAD: Nombres Completos
        /// </summary>
        public string NombreCompleto { get; set; } 
        
        /// <summary>
        /// PROPIEDAD: Documento Nacional de Identidad
        /// </summary>
        public string Dni { get; set; } 

        /// <summary>
        /// CONSTRUCTOR: Vacio, Permite Crear Objetos sin Pasar Valores
        /// </summary>
        protected Persona() { }

        /// <summary>
        /// CONSTRUCTOR: Utilizando Parámetros Permite Asignar Valores al Crear Persona
        /// </summary>
        /// <param name="id">Identificador</param>
        /// <param name="nombreCompleto">Nombre Completo</param>
        /// <param name="dni">Documento de Identidad</param>
        protected Persona(int id, string nombreCompleto, string dni)
        {
            Id = id;                       
            NombreCompleto = nombreCompleto;
            Dni = dni;
        }

        /// <summary>
        /// METODO: Mostrar Detalles de Persona
        /// </summary>
        public virtual void MostrarDatos()
        {
            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine($"ID: {Id}");
            Console.WriteLine($"Nombre Completo: {NombreCompleto}");
            Console.WriteLine($"DNI: {Dni}");
            Console.WriteLine("--------------------------------------------------");
        }
    }
}
