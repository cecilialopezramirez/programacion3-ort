using LogicaNegocio.InterfacesDominio;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocio.Dominio
{
    public class Parametro : IValidable
    {
        [Key]
        public int Id { get; set; }
        public string Nombre { get; set; }
        public int Cantidad { get; set; }

        public void EsValido()
        {
            if(Cantidad <= 0)
            throw new Exception("Canitdad no puede ser 0 o menos");
        }
    }
}
