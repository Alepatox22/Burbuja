/*using System.Runtime.InteropServices.Marshalling;

int[] lista = { 3, 8, 5, 2, 1 };
int n =lista.Length;
for (int pasadas=1; pasadas <= n - 1; pasadas++)
{
    for (int actual = 0; actual <= n - 2; actual++)
    {
        if (lista[actual] > lista[actual + 1])
        {
            int tmp = lista[actual];
            lista[actual] = lista[actual + 1];
            lista[actual + 1] = tmp;
        }
    }
}
foreach(int ele in lista)
{
    Console.Write(ele + ", ");
}
Console.WriteLine();*/

using Burbuja;

namespace Burbuja
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Grafo grafo = new Grafo(9);

            grafo.AgregarArista(8, 7, 1);
            grafo.AgregarArista(3, 9, 2);
            grafo.AgregarArista(6, 7, 2);
            grafo.AgregarArista(1, 2, 4);
            grafo.AgregarArista(3, 6, 4);
            grafo.AgregarArista(7, 9, 6);
            grafo.AgregarArista(3, 4, 7);
            grafo.AgregarArista(8, 9, 7);
            grafo.AgregarArista(1, 8, 9);
            grafo.AgregarArista(2, 3, 9);
            grafo.AgregarArista(4, 5, 10);
            grafo.AgregarArista(2, 8, 11);
            grafo.AgregarArista(5, 6, 11);
            grafo.AgregarArista(4, 6, 15);

            Consola consola = new Consola(grafo);
            consola.Ejecutar();
        }
    }
}