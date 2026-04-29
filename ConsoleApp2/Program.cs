using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            {
                // Etapa 1: Listas unidimensionales

                int[] arreglo = new int[10] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

                Console.WriteLine("Arreglo inicial:");

                for (int k = 0; k < arreglo.Length; k++)
                {
                    int elemento = arreglo[k];
                    Console.Write(elemento + " ");
                }

                Console.WriteLine("\n");

                Console.Write("Ingrese un nuevo valor para la posición 3: ");

                int nuevoValor = int.Parse(Console.ReadLine());

                arreglo[2] = nuevoValor;



                Console.WriteLine("Arreglo después de modificar el tercer elemento:");

                for (int k = 0; k < arreglo.Length; k++)
                {
                    int elemento = arreglo[k];
                    Console.Write(elemento + " ");
                }

                Console.WriteLine();

                Console.Write("Ingrese un número para buscar en el arreglo: ");

                int buscar = int.Parse(Console.ReadLine());

                bool existe = Array.Exists(arreglo, e => e == buscar);

                Console.WriteLine(existe ? "El número " + buscar + " existe en el arreglo." : "El número " + buscar + " NO existe en el arreglo.");


                // Etapa 2: Matriz bidimensional

                int[,] matriz = new int[3, 3];
                Console.WriteLine("\nIngrese valores para la matriz 3x3:");

                for (int i = 0; i < 3; i++)
                {
                    for (int j = 0; j < 3; j++)
                    {
                        Console.Write("Elemento" + "[" + i + "][" + j + "]: ");
                        matriz[i, j] = int.Parse(Console.ReadLine());
                    }
                }

                Console.WriteLine("\nMatriz ingresada:");

                for (int i = 0; i < 3; i++)
                {
                    for (int j = 0; j < 3; j++)
                    {
                        Console.Write(matriz[i, j] + "\t");
                    }

                    Console.WriteLine();
                }

                int sumaTotal = 0;

                for (int i = 0; i < matriz.GetLength(0); i++)
                {
                    for (int j = 0; j < matriz.GetLength(1); j++)
                    {
                        sumaTotal += matriz[i, j];
                    }
                }
                Console.WriteLine("Suma total de elementos: " + sumaTotal);


                // Etapa 3: Menú de operaciones sobre lista dinámica

                List<int> listaDinamica = new List<int>();
                int opcion;
                do
                {
                    Console.WriteLine("\n--- MENÚ ---");

                    Console.WriteLine("1. Insertar elemento al final");

                    Console.WriteLine("2. Eliminar elemento por posición");

                    Console.WriteLine("3. Buscar valor y mostrar posición");

                    Console.WriteLine("4. Mostrar lista actualizada");

                    Console.WriteLine("5. Salir");

                    Console.Write("Seleccione una opción: ");

                    opcion = int.Parse(Console.ReadLine());

                    switch (opcion)
                    {
                        case 1:
                            Console.Write("Ingrese el valor a insertar: ");
                            int valor = int.Parse(Console.ReadLine());
                            listaDinamica.Add(valor);
                            break;
                        case 2:
                            Console.Write("Ingrese la posición a eliminar: ");
                            int pos = int.Parse(Console.ReadLine());
                            if (pos >= 0 && pos < listaDinamica.Count)
                                listaDinamica.RemoveAt(pos);
                            else
                                Console.WriteLine("Posición inválida.");
                            break;
                        case 3:
                            Console.Write("Ingrese el valor a buscar: ");
                            int valBuscar = int.Parse(Console.ReadLine());
                            int index = listaDinamica.IndexOf(valBuscar);
                            if (index != -1)
                                Console.WriteLine("El valor está en la posición: " + index);
                            else
                                Console.WriteLine("El valor no se encuentra en la lista.");
                            break;
                        case 4:
                            Console.WriteLine("Lista actualizada: " + string.Join(", ", listaDinamica));
                            break;
                    }
                } while (opcion != 5);


                // Etapa 4: Algoritmos de ordenamiento

                int[] listaDesordenada = { 64, 25, 12, 22, 11 };
                Console.WriteLine("\nLista original: " + string.Join(", ", listaDesordenada));
                int[] listaBurbuja = (int[])listaDesordenada.Clone(); // Burbuja
                Burbuja(listaBurbuja);
                Console.WriteLine("Lista ordenada con Burbuja: " + string.Join(", ", listaBurbuja));
                int[] listaSeleccion = (int[])listaDesordenada.Clone();// Selección
                Seleccion(listaSeleccion);
                Console.WriteLine("Lista ordenada con Selección: " + string.Join(", ", listaSeleccion));
            }
        }
        static void Burbuja(int[] arr)        //Burbuja
        {
            int n = arr.Length;
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (arr[j] > arr[j + 1])
                    {
                        int temp = arr[j];
                        arr[j] = arr[j + 1];
                        arr[j + 1] = temp;
                    }
                }
            }
        }
        static void Seleccion(int[] arr)        //Selección
        {
            int n = arr.Length;
            for (int i = 0; i < n - 1; i++)
            {
                int minIdx = i;
                for (int j = i + 1; j < n; j++)
                {
                    if (arr[j] < arr[minIdx])
                        minIdx = j;
                }
                int temp = arr[minIdx];
                arr[minIdx] = arr[i];
                arr[i] = temp;
            }
        }
    }
}
