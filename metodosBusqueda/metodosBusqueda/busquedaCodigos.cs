using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace metodosBusqueda
{
    public class busquedaCodigos
    {
        private int[] codigosDescuento;
        private string[] tiposDescuento;
        private double[] porcentajesDescuento;

        public busquedaCodigos()
        {
            // Arreglo de códigos ordenado de menor a mayor
            codigosDescuento = new int[]
            {
                1001, 1025, 1100, 1234, 1500, 1750, 2000, 2150,
                2500, 2750, 3000, 3333, 3500, 4000, 4500, 5000,
                5555, 6000, 7000, 7777, 8000, 8500, 9000, 9999
            };

            // Tipos de descuento correspondientes a cada código
            tiposDescuento = new string[]
            {
                "Estudiante", "Primera Compra", "Navidad", "Cliente VIP", "San Valentín",
                "Primavera", "Verano", "Cliente Frecuente", "Cumpleaños", "Otoño",
                "Invierno", "Triple Suerte", "Madre", "Padre", "Graduación",
                "Aniversario", "Mega Suerte", "Junio", "Julio", "Súper Suerte",
                "Agosto", "Septiembre", "Octubre", "Final de Año"
            };

            // Porcentajes de descuento
            porcentajesDescuento = new double[]
            {
                10, 15, 20, 25, 12, 18, 30, 22, 25, 16,
                20, 33, 15, 18, 35, 40, 55, 12, 14, 77,
                16, 18, 20, 99
            };
        }

        
        // Implementa búsqueda binaria para validar un código de descuento
        // el parametro name="codigoBuscado" es el código de descuento a validar
        // Retorna el indice del código si es válido, -1 si no existe
        public int BusquedaBinariacodigo(int codigoBuscado)
        {
            int inicio = 0;
            int fin = codigosDescuento.Length - 1;
            int comparaciones = 0;

            Console.WriteLine("\n--- VALIDACIÓN CON BÚSQUEDA BINARIA ---");

            while (inicio <= fin)
            {
                comparaciones++;
                int medio = inicio + (fin - inicio) / 2;

                Console.WriteLine($"Iteración {comparaciones}:");
                Console.WriteLine($"  Rango: [{inicio}, {fin}] - Posición media: {medio}");
                Console.WriteLine($"  Comparando código {codigoBuscado} con códigos[{medio}] = {codigosDescuento[medio]}");

                if (codigosDescuento[medio] == codigoBuscado)
                {
                    Console.WriteLine($"  ✓ ¡Código válido encontrado en {comparaciones} comparaciones!");
                    MostrarEstadisticasValidacion(comparaciones);
                    return medio;
                }
                else if (codigoBuscado < codigosDescuento[medio])
                {
                    Console.WriteLine($"   Buscar en rango inferior");
                    fin = medio - 1;
                }
                else
                {
                    Console.WriteLine($"   Buscar en rango superior");
                    inicio = medio + 1;
                }
            }

            Console.WriteLine($"   Código inválido - No encontrado después de {comparaciones} comparaciones");
            MostrarEstadisticasValidacion(comparaciones);
            return -1;
        }

        
        // Verifica si un código de descuento es válido
        // Retorna true si es válido, false si no
        public bool EsCodigoValido(int codigo)
        {
            return BusquedaBinariacodigo(codigo) != -1;
        }

        
        // Muestra todos los códigos de descuento disponibles
        public void MostrarCodigosDisponibles()
        {
            Console.WriteLine("Códigos de Descuento Disponibles:");
            Console.WriteLine("==================================");
            for (int i = 0; i < codigosDescuento.Length; i++)
            {
                Console.WriteLine($"{i + 1:D2}. Código: {codigosDescuento[i]} - {tiposDescuento[i]} ({porcentajesDescuento[i]}% OFF)");
            }
            Console.WriteLine();
        }

        
        // Obtiene información detallada de un código válido
        // El parametro name="indice" seria el indice del código en el arreglo
        // Retorna la información completa del descuento
        public string ObtenerInfoDescuento(int indice)
        {
            if (indice >= 0 && indice < codigosDescuento.Length)
            {
                return $"Código: {codigosDescuento[indice]} | Tipo: {tiposDescuento[indice]} | Descuento: {porcentajesDescuento[indice]}%";
            }
            return "Información no disponible";
        }

        
        // Muestra estadísticas de la validación realizada
        // El parametro name="comparaciones" es el número de comparaciones realizadas
        private void MostrarEstadisticasValidacion(int comparaciones)
        {
            Console.WriteLine("\n--- ESTADÍSTICAS DE VALIDACIÓN ---");
            Console.WriteLine($"Total de códigos en sistema: {codigosDescuento.Length}");
            Console.WriteLine($"Comparaciones realizadas: {comparaciones}");
            Console.WriteLine($"Máximo de comparaciones posibles: {(int)Math.Ceiling(Math.Log2(codigosDescuento.Length))}");

            double eficiencia = ((double)comparaciones / (int)Math.Ceiling(Math.Log2(codigosDescuento.Length))) * 100;
            Console.WriteLine($"Eficiencia: {eficiencia:F1}% del máximo teórico");
        }

        
        // Sugiere códigos similares al ingresado
        // El parametro name="codigoIngresado"> es un código que no fue encontrado
        public void SugerirCodigosSimilares(int codigoIngresado)
        {
            Console.WriteLine("\n Códigos disponibles cercanos al ingresado:");

            int sugerenciasEncontradas = 0;
            for (int i = 0; i < codigosDescuento.Length && sugerenciasEncontradas < 3; i++)
            {
                int diferencia = Math.Abs(codigosDescuento[i] - codigoIngresado);
                if (diferencia <= 500 && diferencia > 0)
                {
                    Console.WriteLine($"   • {codigosDescuento[i]} - {tiposDescuento[i]} ({porcentajesDescuento[i]}% OFF)");
                    sugerenciasEncontradas++;
                }
            }

            if (sugerenciasEncontradas == 0)
            {
                Console.WriteLine("   No hay códigos similares disponibles.");
                Console.WriteLine("   Revise la lista completa de códigos disponibles.");
            }
        }

        
        // Ejecuta el ejercicio con interacción del usuario
        public void EjecutarEjercicio()
        {
            MostrarCodigosDisponibles();

            while (true)
            {
                Console.Write("Ingrese el código de descuento a validar (o 'salir' para terminar): ");
                string entrada = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(entrada) || entrada.ToLower() == "salir")
                {
                    break;
                }

                if (int.TryParse(entrada, out int codigoBuscado))
                {
                    if (codigoBuscado < 0)
                    {
                        Console.WriteLine("  El código debe ser un número positivo");
                        continue;
                    }

                    Console.WriteLine($"\n--- VALIDANDO CÓDIGO: {codigoBuscado} ---");

                    // Realizar búsqueda binaria
                    int indice = BusquedaBinariacodigo(codigoBuscado);

                    Console.WriteLine("\n--- RESULTADO DE VALIDACIÓN ---");
                    if (indice != -1)
                    {
                        Console.WriteLine($" CÓDIGO VÁLIDO");
                        Console.WriteLine($" {ObtenerInfoDescuento(indice)}");
                        Console.WriteLine($" Posición en sistema: #{indice + 1}");

                        // Simular aplicación del descuento
                        double precioEjemplo = 100.0;
                        double descuento = precioEjemplo * (porcentajesDescuento[indice] / 100);
                        double precioFinal = precioEjemplo - descuento;

                        Console.WriteLine($"\n Ejemplo de aplicación:");
                        Console.WriteLine($"   Precio original: ${precioEjemplo:F2}");
                        Console.WriteLine($"   Descuento ({porcentajesDescuento[indice]}%): -${descuento:F2}");
                        Console.WriteLine($"   Precio final: ${precioFinal:F2}");
                    }
                    else
                    {
                        Console.WriteLine($" CÓDIGO INVÁLIDO");
                        Console.WriteLine($"  El código {codigoBuscado} no existe en nuestro sistema");

                        // Sugerir códigos similares
                        SugerirCodigosSimilares(codigoBuscado);
                    }
                }
                else
                {
                    Console.WriteLine("  Por favor ingrese un código numérico válido.");
                }

                Console.WriteLine("\n" + new string('=', 60) + "\n");
            }
        }
    }
}
