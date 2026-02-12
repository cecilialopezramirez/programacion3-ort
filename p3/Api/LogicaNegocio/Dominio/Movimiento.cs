using LogicaNegocio.ExprecionesPropias;
using LogicaNegocio.InterfacesDominio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocio.Dominio
{
    public class Movimiento : IValidable
    {
        public int Id { get; set; }
        public DateTime FechaYHora { get; set; }
        public Articulo Articulo { get; set; }
        public TipoMovimiento TipoMovimiento { get; set; }
       
        public Usuario Usuario { get; set; }
        public int CantidadUnidades { get; set; }

        public void EsValido()
        {
            if(FechaYHora != DateTime.Today) throw new DatosInvalidosException("La fecha tiene que ser el dia de hoy");
            if(Articulo == null) throw new DatosInvalidosException("El articulo no puede ser vacio");
            if(TipoMovimiento == null) throw new DatosInvalidosException("El tipo movimiento no puede ser vacio");
            if(Usuario == null) throw new DatosInvalidosException("El usuario no puede ser vacio");
            
        }

        public void RespetaElTope(Parametro tope)
        {
            if (CantidadUnidades > tope.Cantidad) throw new DatosInvalidosException("La cantidad de unidades no puede superar el tope");
            
        }

    }
}
