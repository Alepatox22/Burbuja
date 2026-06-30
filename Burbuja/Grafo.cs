using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Burbuja
{
    internal class Grafo
    {
        private int[,] matriz;

        public int CantidadVertices { get; }

        public Grafo(int vertices)
        {
            CantidadVertices = vertices;
            matriz = new int[vertices + 1, vertices + 1];
        }

        public void AgregarArista(int origen, int destino, int peso)
        {
            matriz[origen, destino] = peso;
            matriz[destino, origen] = peso;
        }

        public int ObtenerPeso(int origen, int destino)
        {
            return matriz[origen, destino];
        }
    }
}

