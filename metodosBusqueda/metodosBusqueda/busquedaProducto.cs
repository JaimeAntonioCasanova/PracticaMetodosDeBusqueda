using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace metodosBusqueda
{
    public class busquedaProducto
    {
        private string[] agotados;

        public busquedaProducto()
        {
            // Lista de productos actualmente agotados
            agotados = new string[]
            {
                "iPhone 15 Pro Max",
                "Samsung Galaxy S24 Ultra",
                "PlayStation 5",
                "Nintendo Switch OLED",
                "MacBook Pro M3",
                "AirPods Pro 2",
                "Xbox Series X",
                "iPad Air 5ta Gen",
                "Apple Watch Series 9",
                "Surface Laptop Studio",
                "Google Pixel 8 Pro",
                "Steam Deck OLED"
            };
        }

        
        // Busca un producto en la lista de agotados usando búsqueda secuencial
        // Retorna la posición del producto si está agotado, -1 si está disponible
        public int BuscarProductoAgotado(string productoBuscado)
        {
            for (int i = 0; i < agotados.Length; i++)
            {
                if (string.Equals(agotados[i], productoBuscado, StringComparison.OrdinalIgnoreCase))
                {
                    return i; // Producto encontrado en la lista de agotados
                }
            }
            return -1; // Producto no está en la lista de agotados (disponible)
        }

       
        // Verifica si un producto está agotado        
        // el parametro name="productoBuscado" es el nombre del producto a verificar
        // Retorna true si está agotado, false si está disponible
        public bool EstaAgotado(string productoBuscado)
        {
            return BuscarProductoAgotado(productoBuscado) != -1;
        }

        
        // Muestra la lista completa de productos agotados
        public void MostrarProductosAgotados()
        {
            Console.WriteLine("Productos Actualmente AGOTADOS:");
            Console.WriteLine("================================");
            for (int i = 0; i < agotados.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {agotados[i]}");
            }
            Console.WriteLine();
        }

        
        // Ejecuta el ejercicio con interacción del usuario
        public void EjecutarEjercicio()
        {
            MostrarProductosAgotados();

            while (true)
            {
                //toma el input del usuario y lo valida
                Console.Write("Ingrese el nombre del producto a consultar (o 'salir' para terminar): ");
                string productoBuscado = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(productoBuscado) ||
                    productoBuscado.ToLower() == "salir")
                {
                    break;
                }

                // Realizar búsqueda
                int posicion = BuscarProductoAgotado(productoBuscado);

                Console.WriteLine("\n--- ESTADO DEL PRODUCTO ---");

                if (posicion != -1)
                {
                    Console.WriteLine($" AGOTADO: {agotados[posicion]}");
                    Console.WriteLine($" Posición en lista de agotados: {posicion + 1}");
                    Console.WriteLine($" Índice del arreglo: {posicion}");
                    Console.WriteLine("  Estado: NO DISPONIBLE para compra");
                }
                else
                {
                    Console.WriteLine($" DISPONIBLE: {productoBuscado}");
                    Console.WriteLine("  Estado: Producto disponible para compra");
                }

                // Mostrar información adicional
                Console.WriteLine($"\n--- INFORMACIÓN DE BÚSQUEDA ---");
                Console.WriteLine($"Total de productos agotados: {agotados.Length}");
                Console.WriteLine($"Comparaciones realizadas: {(posicion != -1 ? posicion + 1 : agotados.Length)}");

                Console.WriteLine("\n" + new string('-', 50) + "\n");
            }
        }

        
        // Obtiene información detallada sobre un producto específico
        // Retorna un mensaje detallado sobre el estado del producto
        public string ObtenerMensajeDetallado(string productoBuscado)
        {
            int posicion = BuscarProductoAgotado(productoBuscado);

            if (posicion != -1)
            {
                return $"El producto '{agotados[posicion]}' está AGOTADO. " +
                       $"Se encuentra en la posición {posicion + 1} de nuestra lista de productos sin stock. " +
                       $"Por favor, consulte más tarde o considere productos alternativos.";
            }
            else
            {
                return $"¡Buenas noticias! El producto '{productoBuscado}' está DISPONIBLE para compra. " +
                       $"No se encuentra en nuestra lista de productos agotados.";
            }
        }
    }
}
