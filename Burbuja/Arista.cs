using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Burbuja
{
    internal class Arista
    {
        public int Origen { get; }
        public int Destino { get; }
        public int Peso { get; }

        public Arista(int origen, int destino, int peso)
        {
            Origen = origen;
            Destino = destino;
            Peso = peso;
        }
    }
}
