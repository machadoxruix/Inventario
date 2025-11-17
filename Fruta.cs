using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventario
{
        public class Fruta
        {
            public string Nombre { get; set; }
            public int Cantidad { get; set; }
            public double Precio { get; set; }

            public Fruta() { }

            public Fruta(string nombre, int cantidad, double precio)
            {
                Nombre = nombre;
                Cantidad = cantidad;
                Precio = precio;
            }

            public double ValorTotal()
            {
                return Cantidad * Precio;
            }
        }
}


