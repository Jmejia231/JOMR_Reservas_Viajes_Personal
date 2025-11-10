using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JOMR_Reservas_Viajes_Personal
{
    // CLASE: Almacena Destino dentro un Diccionario Heredando Id
    public class Destino : Identificable
    {
        // ATRIBUTOS : PROPIEDADES
        public string Codigo { get; set; }

        public string Nombre { get; set; }

        public string Aerolinea { get; set; }

        public decimal PrecioPorDia { get; set; }

        public int AsientosDisponibles { get; set; }

        // CONSTRUCTOR: Vacio
        public Destino() { }

        // CONSTRUCTOR: con Parametros
        public Destino(int id, string codigo, string nombre, string aerolinea, decimal precioPorDia, int asientosDisponibles)
        {
            Id = id;
            Codigo = codigo;
            Nombre = nombre;
            Aerolinea = aerolinea;
            PrecioPorDia = precioPorDia;
            AsientosDisponibles = asientosDisponibles;
        }

        // Muestra Datos del Destino
        public void MostrarDatos()
        {
            Console.WriteLine("<================================================>");
            Console.WriteLine($"Destino #{Id} | Codigo: {Codigo}");
            Console.WriteLine($"Nombre: {Nombre} | Aerolinea: {Aerolinea}");
            Console.WriteLine($"Precio x Dia: {PrecioPorDia}");
            Console.WriteLine($"Asientos Disponibles: {AsientosDisponibles}");
            Console.WriteLine("<================================================>");
        }
    }
}
