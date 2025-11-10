using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JOMR_Reservas_Viajes_Personal
{
    // CLASE: Menu de la Gestion de Personal
    public class MenuGestionPersonal
    {
        private readonly IGestorEmpleado _gestorEmpleado;

        // CONSTRUCTOR: Recibe el Gestor por Inyección de Dependencias
        public MenuGestionPersonal(IGestorEmpleado gestorEmpleado)
        {
            _gestorEmpleado = gestorEmpleado;
        }

        // MOSTRAR MENU
        public void MostrarMenu()
        {
            int opcion;
            do
            {
                Console.Clear();
                Console.WriteLine("<======= GESTION DE PERSONAL =======>");
                Console.WriteLine("1. Registrar Empleado");
                Console.WriteLine("2. Modificar Empleado");
                Console.WriteLine("3. Mostrar Empleados Activos");
                Console.WriteLine("0. Salir");
                Console.Write("Seleccione una opcion: ");

                // Convertimos la Opcion Seleccionada
                int.TryParse(Console.ReadLine(), out opcion);

                switch(opcion)
                {
                    case 1:
                        RegistrarEmpleado();
                        break;
                    case 2:
                        ModificarEmpleado();
                        break;
                    case 3:
                        MostrarActivos();
                        break;
                    case 0:
                        Console.WriteLine("\nSaliendo del Menu...");
                        break;
                    default:
                        Console.WriteLine("\nOpcion Invalida...!!!");
                        break;
                }

                if(opcion != 0)
                {
                    Console.WriteLine("\nPresione una Tecla para Continuar...");
                    Console.ReadKey();
                }

            } while(opcion != 0);
        }


        // METODOS PRIVADOS
        private void RegistrarEmpleado()
        {
            Console.Clear();
            Console.WriteLine("<======= REGISTRAR EMPLEADO =======>");

            int id = 0;

            Console.Write("Nombre Completo: ");
            string nombre = Console.ReadLine();

            Console.Write("DNI: ");
            string dni = Console.ReadLine();

            Console.Write("Cargo: ");
            string cargo = Console.ReadLine();

            Console.Write("Estado (Activo/Inactivo): ");
            string estado = Console.ReadLine();

            _gestorEmpleado.RegistrarEmpleado(id, nombre, dni, cargo, estado);

            Console.WriteLine("\nEmpleado Registrado Correctamente...!!!");
        }

        private void ModificarEmpleado()
        {
            Console.Clear();
            Console.WriteLine("<======= MODIFICAR EMPLEADO =======>");

            // Mostrar Lista de Los Empleados
            var empleados = _gestorEmpleado.ListarTodos();
            if(empleados.Count == 0)
            {
                Console.WriteLine("No hay empleados registrados.");
                return;
            }

            Console.WriteLine("\n<======= EMPLEADOS REGISTRADOS =======>");
            foreach(var e in empleados)
            {
                Console.WriteLine($"ID: {e.Id} | {e.NombreCompleto} | DNI: {e.Dni} | Cargo: {e.Cargo} | Estado: {e.Estado}");
            }

            Console.Write("Ingrese el ID a modificar: ");
            int id = int.Parse(Console.ReadLine());

            Console.Write("Nuevo Cargo: ");
            string nuevoCargo = Console.ReadLine();

            Console.Write("Nuevo Estado (Activo/Inactivo): ");
            string nuevoEstado = Console.ReadLine();

            _gestorEmpleado.ModificarEmpleado(id, nuevoCargo, nuevoEstado);

            Console.WriteLine("\nDatos Actualizados Correctamente...!!!");
        }

        private void MostrarActivos()
        {
            Console.Clear();
            Console.WriteLine("<======= EMPLEADOS (ACTIVOS) =======>");

            var empleados = _gestorEmpleado.ListarActivos();

            if(empleados.Count == 0)
            {
                Console.WriteLine("No Hay Empleados Activos Registrados...!!!");
                return;
            }

            foreach(var e in empleados)
            {
                e.MostrarDatos();
            }
        }

    }
}
