using System;

namespace EstructurasDatos
{
    class Nodo
    {
        public int Valor;
        public Nodo? Izquierdo;
        public Nodo? Derecho;

        public Nodo(int valor)
        {
            Valor = valor;
            Izquierdo = null;
            Derecho = null;
        }
    }

    class ArbolBinarioBusqueda
    {
        private Nodo? raiz;

        public void Insertar(int valor)
        {
            raiz = InsertarRecursivo(raiz, valor);
        }

        private Nodo InsertarRecursivo(Nodo? actual, int valor)
        {
            if (actual == null)
            {
                Console.WriteLine($"Valor {valor} insertado correctamente.");
                return new Nodo(valor);
            }

            if (valor < actual.Valor)
            {
                actual.Izquierdo = InsertarRecursivo(actual.Izquierdo, valor);
            }
            else if (valor > actual.Valor)
            {
                actual.Derecho = InsertarRecursivo(actual.Derecho, valor);
            }
            else
            {
                Console.WriteLine($"El valor {valor} ya existe en el árbol (no se permiten duplicados).");
            }

            return actual;
        }

        public bool Buscar(int valor)
        {
            return BuscarRecursivo(raiz, valor);
        }

        private bool BuscarRecursivo(Nodo? actual, int valor)
        {
            if (actual == null) return false;
            if (valor == actual.Valor) return true;
            return valor < actual.Valor
                ? BuscarRecursivo(actual.Izquierdo, valor)
                : BuscarRecursivo(actual.Derecho, valor);
        }

        public void RecorrerPreorden()
        {
            if (raiz == null)
            {
                Console.WriteLine("El árbol está vacío.");
                return;
            }
            Console.Write("Preorden: ");
            PreordenRecursivo(raiz);
            Console.WriteLine();
        }

        private void PreordenRecursivo(Nodo? actual)
        {
            if (actual == null) return;
            Console.Write($"{actual.Valor} ");
            PreordenRecursivo(actual.Izquierdo);
            PreordenRecursivo(actual.Derecho);
        }

        public void RecorrerInorden()
        {
            if (raiz == null)
            {
                Console.WriteLine("El árbol está vacío.");
                return;
            }
            Console.Write("Inorden: ");
            InordenRecursivo(raiz);
            Console.WriteLine();
        }

        private void InordenRecursivo(Nodo? actual)
        {
            if (actual == null) return;
            InordenRecursivo(actual.Izquierdo);
            Console.Write($"{actual.Valor} ");
            InordenRecursivo(actual.Derecho);
        }

        public void RecorrerPostorden()
        {
            if (raiz == null)
            {
                Console.WriteLine("El árbol está vacío.");
                return;
            }
            Console.Write("Postorden: ");
            PostordenRecursivo(raiz);
            Console.WriteLine();
        }

        private void PostordenRecursivo(Nodo? actual)
        {
            if (actual == null) return;
            PostordenRecursivo(actual.Izquierdo);
            PostordenRecursivo(actual.Derecho);
            Console.Write($"{actual.Valor} ");
        }

        public int ContarNodos()
        {
            return ContarNodosRecursivo(raiz);
        }

        private int ContarNodosRecursivo(Nodo? actual)
        {
            if (actual == null) return 0;
            return 1 + ContarNodosRecursivo(actual.Izquierdo) + ContarNodosRecursivo(actual.Derecho);
        }
    }

    class Program
    {
        static void Main()
        {
            ArbolBinarioBusqueda arbol = new ArbolBinarioBusqueda();
            int opcion;

            do
            {
                Console.WriteLine("\n=== MENÚ ÁRBOL BINARIO DE BÚSQUEDA ===");
                Console.WriteLine("1. Insertar número entero");
                Console.WriteLine("2. Buscar un valor");
                Console.WriteLine("3. Mostrar recorridos (Preorden, Inorden, Postorden)");
                Console.WriteLine("4. Contar y mostrar total de nodos");
                Console.WriteLine("5. Salir");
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
                        Console.Write("Ingresa el número entero a insertar: ");
                        if (int.TryParse(Console.ReadLine(), out int valorInsertar))
                        {
                            arbol.Insertar(valorInsertar);
                        }
                        else
                        {
                            Console.WriteLine("Número inválido.");
                        }
                        break;

                    case 2:
                        Console.Write("Ingresa el valor a buscar: ");
                        if (int.TryParse(Console.ReadLine(), out int valorBuscar))
                        {
                            Console.WriteLine(arbol.Buscar(valorBuscar)
                                ? $"El valor {valorBuscar} SÍ existe en el árbol."
                                : $"El valor {valorBuscar} NO existe en el árbol.");
                        }
                        else
                        {
                            Console.WriteLine("Número inválido.");
                        }
                        break;

                    case 3:
                        arbol.RecorrerPreorden();
                        arbol.RecorrerInorden();
                        arbol.RecorrerPostorden();
                        break;

                    case 4:
                        Console.WriteLine($"Total de nodos en el árbol: {arbol.ContarNodos()}");
                        break;

                    case 5:
                        Console.WriteLine("Saliendo del programa...");
                        break;

                    default:
                        Console.WriteLine("Opción no válida. Intenta de nuevo.");
                        break;
                }
            } while (opcion != 5);
        }
    }
}
