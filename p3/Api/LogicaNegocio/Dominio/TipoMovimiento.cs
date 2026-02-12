using LogicaNegocio.ExprecionesPropias;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocio.Dominio 
{
   
    public class TipoMovimiento 
    {
        public int Id {  get; set; }
        public string Nombre { get; set; }
        public bool EsAumento { get; set; }

        public void EsValido() {
            if (Nombre == null)
                throw new DatosInvalidosException("El nombre es obligatorio");
        }
    }
}
