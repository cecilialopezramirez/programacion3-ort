using LogicaNegocio.Dominio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTOs
{
    public class ListarPedidoDTO
    {
        public DateTime FechaEntrega { get; set; }
        public Cliente Cliente { get; set; }
    }
}
