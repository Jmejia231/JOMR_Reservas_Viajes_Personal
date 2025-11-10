using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JOMR_Reservas_Viajes_Personal
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Repositorios de Almacenamientos
            IEmpleadoRepositorio repoEmpleado = new AlmacenamientoEmpleado();
            ISolicitudRepositorio repoSolicitud = new AlmacenamientoSolicitud();
            IReservaRepositorio repoReserva = new AlmacenamientoReserva();

            // Gestores de cada Seccion que usan los Repositorios
            IGestorEmpleado gestorEmpleado = new GestorEmpleado(repoEmpleado);
            IGestorSolicitudes gestorSolicitudes = new GestorSolicitudes(repoSolicitud);
            IGestorReserva gestorReservas = new GestorReserva(repoReserva);

            // Menus de los Gestores
            var menuPersonal = new MenuGestionPersonal(gestorEmpleado);
            var menuPeticiones = new MenuPeticionesViaje(gestorEmpleado, gestorSolicitudes);
            var menuReservas = new MenuReservas(gestorReservas, gestorSolicitudes);

            // MENU PRINCIPAL
            int opcion;
            do
            {
                Console.Clear();
                Console.WriteLine("<========================================>");
                Console.WriteLine("      SISTEMA DE RESERVAS DE VIAJES     ");
                Console.WriteLine("<========================================>");
                Console.WriteLine("1. Gestion de Personal");
                Console.WriteLine("2. Peticiones de Viaje");
                Console.WriteLine("3. Gestion de Reservas");
                Console.WriteLine("0. Salir");
                Console.Write("Seleccione una opción: ");

                int.TryParse(Console.ReadLine(), out opcion);

                switch(opcion)
                {
                    case 1:
                        // Submenu: Gestion de Personal
                        menuPersonal.MostrarMenu();
                        break;

                    case 2:
                        // Submenu: Peticiones de Viaje
                        menuPeticiones.MostrarMenu();
                        break;

                    case 3:
                        // Submenu: Gestion de Reservas
                        menuReservas.MostrarMenu();
                        break;

                    case 0:
                        Console.WriteLine("\nSaliendo del Sistema...!!!");
                        break;

                    default:
                        Console.WriteLine("\nOpcion Invalida...!!!");
                        Console.WriteLine("Presione Una Tecla Para Continuar...");
                        Console.ReadKey();
                        break;
                }

            } while(opcion != 0);
        }
    }
}


/// <summary>
/// Este Metodo Debe Retornar los valores asignados etc...
/// </summary>
/// <param name="dato"></param>
/// 



