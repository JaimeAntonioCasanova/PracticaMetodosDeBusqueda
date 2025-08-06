using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace metodosBusqueda
{
    public class busquedaCalificaciones
    {
        private double[] notas;
        private string[] estudiantes;

        public busquedaCalificaciones()
        {
            // Arreglo de notas ordenado de menor a mayor
            notas = new double[]
            {
                65.5, 67.8, 72.3, 74.1, 76.9, 78.5, 81.2, 83.7,
                85.4, 87.6, 89.1, 91.3, 92.8, 94.2, 96.7, 98.1
            };

            // Estudiantes correspondientes a cada nota (mismo orden)
            estudiantes = new string[]
            {
                "Pedro Morales", "Ana Jiménez", "Luis Castro", "María Fernández",
                "Carlos Ruiz", "Sofia Mendoza", "Diego López", "Valentina Torres",
                "Andrés García", "Isabella Herrera", "Santiago Vargas", "Camila Rojas",
                "Mateo Sánchez", "Gabriela Cruz", "Sebastián Díaz", "Daniela Ortiz"
            };
        }

       
        // Implementa búsqueda binaria para encontrar una calificación específica
        // el parametro name="notaBuscada" es la calificación a buscar
        // Retorna el indice de la nota si se encuentra, -1 si no existe
        public int BusquedaBinaria(double notaBuscada)
        {
            int inicio = 0;
            int fin = notas.Length - 1;
            int comparaciones = 0;

            Console.WriteLine("\n--- PROCESO DE BÚSQUEDA BINARIA ---");

            //Realiza la busqueda binaria para luego mostrar resultados
            while (inicio <= fin)
            {
                comparaciones++;
                int medio = inicio + (fin - inicio) / 2;

                Console.WriteLine($"Iteración {comparaciones}:");
                Console.WriteLine($"  Rango: [{inicio}, {fin}] - Medio: {medio}");
                Console.WriteLine($"  Comparando {notaBuscada} con notas[{medio}] = {notas[medio]}");

                if (Math.Abs(notas[medio] - notaBuscada) < 0.01) // Comparación con tolerancia para decimales
                {
                    Console.WriteLine($"   ¡Encontrado en {comparaciones} comparaciones!");
                    MostrarEstadisticas(comparaciones);
                    return medio;
                }
                else if (notaBuscada < notas[medio])
                {
                    Console.WriteLine($"   Buscar en mitad izquierda");
                    fin = medio - 1;
                }
                else
                {
                    Console.WriteLine($"   Buscar en mitad derecha");
                    inicio = medio + 1;
                }
            }

            Console.WriteLine($"   No encontrado después de {comparaciones} comparaciones");
            MostrarEstadisticas(comparaciones);
            return -1;
        }

        
        // Busca múltiples ocurrencias de una calificación (para casos de empate)
        // Retorna la lista de índices donde aparece la calificación
        public int[] BuscarTodasLasOcurrencias(double notaBuscada)
        {
            int indiceBase = BusquedaBinaria(notaBuscada);

            if (indiceBase == -1)
                return new int[0];

            // Buscar hacia la izquierda y derecha para encontrar todas las ocurrencias
            int inicio = indiceBase;
            int fin = indiceBase;

            // Buscar hacia la izquierda
            while (inicio > 0 && Math.Abs(notas[inicio - 1] - notaBuscada) < 0.01)
            {
                inicio--;
            }

            // Buscar hacia la derecha
            while (fin < notas.Length - 1 && Math.Abs(notas[fin + 1] - notaBuscada) < 0.01)
            {
                fin++;
            }

            // Crear arreglo con todos los índices
            int[] ocurrencias = new int[fin - inicio + 1];
            for (int i = 0; i < ocurrencias.Length; i++)
            {
                ocurrencias[i] = inicio + i;
            }

            return ocurrencias;
        }

        
        // Muestra todas las calificaciones ordenadas con sus estudiantes
        public void MostrarCalificaciones()
        {
            Console.WriteLine("Calificaciones Ordenadas (Menor a Mayor):");
            Console.WriteLine("==========================================");
            for (int i = 0; i < notas.Length; i++)
            {
                Console.WriteLine($"{i + 1:D2}. {estudiantes[i],-20} - {notas[i]:F1}");
            }
            Console.WriteLine();
        }

        
        // Muestra estadísticas de la búsqueda binaria realizada
        public void MostrarEstadisticas(int comparaciones)
        {
            Console.WriteLine("\n--- ESTADÍSTICAS DE BÚSQUEDA BINARIA ---");
            Console.WriteLine($"Total de elementos en el arreglo: {notas.Length}");
            Console.WriteLine($"Comparaciones realizadas: {comparaciones}");
            Console.WriteLine($"Máximo de comparaciones posibles: {(int)Math.Ceiling(Math.Log2(notas.Length))}");

            double eficiencia = ((double)comparaciones / (int)Math.Ceiling(Math.Log2(notas.Length))) * 100;
            Console.WriteLine($"Eficiencia: {eficiencia:F1}% del máximo teórico");
        }

        
        // Ejecuta el ejercicio con interacción del usuario
        public void EjecutarEjercicio()
        {
            MostrarCalificaciones();

            while (true)
            {
                Console.Write("Ingrese la calificación a buscar (0.0 - 100.0) o 'salir': ");
                string entrada = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(entrada) || entrada.ToLower() == "salir")
                {
                    break;
                }

                if (double.TryParse(entrada, out double notaBuscada))
                {
                    if (notaBuscada < 0 || notaBuscada > 100)
                    {
                        Console.WriteLine("  La calificación debe estar entre 0.0 y 100.0");
                        continue;
                    }

                    Console.WriteLine($"\n--- BUSCANDO CALIFICACIÓN: {notaBuscada:F1} ---");

                    // Realizar búsqueda binaria
                    int indice = BusquedaBinaria(notaBuscada);

                    Console.WriteLine("\n--- RESULTADO ---");
                    if (indice != -1)
                    {
                        Console.WriteLine($" ENCONTRADO: {estudiantes[indice]} obtuvo {notas[indice]:F1}");
                        Console.WriteLine($" Posición en ranking: #{indice + 1}");

                        // Buscar si hay otros estudiantes con la misma calificación
                        int[] todasOcurrencias = BuscarTodasLasOcurrencias(notaBuscada);
                        if (todasOcurrencias.Length > 1)
                        {
                            Console.WriteLine($"\n  Nota: {todasOcurrencias.Length} estudiantes obtuvieron esta calificación:");
                            foreach (int i in todasOcurrencias)
                            {
                                Console.WriteLine($"    - {estudiantes[i]} - {notas[i]:F1}");
                            }
                        }
                    }
                    else
                    {
                        Console.WriteLine($" NO ENCONTRADO: Ningún estudiante obtuvo {notaBuscada:F1}");

                        // Sugerir calificaciones cercanas
                        Console.WriteLine("\n  Calificaciones más cercanas:");
                        for (int i = 0; i < notas.Length; i++)
                        {
                            if (Math.Abs(notas[i] - notaBuscada) <= 2.0)
                            {
                                Console.WriteLine($"    - {estudiantes[i]}: {notas[i]:F1}");
                            }
                        }
                    }

                    // Mostrar estadísticas fue movido al método BusquedaBinaria
                }
                else
                {
                    Console.WriteLine("⚠  Por favor ingrese un número válido.");
                }

                Console.WriteLine("\n" + new string('=', 60) + "\n");
            }
        }
    }
}
