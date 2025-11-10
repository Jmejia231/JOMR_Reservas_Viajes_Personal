using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JOMR_Reservas_Viajes_Personal
{
    // CLASE: Menu Para Seccion de Gestion de Reservas
    public class MenuReservas
    {
        private readonly IGestorReserva _gestorReservas;
        private readonly IGestorSolicitudes _gestorSolicitudes;

        private readonly Dictionary<string, Destino> _catalogoDestinos;

        public MenuReservas(IGestorReserva gestorReservas, IGestorSolicitudes gestorSolicitudes)
        {
            _gestorReservas = gestorReservas;
            _gestorSolicitudes = gestorSolicitudes;

            // Creamos un catálogo base de destinos (simulación de tabla)
            _catalogoDestinos = new Dictionary<string, Destino>
            {
                { "LIM", new Destino(1, "LIM", "Lima", "LATAM", 150m, 10) },
                { "CUZ", new Destino(2, "CUZ", "Cusco", "Sky Airline", 180m, 8) },
                { "ARE", new Destino(3, "ARE", "Arequipa", "JetSmart", 130m, 12) },
                { "MIA", new Destino(4, "MIA", "Miami", "American Airlines", 600m, 5) }
            };
        }

        // MENU PRINCIPAL
        public void MostrarMenu()
        {
            int opcion;
            do
            {
                Console.Clear();
                Console.WriteLine("<======= GESTION DE RESERVAS =======>");
                Console.WriteLine("1. Realizar Reserva");
                Console.WriteLine("2. Modificar Reserva");
                Console.WriteLine("3. Mostrar Reservas");
                Console.WriteLine("4. Cancelar Reserva");
                Console.WriteLine("0. Volver");
                Console.Write("Seleccione una opción: ");
                int.TryParse(Console.ReadLine(), out opcion);

                switch(opcion)
                {
                    case 1:
                        RealizarReserva();
                        break;
                    case 2:
                        ModificarReserva();
                        break;
                    case 3:
                        MostrarReservas();
                        break;
                    case 4:
                        CancelarReserva();
                        break;
                    case 0:
                        Console.WriteLine("\nVolviendo al Menu Principal...!!!");
                        break;
                    default:
                        Console.WriteLine("\nOpcion Invalida...!!!");
                        break;
                }

                if(opcion != 0)
                {
                    Console.WriteLine("\nPresione Una Tecla Para Continuar...");
                    Console.ReadKey();
                }

            } while(opcion != 0);
        }
        // METODO: Procedimiento Realizar Reserva
        private void RealizarReserva()
        {
            Console.Clear();
            Console.WriteLine("<======= Realizar Reserva =======>");

            // Listar Solicitudes Aprobadas
            var aprobadas = _gestorSolicitudes.ListarPorEstado("Aprobada");

            if(aprobadas.Count == 0)
            {
                Console.WriteLine("No Hay Solicitudes Aprobadas Para Reservar...!!!");
                return;
            }

            Console.WriteLine("\nSolicitudes aprobadas:");
            foreach(var s in aprobadas)
            {
                Console.WriteLine($"ID Solicitud: {s.Id} | Empleado: {s.Empleado.NombreCompleto} | Motivo: {s.Motivo}");
            }

            // Seleccionar Solicitud
            Console.Write("\nIngrese ID de la Solicitud: ");
            int idSolicitud = int.Parse(Console.ReadLine());
            var solicitud = _gestorSolicitudes.ObtenerPorId(idSolicitud);

            // Mostrar Diccionario de Destinos
            Console.WriteLine("\nDestinos Disponibles:");
            foreach(var d in _catalogoDestinos.Values)
            {
                d.MostrarDatos();
            }

            // Elegir Destino por Codigo
            Console.Write("\nIngrese Codigo del Destino: ");
            string codigoDestino = Console.ReadLine();

            if(!_catalogoDestinos.ContainsKey(codigoDestino))
            {
                Console.WriteLine("Codigo No Encontrado...!!!");
                return;
            }

            var destinoSeleccionado = _catalogoDestinos[codigoDestino];

            // Crear Reserva
            int idReserva = 0;

            _gestorReservas.RealizarReserva(idReserva, solicitud, destinoSeleccionado);
            Console.WriteLine("\nReserva Creada Correctamente...!!!");
        }

        // METODO: Procedimiento Modificar Destino
        private void ModificarReserva()
        {
            Console.Clear();
            Console.WriteLine("<======= MODIFICAR RESERVA - DESTINO =======>");

            Console.Write("Ingrese ID de la reserva: ");
            int idReserva = int.Parse(Console.ReadLine());
            var reserva = _gestorReservas.ObtenerPorId(idReserva);

            if(reserva == null)
            {
                Console.WriteLine("No se Encontro la Reserva...!!!");
                return;
            }

            Console.WriteLine("\nDestino actual:");
            reserva.Destino.MostrarDatos();

            // Mostrar Diccionario Nuevamente
            Console.WriteLine("\nCatálogo de destinos disponibles:");
            foreach(var d in _catalogoDestinos.Values)
            {
                d.MostrarDatos();
            }

            Console.Write("\nIngrese Codigo del Nuevo Destino: ");
            string codigoNuevo = Console.ReadLine();

            if(!_catalogoDestinos.ContainsKey(codigoNuevo))
            {
                Console.WriteLine("Codigo de Destino No Valido...!!!");
                return;
            }

            var nuevoDestino = _catalogoDestinos[codigoNuevo];
            _gestorReservas.ModificarDestino(idReserva, nuevoDestino);

            Console.WriteLine("\nDestino Modificado Correctamente...!!!");
        }

        // METODO: Procedimiento Mostrar Reservas
        private void MostrarReservas()
        {
            Console.Clear();
            Console.WriteLine("<======= LISTADO DE RESERVAS =======>");

            var reservas = _gestorReservas.ListarTodas();

            if(reservas.Count == 0)
            {
                Console.WriteLine("No Existen Reservas Registradas...!!!");
                return;
            }

            foreach(var r in reservas)
                r.MostrarDatos();
        }

        // METODO: PROCEDIMIENTO Cancelar Reservas
        private void CancelarReserva()
        {
            Console.Clear();
            Console.WriteLine("<======= CANCELAR RESERVA =======>");

            Console.Write("Ingrese ID de la Reserva a Cancelar: ");
            int idReserva = int.Parse(Console.ReadLine());

            _gestorReservas.CancelarReserva(idReserva);

            Console.WriteLine("\nReserva Cancelada...!!!");
        }
    }
}
