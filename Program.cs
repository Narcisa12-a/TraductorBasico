using System;
using System.Collections.Generic;
namespace TraductorBasico
{
    class Program
    {
        static void Main(string[] args)
        {
            //Diccionario base con palabras personalizadas
            Dictionary<string, string> diccionario = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                {"divertido", "fun"},
                {"facil", "easy"},
                {"deporte", "sport"},
                {"arriba", "up"},
                {"alas", "wings"},
                {"volar", "fly"},
                {"mundo", "word"},
                {"cruel", "cruel"},
                {"pero", "but"},
                {"hermoso", "beautiful"},
                {"proximo", "next"},
                {"rey", "king"},
                {"madruga", "early"},
                {"dinero", "money"},
                {"palabra", "word"},
                {"camino", "way"},
                {"magia", "magic"},
                {"nunca", "never"}
            };
            int opcion;
            do
            {
                Console.WriteLine("\n==================== MENÚ ====================");
                Console.WriteLine("1. Traducir una frase");
                Console.WriteLine("2. Agregar palabras al diccionario");
                Console.WriteLine("0. Salir");
                Console.Write("Seleccione una opción:");
                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.WriteLine("Opción Inválida, intente de nuevo.");
                    continue;
                }
                switch (opcion)
                {
                    case 1:
                        Console.Write("\nIngrese la frase en español: ");
                        string frase = Console.ReadLine();
                        string[] palabras = frase.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                        Console.WriteLine("\nTraducción: ");
                        foreach (string palabra in palabras)
                        {
                            string limpia = palabra.Trim('.', ',', ';', '!', '?').ToLower();
                            if
                            (diccionario.ContainsKey(limpia))
                                Console.Write(diccionario[limpia] + " ");
                            else
                                Console.Write(palabra + " ");
                        }
                        Console.WriteLine();
                        break;
                    case 2:
                        Console.Write("\ningrese la palabra en español: ");
                        string esp = Console.ReadLine().Trim().ToLower();
                        Console.Write("Ingrese la traducción en inglés: ");
                        string eng = Console.ReadLine().Trim().ToLower();
                        if (!diccionario.ContainsKey(esp))
                        {
                            diccionario.Add(esp, eng);
                            Console.WriteLine($"Palabra '{esp}' agregada al diccionario.");
                        }
                        else
                        {
                            Console.WriteLine($"La palabra '{esp}' ya existe en el diccionario.");
                        }
                        break;
                    case 0:
                        Console.WriteLine("Saliendo del traductor...");
                        break;
                    default:
                        Console.Write("Opción inválida.");
                        break;
                }
            } while (opcion != 0);
        }
    }
}