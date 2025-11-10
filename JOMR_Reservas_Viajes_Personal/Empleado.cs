using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JOMR_Reservas_Viajes_Personal
{
    // CLASE HIJA: Extiende Propiedades de Persona
    public class Empleado : Persona
    {
        public string Cargo { get; set; }

        public string Estado { get; set; }

        // CONSTRUCTOR: Vacio
        public Empleado() { }

        // CONSTRUCTOR: Utilizando Parámetros
        public Empleado(int id, string nombreCompleto, string dni, string cargo, string estado)
            : base(id, nombreCompleto, dni)
        {
            Cargo = cargo;
            Estado = estado;
        }

        // METODO: Mostrar Detalles de Empleado - Polimorfismo
        public override void MostrarDatos()
        {
            base.MostrarDatos();

            Console.WriteLine($"Cargo: {Cargo}");
            Console.WriteLine($"Estado: {Estado}");
            Console.WriteLine("--------------------------------------------------");
        }
    }
}
