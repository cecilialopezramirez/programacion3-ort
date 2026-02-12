using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocio.Dominio
{
    public class Linea
    {
        public int Id { get; set; }
        public Articulo Articulo { get; set; }
        public int CantidadUnidades { get; set; }
        public double PrecioArticulo { get; set; } = 0;

        public Linea() { }

        public Linea(Articulo articulo, int cantidadUnidades) {
            Articulo = articulo;
            CantidadUnidades = cantidadUnidades;
            PrecioArticulo = articulo.Precio;
        }

        public double PrecioTotalLinea() { 
            
            return PrecioArticulo * CantidadUnidades;
        }
    }
}
