using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComparacionBusquedaEstudiantes
{
    internal class Program
    {
        // Arreglo donde se almacenarán 100,000 estudiantes
        static Estudiante[] arregloEstudiantes = new Estudiante[100000];

        // Dictionary donde el ID será la clave y el estudiante será el valor
        static Dictionary<int, Estudiante> diccionarioEstudiantes = new Dictionary<int, Estudiante>();

        // Variable para saber si ya se generaron los datos
        static bool datosGenerados = false;

        static void Main(string[] args)
        {
            int opcion;

            // Ciclo que mantiene activo el menú hasta que el usuario elija salir
            do
            {
                Console.Clear();

                // Menú principal del sistema
                Console.WriteLine("======================================");
                Console.WriteLine(" SISTEMA DE BUSQUEDA DE ESTUDIANTES");
                Console.WriteLine("======================================");
                Console.WriteLine("1. Generar 100,000 estudiantes");
                Console.WriteLine("2. Buscar estudiante por ID");
                Console.WriteLine("3. Mostrar cantidad de estudiantes");
                Console.WriteLine("4. Salir");
                Console.Write("Seleccione una opcion: ");

                // Valida que la opción ingresada sea un número
                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    opcion = 0;
                }

                // Ejecuta la acción según la opción seleccionada
                switch (opcion)
                {
                    case 1:
                        GenerarEstudiantes();
                        break;

                    case 2:
                        BuscarEstudiante();
                        break;

                    case 3:
                        MostrarCantidad();
                        break;

                    case 4:
                        Console.WriteLine("Saliendo del programa...");
                        break;

                    default:
                        Console.WriteLine("Opcion no valida.");
                        break;
                }

                // Pausa antes de volver al menú
                if (opcion != 4)
                {
                    Console.WriteLine("\nPresione una tecla para continuar...");
                    Console.ReadKey();
                }

            } while (opcion != 4);
        }

        static void GenerarEstudiantes()
        {
            // Se reinician las estructuras para evitar datos repetidos
            arregloEstudiantes = new Estudiante[100000];
            diccionarioEstudiantes = new Dictionary<int, Estudiante>();

            // Datos base para generar nombres aleatorios
            string[] nombres = { "Carlos", "Maria", "Jose", "Ana", "Luis", "Pedro", "Sofia", "Lucia", "Mario", "Elena" };
            string[] apellidos = { "Perez", "Lopez", "Garcia", "Martinez", "Hernandez", "Castillo", "Ramirez", "Torres", "Gomez", "Diaz" };

            // Objeto Random para seleccionar nombres y apellidos al azar
            Random random = new Random();

            // Ciclo para generar 100,000 estudiantes
            for (int i = 0; i < 100000; i++)
            {
                // El ID inicia desde 1 hasta 100,000
                int id = i + 1;

                // Se forma un nombre completo aleatorio
                string nombreCompleto = nombres[random.Next(nombres.Length)] + " " +
                                        apellidos[random.Next(apellidos.Length)];

                // Se crea el objeto estudiante
                Estudiante estudiante = new Estudiante(id, nombreCompleto, "Ingenieria en Sistemas");

                // Se guarda el estudiante en el arreglo
                arregloEstudiantes[i] = estudiante;

                // Se guarda el estudiante en el Dictionary usando el ID como clave
                diccionarioEstudiantes.Add(id, estudiante);
            }

            // Se indica que los datos ya fueron generados
            datosGenerados = true;

            Console.WriteLine("\nSe generaron correctamente 100,000 estudiantes.");
            Console.WriteLine("Los datos fueron almacenados en Array y Dictionary.");
        }

        static void BuscarEstudiante()
        {
            // Verifica que primero se hayan generado los estudiantes
            if (datosGenerados == false)
            {
                Console.WriteLine("\nPrimero debe generar los estudiantes usando la opcion 1.");
                return;
            }

            // Solicita el ID a buscar
            Console.Write("\nIngrese el ID del estudiante a buscar: ");
            int idBuscar;

            // Valida que el ID ingresado sea numérico
            if (!int.TryParse(Console.ReadLine(), out idBuscar))
            {
                Console.WriteLine("ID invalido.");
                return;
            }

            // Stopwatch para medir el tiempo de búsqueda en el Array
            Stopwatch tiempoArray = new Stopwatch();

            // Inicia la medición del tiempo para el Array
            tiempoArray.Start();

            Estudiante resultadoArray = null;

            // Búsqueda secuencial en el arreglo
            for (int i = 0; i < arregloEstudiantes.Length; i++)
            {
                // Compara el ID de cada estudiante con el ID buscado
                if (arregloEstudiantes[i].Id == idBuscar)
                {
                    resultadoArray = arregloEstudiantes[i];
                    break;
                }
            }

            // Detiene la medición del tiempo del Array
            tiempoArray.Stop();

            // Stopwatch para medir el tiempo de búsqueda en Dictionary
            Stopwatch tiempoDictionary = new Stopwatch();

            // Inicia la medición del tiempo para Dictionary
            tiempoDictionary.Start();

            Estudiante resultadoDictionary = null;

            // Busca el ID dentro del Dictionary
            if (diccionarioEstudiantes.ContainsKey(idBuscar))
            {
                resultadoDictionary = diccionarioEstudiantes[idBuscar];
            }

            // Detiene la medición del tiempo del Dictionary
            tiempoDictionary.Stop();

            Console.WriteLine("\n========== RESULTADO DE BUSQUEDA ==========");

            // Muestra el resultado encontrado
            if (resultadoArray != null)
            {
                Console.WriteLine("Estudiante encontrado:");
                Console.WriteLine("ID: " + resultadoArray.Id);
                Console.WriteLine("Nombre: " + resultadoArray.Nombre);
                Console.WriteLine("Carrera: " + resultadoArray.Carrera);
            }
            else
            {
                Console.WriteLine("No se encontro ningun estudiante con ese ID.");
            }

            // Muestra la comparación de tiempos obtenidos
            Console.WriteLine("\n========== COMPARACION DE TIEMPOS ==========");
            Console.WriteLine("Tiempo usando Array:      " + tiempoArray.ElapsedTicks + " ticks");
            Console.WriteLine("Tiempo usando Dictionary: " + tiempoDictionary.ElapsedTicks + " ticks");

            Console.WriteLine("\nTiempo usando Array en milisegundos:      " + tiempoArray.Elapsed.TotalMilliseconds);
            Console.WriteLine("Tiempo usando Dictionary en milisegundos: " + tiempoDictionary.Elapsed.TotalMilliseconds);
        }

        static void MostrarCantidad()
        {
            // Verifica que existan datos generados
            if (datosGenerados == false)
            {
                Console.WriteLine("\nAun no se han generado estudiantes.");
                return;
            }

            // Muestra la cantidad de datos almacenados en cada estructura
            Console.WriteLine("\nCantidad en Array: " + arregloEstudiantes.Length);
            Console.WriteLine("Cantidad en Dictionary: " + diccionarioEstudiantes.Count);
        }
    }

    // Clase que representa a un estudiante
    class Estudiante
    {
        // ID único del estudiante
        public int Id { get; set; }

        // Nombre completo del estudiante
        public string Nombre { get; set; }

        // Carrera del estudiante
        public string Carrera { get; set; }

        // Constructor para inicializar los datos del estudiante
        public Estudiante(int id, string nombre, string carrera)
        {
            Id = id;
            Nombre = nombre;
            Carrera = carrera;
        }
    }
}