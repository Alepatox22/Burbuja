using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Burbuja
{
    internal class Kruskal
    {
        private Grafo grafo;

        public Kruskal(Grafo grafo)
        {
            this.grafo = grafo;
        }

        public List<Arista> ObtenerMST()
        {
            List<Arista> aristas = new List<Arista>();

            for (int i = 1; i <= grafo.CantidadVertices; i++)
            {
                for (int j = i + 1; j <= grafo.CantidadVertices; j++)
                {
                    int peso = grafo.ObtenerPeso(i, j);

                    if (peso > 0)
                        aristas.Add(new Arista(i, j, peso));
                }
            }

            for (int i = 0; i < aristas.Count - 1; i++)
            {
                for (int j = 0; j < aristas.Count - i - 1; j++)
                {
                    if (aristas[j].Peso > aristas[j + 1].Peso)
                    {
                        Arista auxiliar = aristas[j];
                        aristas[j] = aristas[j + 1];
                        aristas[j + 1] = auxiliar;
                    }
                }
            }

            int[] padre = new int[grafo.CantidadVertices + 1];

            for (int i = 1; i <= grafo.CantidadVertices; i++)
            {
                padre[i] = i;
            }

            List<Arista> mst = new List<Arista>();

            foreach (Arista arista in aristas)
            {
                int raizOrigen = Buscar(padre, arista.Origen);
                int raizDestino = Buscar(padre, arista.Destino);

                if (raizOrigen != raizDestino)
                {
                    mst.Add(arista);
                    padre[raizOrigen] = raizDestino;
                }
            }

            return mst;
        }

        private int Buscar(int[] padre, int vertice)
        {
            while (padre[vertice] != vertice)
                vertice = padre[vertice];

            return vertice;
        }
    }
}
