using metodosBusqueda;
using System;

namespace metodosBusqueda
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== SISTEMA COMPLETO DE ALGORITMOS DE BÚSQUEDA ===\n");

            bool continuar = true;

            while (continuar)
            {
                MostrarMenuPrincipal();

                Console.Write("Seleccione una opción: ");
                string opcion = Console.ReadLine();

                Console.Clear();

                switch (opcion)
                {
                    case "1":
                        EjecutarBusquedaSecuencial1();
                        break;
                    case "2":
                        EjecutarBusquedaSecuencial2();
                        break;
                    case "3":
                        EjecutarBusquedaBinaria1();
                        break;
                    case "4":
                        EjecutarBusquedaBinaria2();
                        break;
                    case "5":
                        EjecutarBusquedaExterna();
                        break;
                    case "0":
                        continuar = false;
                        Console.WriteLine("¡Gracias por usar el Sistema de Búsquedas!");
                        break;
                    default:
                        Console.WriteLine("⚠️  Opción inválida. Presione cualquier tecla para continuar...");
                        Console.ReadKey();
                        break;
                }

                if (continuar && (opcion.Length == 1 && "12345".Contains(opcion)))
                {
                    Console.WriteLine("\n" + new string('=', 60));
                    Console.WriteLine("Presione cualquier tecla para volver al menú principal...");
                    Console.ReadKey();
                }

                Console.Clear();
            }
        }

        static void MostrarMenuPrincipal()
        {
            Console.WriteLine("╔══════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                    MENÚ PRINCIPAL                        ║");
            Console.WriteLine("║              ALGORITMOS DE BÚSQUEDA                      ║");
            Console.WriteLine("╠══════════════════════════════════════════════════════════╣");
            Console.WriteLine("║                 BÚSQUEDA SECUENCIAL                      ║");
            Console.WriteLine("║  1. Ejercicio 1 - Verificar Asistencia                   ║");
            Console.WriteLine("║  2. Ejercicio 2 - Productos Agotados                     ║");
            Console.WriteLine("║                                                          ║");
            Console.WriteLine("║                  BÚSQUEDA BINARIA                        ║");
            Console.WriteLine("║  3. Ejercicio 3 - Buscar Calificación                    ║");
            Console.WriteLine("║  4. Ejercicio 4 - Validar Código de Descuento            ║");
            Console.WriteLine("║                                                          ║");
            Console.WriteLine("║                  BÚSQUEDA EXTERNA                        ║");
            Console.WriteLine("║  5. Ejercicio 5 - Verificar Cliente (Registro Masivo)    ║");
            Console.WriteLine("║                                                          ║");
            Console.WriteLine("║  0. Salir del Sistema                                    ║");
            Console.WriteLine("╚══════════════════════════════════════════════════════════╝");
            Console.WriteLine();
        }

        // MÉTODOS PARA EJECUTAR CADA EJERCICIO

        static void EjecutarBusquedaSecuencial1()
        {
            Console.WriteLine("=== PARTE I - BÚSQUEDA SECUENCIAL ===");
            Console.WriteLine("=== EJERCICIO 1: VERIFICAR ASISTENCIA ===\n");
            busquedaAsistencia ejercicio = new busquedaAsistencia();
            ejercicio.EjecutarEjercicio();
        }

        static void EjecutarBusquedaSecuencial2()
        {
            Console.WriteLine("=== PARTE I - BÚSQUEDA SECUENCIAL ===");
            Console.WriteLine("=== EJERCICIO 2: PRODUCTOS AGOTADOS ===\n");
            busquedaProducto ejercicio = new busquedaProducto();
            ejercicio.EjecutarEjercicio();
        }

        static void EjecutarBusquedaBinaria1()
        {
            Console.WriteLine("=== PARTE II - BÚSQUEDA BINARIA ===");
            Console.WriteLine("=== EJERCICIO 3: BUSCAR CALIFICACIÓN ESPECÍFICA ===\n");
            busquedaCalificaciones ejercicio = new busquedaCalificaciones();
            ejercicio.EjecutarEjercicio();
        }

        static void EjecutarBusquedaBinaria2()
        {
            Console.WriteLine("=== PARTE II - BÚSQUEDA BINARIA ===");
            Console.WriteLine("=== EJERCICIO 4: VALIDACIÓN DE CÓDIGO DE DESCUENTO ===\n");
            busquedaCodigos ejercicio = new busquedaCodigos();
            ejercicio.EjecutarEjercicio();
        }

        static void EjecutarBusquedaExterna()
        {
            Console.WriteLine("=== PARTE III - BÚSQUEDA EXTERNA ===");
            Console.WriteLine("=== EJERCICIO 5: VERIFICAR CLIENTE EN REGISTRO MASIVO ===\n");
            busquedaExterna ejercicio = new busquedaExterna();
            ejercicio.EjecutarEjercicio();
        }
    }


}
