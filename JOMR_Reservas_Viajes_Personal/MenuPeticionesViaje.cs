using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JOMR_Reservas_Viajes_Personal
{
    // CLASE: Menu de Peticiones/Solicitud de Viajes
    public class MenuPeticionesViaje
    {
        private readonly IGestorEmpleado _gestorEmpleado;
        private readonly IGestorSolicitudes _gestorSolicitudes;

        // CONSTRUCTOR: Inyeccion de Dependencias
        public MenuPeticionesViaje(IGestorEmpleado gestorEmpleado, IGestorSolicitudes gestorSolicitudes)
        {
            _gestorEmpleado = gestorEmpleado;
            _gestorSolicitudes = gestorSolicitudes;
        }

        // MOSTRAR MENU
        public void MostrarMenu()
        {
            int opcion;
            do
            {
                Console.Clear();
                Console.WriteLine("<======= PETICIONES DE VIAJE =======>");
                Console.WriteLine("1. Crear Solicitud");
                Console.WriteLine("2. Evaluar Solicitud (Aprobar/Negar)");
                Console.WriteLine("3. Mostrar Solicitudes");
                Console.WriteLine("0. Volver");
                Console.Write("Seleccione una Opcion: ");
                
                int.TryParse(Console.ReadLine(), out opcion);

                switch(opcion)
                {
                    case 1: 
                        CrearSolicitud(); 
                        break;
                    case 2: 
                        EvaluarSolicitud(); 
                        break;
                    case 3: 
                        MostrarSolicitudes(); 
                        break;
                    case 0: 
                        Console.WriteLine("\nVolviendo..."); 
                        break;
                    default: 
                        Console.WriteLine("\nOpcion Invalida...!!!"); 
                        break;
                }

                if(opcion != 0)
                {
                    Console.WriteLine("\nPresione una Tecla para Continuar...!!!");
                    Console.ReadKey();
                }
            }
            while(opcion != 0);
        }

        
        // CREAR SOLICITUD
        private void CrearSolicitud()
        {
            Console.Clear();
            Console.WriteLine("<======= CREAR SOLICITUD DE VIAJE =======>");

            // Mostrar Empleados Activos para Seleccionar
            var activos = _gestorEmpleado.ListarActivos();
            
            if(activos.Count == 0)
            {
                Console.WriteLine("No hay Empleados Activos Disponibles...!!!");
                return;
            }

            Console.WriteLine("\nEmpleados Activos:");
            foreach(var e in activos)
            {
                Console.WriteLine($"ID: {e.Id} | {e.NombreCompleto} | Cargo: {e.Cargo}");
            }

            // Elegir Empleado por Id
            Console.Write("\nIngrese ID del Empleado: ");
            int idEmpleado = int.Parse(Console.ReadLine());
            var empleado = _gestorEmpleado.ObtenerPorId(idEmpleado);

            // Datos de la Solicitud
            int idSolicitud = 0;

            Console.Write("Motivo: ");
            string motivo = Console.ReadLine();

            Console.Write("Dias: ");
            int dias = int.Parse(Console.ReadLine());

            // Crear Solicitud
            _gestorSolicitudes.CrearSolicitud(idSolicitud, empleado, motivo, dias);
            Console.WriteLine("\nSolicitud Creada con Estado: Pendiente.");
        }

        // EVALUAR SOLICITUD
        private void EvaluarSolicitud()
        {
            Console.Clear();
            Console.WriteLine("<======= EVALUAR SOLICITUD =======>");

            Console.Write("ID de la Solicitud: ");
            int idSolicitud = int.Parse(Console.ReadLine());

            Console.Write("Accion (Aprobar/Negar): ");
            string accion = Console.ReadLine();

            if(accion == "Aprobar")
                _gestorSolicitudes.AprobarSolicitud(idSolicitud);
            else if(accion == "Negar")
                _gestorSolicitudes.NegarSolicitud(idSolicitud);
            else
                Console.WriteLine("Accion No Reconocida...!!!");

            Console.WriteLine("\nEvaluacion Realizada...!!!");
        }

        // MOSTRAR SOLICITUD
        private void MostrarSolicitudes()
        {
            Console.Clear();
            Console.WriteLine("<======= TODAS LAS SOLICITUDES =======>");
            var todas = _gestorSolicitudes.ListarTodas();

            if(todas.Count == 0)
            {
                Console.WriteLine("No Hay Solicitudes Registradas...!!!");
                return;
            }

            foreach(var s in todas)
                s.MostrarDatos();
        }
    }
}
