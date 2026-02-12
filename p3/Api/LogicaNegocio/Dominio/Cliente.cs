using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocio.Dominio
{
    public class Cliente
    {
        public int Id { get; set; }
        public string RazonSocial { get; set; }
        public int RUT {  get; set; }
        public string Calle {  get; set; }
        public int Numero { get; set; }
        public string Ciudad {  get; set; }
        public int Distancia { get; set; }

    }
}
