using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Innovatec.Clases
{
    public class Conexion
    {
        public Edificio Destino { get; set; }
        public int Peso { get; set; }  // DISTANCIA

        public Conexion(Edificio destino, int peso)
        {
            Destino = destino;
            Peso = peso;
        }
    }
}
