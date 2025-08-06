using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace metodosBusqueda
{
    public class busquedaExterna
    {
        private string[] cedulas;
        private string[] nombres;
        private string[] correos;
        private string[] telefonos;
        private DateTime[] fechasRegistro;
        private int totalClientes;
        private const int CLIENTES_POR_BLOQUE = 100; // Simular bloques de disco
        private int bloquesAccedidos;
        private int registrosLeidos;

        public busquedaExterna()
        {
            GenerarBaseDatosClientes();
        }

        
        // Genera una base de datos simulada con más de 1000 clientes
        private void GenerarBaseDatosClientes()
        {
            totalClientes = 1500; // Base de datos grande para simular búsqueda externa
            cedulas = new string[totalClientes];
            nombres = new string[totalClientes];
            correos = new string[totalClientes];
            telefonos = new string[totalClientes];
            fechasRegistro = new DateTime[totalClientes];

            // Nombres y apellidos para generar datos realistas
            string[] primerNombre = { "Ana", "Luis", "María", "Carlos", "Sofia", "Diego", "Valentina", "Andrés",
                                 "Isabella", "Santiago", "Camila", "Mateo", "Gabriela", "Sebastián", "Daniela",
                                 "Miguel", "Alejandra", "Fernando", "Catalina", "Ricardo", "Paulina", "Javier",
                                 "Mariana", "Roberto", "Carolina", "Manuel", "Alejandra", "Jorge", "Natalia" };

            string[] apellidos = { "García", "Rodríguez", "López", "Martínez", "Hernández", "Pérez", "Castro",
                              "Morales", "Ruiz", "Vargas", "Torres", "Flores", "Jiménez", "Mendoza", "Sánchez",
                              "Ramírez", "Cruz", "Ortiz", "Díaz", "Gutiérrez", "Muñoz", "Rojas", "Herrera",
                              "Medina", "Silva", "Ramos", "Castillo", "Delgado", "Vega", "Romero" };

            Random random = new Random(12345); // Semilla fija para resultados consistentes

            // Prefijos específicos solicitados para las cédulas
            string[] prefijosCedulas = { "001", "004", "402" };

            // Generar datos de clientes
            for (int i = 0; i < totalClientes; i++)
            {
                // Generar cédula dominicana válida (formato: XXX-NNNNNNN-N)
                string prefijo = prefijosCedulas[random.Next(prefijosCedulas.Length)];
                int numeroSecuencial = random.Next(1000000, 9999999); // 7 dígitos
                int digitoVerificador = CalcularDigitoVerificador(prefijo + numeroSecuencial.ToString());

                cedulas[i] = $"{prefijo}-{numeroSecuencial}-{digitoVerificador}";

                // Generar nombre completo
                string primer = primerNombre[random.Next(primerNombre.Length)];
                string apellido1 = apellidos[random.Next(apellidos.Length)];
                string apellido2 = apellidos[random.Next(apellidos.Length)];
                nombres[i] = $"{primer} {apellido1} {apellido2}";

                // Generar correo electrónico
                string dominio = random.Next(2) == 0 ? "gmail.com" : "hotmail.com";
                correos[i] = $"{primer.ToLower()}.{apellido1.ToLower()}{random.Next(1, 999)}@{dominio}";

                // Generar teléfono dominicano (formato: +1 809/829/849 XXX-XXXX)
                string[] codigosArea = { "809", "829", "849" };
                string codigoArea = codigosArea[random.Next(codigosArea.Length)];
                telefonos[i] = $"+1 {codigoArea} {random.Next(100, 999)}-{random.Next(1000, 9999)}";

                // Generar fecha de registro
                int año = random.Next(2010, 2025);
                int mes = random.Next(1, 13);
                int dia = random.Next(1, 29);
                fechasRegistro[i] = new DateTime(año, mes, dia).AddDays(random.Next(0, 365));
            }

            Console.WriteLine($" Base de datos generada: {totalClientes:N0} clientes registrados");
            Console.WriteLine($" Organizados en {(int)Math.Ceiling((double)totalClientes / CLIENTES_POR_BLOQUE)} bloques de disco simulados");
        }

        
        // Calcula el dígito verificador para una cédula dominicana
        // El parametro name="numeroSinDigito"> son los primeros 10 dígitos de la cédula (sin guiones)
        // Esto retorna el dígito verificador calculado
        private int CalcularDigitoVerificador(string numeroSinDigito)
        {
            // Algoritmo simplificado para simular el cálculo del dígito verificador
            // En la realidad, el algoritmo es más complejo y específico
            int suma = 0;
            int[] multiplicadores = { 1, 2, 1, 2, 1, 2, 1, 2, 1, 2 };

            for (int i = 0; i < numeroSinDigito.Length && i < 10; i++)
            {
                if (char.IsDigit(numeroSinDigito[i]))
                {
                    int digito = int.Parse(numeroSinDigito[i].ToString());
                    int producto = digito * multiplicadores[i];

                    // Si el producto es mayor a 9, sumar sus dígitos
                    if (producto > 9)
                    {
                        producto = (producto / 10) + (producto % 10);
                    }

                    suma += producto;
                }
            }

            // El dígito verificador es lo que falta para que la suma sea múltiplo de 10
            int digitoVerificador = (10 - (suma % 10)) % 10;
            return digitoVerificador;
        }

        
        // Simula la búsqueda externa de un cliente por cédula
        // El parametro name="cedulaBuscada" es el número de cédula a buscar
        // Retorna el indice del cliente si se encuentra, -1 si no existe
        public int BusquedaExternaSimulada(string cedulaBuscada)
        {
            bloquesAccedidos = 0;
            registrosLeidos = 0;

            Console.WriteLine("\n--- INICIANDO BÚSQUEDA EXTERNA SIMULADA ---");
            Console.WriteLine($" Buscando cédula: {cedulaBuscada}");
            Console.WriteLine($" Total de registros en disco: {totalClientes:N0}");
            Console.WriteLine($" Tamaño de bloque: {CLIENTES_POR_BLOQUE} registros\n");

            // Simular la búsqueda por bloques (como si fueran páginas de disco)
            for (int bloque = 0; bloque < Math.Ceiling((double)totalClientes / CLIENTES_POR_BLOQUE); bloque++)
            {
                bloquesAccedidos++;

                // Simular tiempo de acceso a disco
                Console.WriteLine($" Accediendo al bloque {bloque + 1}...");
                System.Threading.Thread.Sleep(50); // Simular latencia de disco

                int inicioBloque = bloque * CLIENTES_POR_BLOQUE;
                int finBloque = Math.Min(inicioBloque + CLIENTES_POR_BLOQUE, totalClientes);

                Console.WriteLine($"   Leyendo registros {inicioBloque + 1} - {finBloque}");

                // Buscar en el bloque actual
                for (int i = inicioBloque; i < finBloque; i++)
                {
                    registrosLeidos++;

                    // Mostrar progreso cada ciertos registros
                    if (registrosLeidos % 200 == 0)
                    {
                        Console.WriteLine($"    Progreso: {registrosLeidos:N0} registros procesados...");
                    }

                    if (string.Equals(cedulas[i], cedulaBuscada, StringComparison.OrdinalIgnoreCase))
                    {
                        Console.WriteLine($"    ¡Cliente encontrado en el registro {i + 1}!");
                        MostrarEstadisticasBusquedaExterna();
                        return i;
                    }
                }

                Console.WriteLine($"    No encontrado en este bloque");

                // Simular pequeña pausa entre bloques
                if (bloque < Math.Ceiling((double)totalClientes / CLIENTES_POR_BLOQUE) - 1)
                {
                    System.Threading.Thread.Sleep(25);
                }
            }

            Console.WriteLine($"\n Cliente no encontrado en toda la base de datos");
            MostrarEstadisticasBusquedaExterna();
            return -1;
        }

       
        // Muestra estadísticas detalladas de la búsqueda externa realizada
        private void MostrarEstadisticasBusquedaExterna()
        {
            Console.WriteLine("\n--- ESTADÍSTICAS DE BÚSQUEDA EXTERNA ---");
            Console.WriteLine($" Bloques de disco accedidos: {bloquesAccedidos}");
            Console.WriteLine($" Total de registros leídos: {registrosLeidos:N0}");
            Console.WriteLine($" Total de registros en base: {totalClientes:N0}");
            Console.WriteLine($" Porcentaje de datos explorados: {((double)registrosLeidos / totalClientes * 100):F1}%");
            Console.WriteLine($" Tiempo de E/S simulado: ~{bloquesAccedidos * 50 + (bloquesAccedidos - 1) * 25}ms");
        }

        
        // Muestra información completa de un cliente encontrado
        // El parametro name="indice" es el indice del cliente en el arreglo
        public void MostrarInformacionCliente(int indice)
        {
            if (indice >= 0 && indice < totalClientes)
            {
                Console.WriteLine("\n--- INFORMACIÓN COMPLETA DEL CLIENTE ---");
                Console.WriteLine($" Nombre: {nombres[indice]}");
                Console.WriteLine($" Cédula: {cedulas[indice]}");
                Console.WriteLine($" Correo: {correos[indice]}");
                Console.WriteLine($" Teléfono: {telefonos[indice]}");
                Console.WriteLine($" Fecha de registro: {fechasRegistro[indice]:dd/MM/yyyy}");
                Console.WriteLine($" ID interno: #{indice + 1}");

                // Calcular tiempo como cliente
                TimeSpan tiempoComoCliente = DateTime.Now - fechasRegistro[indice];
                Console.WriteLine($" Tiempo como cliente: {tiempoComoCliente.Days} días ({tiempoComoCliente.Days / 365.0:F1} años)");
            }
        }

        
        // Valida si una cédula tiene el formato correcto dominicano
        // El parametro name="cedula" es la cédula a validar
        // Retorna True si el formato es válido, False en caso contrario
        public bool ValidarFormatoCedula(string cedula)
        {
            if (string.IsNullOrWhiteSpace(cedula))
                return false;

            // Formato esperado: XXX-NNNNNNN-N (11 caracteres + 2 guiones = 13 caracteres)
            if (cedula.Length != 13)
                return false;

            string[] partes = cedula.Split('-');
            if (partes.Length != 3)
                return false;

            // Validar que la primera parte sean 3 dígitos
            if (partes[0].Length != 3 || !partes[0].All(char.IsDigit))
                return false;

            // Validar que la segunda parte sean 7 dígitos
            if (partes[1].Length != 7 || !partes[1].All(char.IsDigit))
                return false;

            // Validar que la tercera parte sea 1 dígito
            if (partes[2].Length != 1 || !partes[2].All(char.IsDigit))
                return false;

            return true;
        }

        
        // Ejecuta el ejercicio con interacción del usuario
        public void EjecutarEjercicio()
        {
            Console.WriteLine(" SIMULADOR DE BÚSQUEDA EXTERNA");
            Console.WriteLine("================================");
            Console.WriteLine($"Base de datos: {totalClientes:N0} clientes registrados");
            Console.WriteLine($"Organización: {CLIENTES_POR_BLOQUE} registros por bloque");
            Console.WriteLine($"Total de bloques: {(int)Math.Ceiling((double)totalClientes / CLIENTES_POR_BLOQUE)}");
            Console.WriteLine("Este ejercicio simula la búsqueda en una base de datos grande");
            Console.WriteLine("almacenada en disco, donde cada acceso tiene latencia de E/S.\n");

            while (true)
            {
                Console.Write("Ingrese el número de cédula a buscar (formato: XXX-NNNNNNN-N) o 'salir': ");
                string entrada = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(entrada) || entrada.ToLower() == "salir")
                {
                    break;
                }

                // Validar formato de cédula dominicana
                if (!ValidarFormatoCedula(entrada))
                {
                    Console.WriteLine("   Formato de cédula inválido.");
                    Console.WriteLine("   Formato esperado: XXX-NNNNNNN-N (13 caracteres)");
                    Console.WriteLine($"   Ejemplo válido: {cedulas[0]}");
                    Console.WriteLine($"   Su entrada: '{entrada}' ({entrada.Length} caracteres)");
                    continue;
                }

                Console.WriteLine($"\n--- BÚSQUEDA EXTERNA DE CLIENTE ---");
                DateTime inicioBusqueda = DateTime.Now;

                // Realizar búsqueda externa simulada
                int indice = BusquedaExternaSimulada(entrada);

                TimeSpan tiempoBusqueda = DateTime.Now - inicioBusqueda;

                Console.WriteLine("\n--- RESULTADO DE LA BÚSQUEDA ---");
                if (indice != -1)
                {
                    Console.WriteLine($" CLIENTE ENCONTRADO");
                    MostrarInformacionCliente(indice);
                }
                else
                {
                    Console.WriteLine($" CLIENTE NO REGISTRADO");
                    Console.WriteLine($"   La cédula '{entrada}' no existe en la base de datos");
                }

                Console.WriteLine($"\n  Tiempo total de búsqueda: {tiempoBusqueda.TotalMilliseconds:F0}ms");

                Console.WriteLine("\n" + new string('=', 70) + "\n");
            }
        }

        
        // Método auxiliar para obtener una cédula aleatoria válida para pruebas
        // Retorna una cédula válida de la base de datos
        public string ObtenerCedulaAleatoria()
        {
            Random random = new Random();
            int indiceAleatorio = random.Next(0, totalClientes);
            return cedulas[indiceAleatorio];
        }

        
        // Método para mostrar algunas cédulas de ejemplo
        public void MostrarCedulasEjemplo()
        {
            Console.WriteLine(" EJEMPLOS DE CÉDULAS VÁLIDAS PARA PRUEBAS:");
            Console.WriteLine("============================================");
            Random random = new Random();
            for (int i = 0; i < 5; i++)
            {
                int indiceAleatorio = random.Next(0, totalClientes);
                Console.WriteLine($"{i + 1}. {cedulas[indiceAleatorio]} - {nombres[indiceAleatorio]}");
            }
            Console.WriteLine();
        }
    }
}