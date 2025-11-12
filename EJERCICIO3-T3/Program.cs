using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BibliotecaT3;

namespace AplicacionT3
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== GESTIÓN DE ARREGLO ===");
            Console.WriteLine("Alumno: Marcelo Gatica Jhordy");
            Console.WriteLine("Fecha y hora de ejecución: " + DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss tt"));
            Console.Write("Ingrese la longitud del arreglo: ");
            int n = int.Parse(Console.ReadLine());

            // Crear objeto de la clase Arreglo
            Arreglo miArreglo = new Arreglo(n);

            // Generar y mostrar los elementos
            miArreglo.GenerarElementos();
            miArreglo.MostrarElementos();

            // Buscar un elemento ingresado por el usuario
            Console.Write("\nIngrese el valor a buscar: ");
            int valor = int.Parse(Console.ReadLine());

            List<int> posiciones = miArreglo.BuscarElemento(valor);

            if (posiciones.Count > 0)
            {
                Console.WriteLine($"\nEl valor {valor} se encontró en las siguientes posiciones:");
                foreach (int pos in posiciones)
                {
                    Console.WriteLine($"Índice: {pos}");
                }
            }
            else
            {
                Console.WriteLine($"\nEl valor {valor} no se encuentra en el arreglo.");
            }

            Console.WriteLine("\nPresione cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}
