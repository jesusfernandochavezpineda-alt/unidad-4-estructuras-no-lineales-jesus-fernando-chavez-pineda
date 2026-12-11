using System;
using System.Collections.Generic;

namespace GrafosApp
{
    class GrafoNoDirigido
    {
        private readonly Dictionary<string, List<string>> adyacencia = new Dictionary<string, List<string>>();

        public void AgregarVertice(string vertice)
        {
            if (string.IsNullOrWhiteSpace(vertice))
            {
                Console.WriteLine("El nombre del vértice no puede estar vacío.");
                return;
            }

            vertice = vertice.Trim().ToUpper();

            if (!adyacencia.ContainsKey(vertice))
            {
                adyacencia[vertice] = new List<string>();
                Console.WriteLine($"Vértice '{vertice}' agregado.");
            }
            else
            {
                Console.WriteLine($"El vértice '{vertice}' ya existe.");
            }
        }

        public void AgregarArista(string origen, string destino)
        {
            if (string.IsNullOrWhiteSpace(origen) || string.IsNullOrWhiteSpace(destino))
            {
                Console.WriteLine("Origen y destino son obligatorios.");
                return;
            }

            origen = origen.Trim().ToUpper();
            destino = destino.Trim().ToUpper();

            if (!adyacencia.ContainsKey(origen))
                adyacencia[origen] = new List<string>();
            if (!adyacencia.ContainsKey(destino))
                adyacencia[destino] = new List<string>();

            if (!adyacencia[origen].Contains(destino))
                adyacencia[origen].Add(destino);

            if (!adyacencia[destino].Contains(origen))
                adyacencia[destino].Add(origen);

            Console.WriteLine($"Arista agregada entre '{origen}' y '{destino}'.");
        }

        public void MostrarVecinos(string vertice)
        {
            if (string.IsNullOrWhiteSpace(vertice))
            {
                Console.WriteLine("Ingresa un vértice válido.");
                return;
            }

            vertice = vertice.Trim().ToUpper();

            if (!adyacencia.ContainsKey(vertice))
            {
                Console.WriteLine($"El vértice '{vertice}' no existe en el grafo.");
                return;
            }

            if (adyacencia[vertice].Count == 0)
            {
                Console.WriteLine($"El vértice '{vertice}' no tiene vecinos.");
            }
            else
            {
                Console.WriteLine($"Vecinos de '{vertice}': {string.Join(", ", adyacencia[vertice])}");
            }
        }

        public void DFS(string inicio)
        {
            if (string.IsNullOrWhiteSpace(inicio))
            {
                Console.WriteLine("Ingresa un vértice inicial válido.");
                return;
            }

            inicio = inicio.Trim().ToUpper();

            if (!adyacencia.ContainsKey(inicio))
            {
                Console.WriteLine($"El vértice '{inicio}' no existe en el grafo.");
                return;
            }

            HashSet<string> visitados = new HashSet<string>();
            Console.Write($"DFS desde '{inicio}': ");
            DFSRecursivo(inicio, visitados);
            Console.WriteLine();
        }

        private void DFSRecursivo(string actual, HashSet<string> visitados)
        {
            visitados.Add(actual);
            Console.Write($"{actual} ");

            foreach (string vecino in adyacencia[actual])
            {
                if (!visitados.Contains(vecino))
                {
                    DFSRecursivo(vecino, visitados);
                }
            }
        }

        public void BFS(string inicio)
        {
            if (string.IsNullOrWhiteSpace(inicio))
            {
                Console.WriteLine("Ingresa un vértice inicial válido.");
                return;
            }

            inicio = inicio.Trim().ToUpper();

            if (!adyacencia.ContainsKey(inicio))
            {
                Console.WriteLine($"El vértice '{inicio}' no existe en el grafo.");
                return;
            }

            HashSet<string> visitados = new HashSet<string>();
            Queue<string> cola = new Queue<string>();

            visitados.Add(inicio);
            cola.Enqueue(inicio);

            Console.Write($"BFS desde '{inicio}': ");
            while (cola.Count > 0)
            {
                string actual = cola.Dequeue();
                Console.Write($"{actual} ");

                foreach (string vecino in adyacencia[actual])
                {
                    if (!visitados.Contains(vecino))
                    {
                        visitados.Add(vecino);
                        cola.Enqueue(vecino);
                    }
                }
            }
            Console.WriteLine();
        }
    }

    class Program
    {
        static void Main()
        {
            GrafoNoDirigido grafo = new GrafoNoDirigido();
            int opcion;

            do
            {
                Console.WriteLine("\n=== MENÚ GRAFO NO DIRIGIDO ===");
                Console.WriteLine("1. Agregar vértice");
                Console.WriteLine("2. Agregar arista");
                Console.WriteLine("3. Mostrar vecinos de un vértice");
                Console.WriteLine("4. Recorrido en profundidad (DFS)");
                Console.WriteLine("5. Recorrido en anchura (BFS)");
                Console.WriteLine("6. Salir");
                Console.Write("Elige una opción: ");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.WriteLine("Entrada inválida. Ingresa un número.");
                    continue;
                }

                Console.WriteLine();

                switch (opcion)
                {
                    case 1:
                        Console.Write("Nombre del vértice: ");
                        grafo.AgregarVertice(Console.ReadLine() ?? "");
                        break;

                    case 2:
                        Console.Write("Vértice origen: ");
                        string origen = Console.ReadLine() ?? "";
                        Console.Write("Vértice destino: ");
                        string destino = Console.ReadLine() ?? "";
                        grafo.AgregarArista(origen, destino);
                        break;

                    case 3:
                        Console.Write("Vértice a consultar: ");
                        grafo.MostrarVecinos(Console.ReadLine() ?? "");
                        break;

                    case 4:
                        Console.Write("Vértice inicial para DFS: ");
                        grafo.DFS(Console.ReadLine() ?? "");
                        break;

                    case 5:
                        Console.Write("Vértice inicial para BFS: ");
                        grafo.BFS(Console.ReadLine() ?? "");
                        break;

                    case 6:
                        Console.WriteLine("Saliendo del programa...");
                        break;

                    default:
                        Console.WriteLine("Opción no válida. Intenta de nuevo.");
                        break;
                }
            } while (opcion != 6);
        }
    }
}
