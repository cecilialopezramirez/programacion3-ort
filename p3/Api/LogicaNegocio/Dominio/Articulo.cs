using LogicaNegocio.ExprecionesPropias;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace LogicaNegocio.Dominio
{
    public class Articulo
    {
        public int Id { get; set; }
        public String Nombre { get; set; }
        public String Descripcion { get; set; }
        public long Codigo { get; set; }
        public double Precio { get; set; }
        public int Stock {  get; set; }

        public Articulo() { }

        public Articulo(string nombre, string descripcion, long codigo, double precio, int stock)
        {
            Nombre = nombre;
            Descripcion = descripcion;
            Codigo = codigo;
            Precio = precio;
            Stock = stock;
        }

        public virtual void EsValido()
        {
            if (string.IsNullOrEmpty(Nombre))
                throw new DatosInvalidosException("El nombre es obligatorio");
            if (string.IsNullOrEmpty(Descripcion))
                throw new DatosInvalidosException("La descripcion es obligatoria");
            if (Codigo<1)
                throw new DatosInvalidosException("El código es obligatorio");
            if (Precio<1)
                throw new DatosInvalidosException("El precio tiene que ser mayor a 0");
            if (Stock < 1)
                throw new DatosInvalidosException("El stock tiene que ser mayor a 0");
            if (Codigo.ToString().Length!=13)
                throw new DatosInvalidosException("El código debe tener 13 dígitos");
            if (Nombre.Length < 10 || Nombre.Length >200)
                throw new DatosInvalidosException("El nombre debe contener entre 10 y 200 caracteres");
            if(Descripcion.Length! < 5)
                throw new DatosInvalidosException("La descripcion tiene que contener más de 5 caracteres");
        }

        public bool TieneStock(int cant) {
            return Stock >= cant;
        }
    }
}
