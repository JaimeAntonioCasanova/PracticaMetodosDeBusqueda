using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace metodosBusqueda
{
    public class busquedaAsistencia
    {
        private string[] nombres;

        public busquedaAsistencia()
        {
            // Inicializar arreglo con nombres de estudiantes
            nombres = new string[]
            {
                "Ana García",
                "Luis Rodríguez",
                "María López",
                "Carlos Martínez",
                "Sofia Hernández",
                "Diego Pérez",
                "Valentina Castro",
                "Andrés Morales",
                "Isabella Ruiz",
                "Santiago Vargas"
            };
        }

        
        /// Realiza búsqueda secuencial para verificar si un estudiante está en la lista
        /// el parametro name="nombreBuscado" es el nombre del estudiante a buscar
        /// retornar indice del estudiante si se encuentra, -1 si no está
        public int BusquedaSecuencial(string nombreBuscado)
        {
            // Recorrer el arreglo de forma secuencial
            for (int i = 0; i < nombres.Length; i++)
            {
                // Comparar ignorando mayúsculas/minúsculas
                if (string.Equals(nombres[i], nombreBuscado, StringComparison.OrdinalIgnoreCase))
                {
                    return i; // Retornar índice donde se encontró
                }
            }

            return -1; // No se encontró el estudiante
        }

        
        /// Verifica si un estudiante está presente en la lista
        /// retorna true si está presente, false si no
        public bool EstudirantePresente(string nombreBuscado)
        {
            return BusquedaSecuencial(nombreBuscado) != -1;
        }

        
        /// Muestra todos los estudiantes registrados
        public void MostrarListaEstudiantes()
        {
            Console.WriteLine("Lista de Estudiantes Registrados:");
            Console.WriteLine("=================================");
            for (int i = 0; i < nombres.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {nombres[i]}");
            }
            Console.WriteLine();
        }

        
        /// Ejecuta el ejercicio completo con interacción del usuario
        public void EjecutarEjercicio()
        {
            // Mostrar lista de estudiantes
            MostrarListaEstudiantes();

            while (true)
            {
                //Toma el input del usuario y lo valida
                Console.Write("Ingrese el nombre del estudiante a buscar (o 'salir' para terminar): ");
                string nombreBuscado = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(nombreBuscado) ||
                    nombreBuscado.ToLower() == "salir")
                {
                    break;
                }

                // Realizar búsqueda
                int indice = BusquedaSecuencial(nombreBuscado);

                Console.WriteLine("\n--- RESULTADO DE LA BÚSQUEDA ---");

                //Confirma si el estudiante se encuentra presente o no
                if (indice != -1)
                {
                    Console.WriteLine($"✓ PRESENTE: {nombres[indice]} fue encontrado en la posición {indice + 1}");
                    Console.WriteLine($"  Índice del arreglo: {indice}");
                }
                else
                {
                    Console.WriteLine($"✗ AUSENTE: {nombreBuscado} NO está en la lista de asistencia");
                }

                // Mostrar estadísticas de la búsqueda
                MostrarEstadisticasBusqueda(nombreBuscado, indice);

                Console.WriteLine("\n" + new string('-', 50) + "\n");
            }
        }

        
        /// Muestra estadísticas sobre la eficiencia de la búsqueda
        
        /// <param name="nombreBuscado">Nombre que se buscó</param>
        /// <param name="indice">Índice donde se encontró (-1 si no se encontró)</param>
        private void MostrarEstadisticasBusqueda(string nombreBuscado, int indice)
        {
            Console.WriteLine("\n--- ESTADÍSTICAS ---");
            Console.WriteLine($"Total de estudiantes en la lista: {nombres.Length}");

            if (indice != -1)
            {
                Console.WriteLine($"Comparaciones realizadas: {indice + 1}");
                double eficiencia = ((double)(indice + 1) / nombres.Length) * 100;
                Console.WriteLine($"Eficiencia: Se necesitó revisar {eficiencia:F1}% de la lista");
            }
            else
            {
                Console.WriteLine($"Comparaciones realizadas: {nombres.Length} (búsqueda completa)");
                Console.WriteLine("Eficiencia: Se revisó toda la lista sin encontrar el elemento");
            }
        }
    }
}
