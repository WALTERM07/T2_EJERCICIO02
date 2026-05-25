using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Clases;

namespace T2_EJERCICIO02
{
    public class Program
    {
        static void Main(string[] args)
        {
            {
                Console.Clear();
                Console.WriteLine("=== VERIFICADOR DE PALÍNDROMOS (PILAS Y COLAS) ===");
                Console.WriteLine("1. Evaluar una Palabra");
                Console.WriteLine("2. Salir");
                Console.Write("\nIngrese una opción: ");
                string entrada = Console.ReadLine();
                if (entrada == "")
                {
                    Console.WriteLine("Error: No escribiste nada.");
                    Console.ReadKey();
                    return;
                }
                Pila pila = new Pila();
                Cola cola = new Cola();
                string palabraLimpia = entrada.ToLower().Replace(" ", "");
                for (int i = 0; i < palabraLimpia.Length; i++)
                {
                    string letra = palabraLimpia[i].ToString();

                    pila.Agregar(letra);
                    cola.insertar(letra);
                }
                bool esPalindromo = true;
                while (!pila.EstaVacia())
                {
                    string letraPila = pila.Quitar();
                    string letraCola = cola.Eliminar();

                    if (letraPila != letraCola)
                    {
                        esPalindromo = false;
                        break;
                    }
                }
                Console.WriteLine("\n-------------------------------");
                if (esPalindromo)
                {
                    Console.WriteLine($"La palabra '{entrada}' SI es un palíndromo.");
                }
                else
                {
                    Console.WriteLine($"La palabra '{entrada}' NO es un palíndromo.");
                }
                Console.WriteLine("-------------------------------");

                Console.WriteLine("Presione cualquier tecla para salir...");
                Console.ReadKey();
            }
        }
    }
}
