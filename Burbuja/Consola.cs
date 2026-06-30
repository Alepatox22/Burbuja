using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Burbuja
{
    internal class Consola
    {
        private Grafo grafo;

        public Consola(Grafo grafo)
        {
            this.grafo = grafo;
        }

        public void Ejecutar()
        {
            Kruskal kruskal = new Kruskal(grafo);

            List<Arista> mst = kruskal.ObtenerMST();

            int pesoTotal = 0;

            Console.WriteLine("Aristas del Árbol de Expansión Mínima");

            foreach (Arista arista in mst)
            {
                Console.WriteLine($"{arista.Origen} - {arista.Destino}   Peso: {arista.Peso}");
                pesoTotal += arista.Peso;
            }

            Console.WriteLine();
            Console.WriteLine("Peso total: " + pesoTotal);
        }
    }
}
