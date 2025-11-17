using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Innovatec.Clases
{
    public class Edificio  
    {
        public string Nombre { get; set; }
        public List<Conexion> Conexiones { get; set; }

        public Edificio(string nombre)
        {
            Nombre = nombre;
            Conexiones = new List<Conexion>();
        }
    }
}
