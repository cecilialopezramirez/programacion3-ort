using LogicaNegocio.Dominio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTOs
{
    public class MapperPedidos
    {
        public static List<ListarPedidoDTO> ToListDtoSimple(List<Pedido> pedido)
        {
            return pedido.Select(p => new ListarPedidoDTO()
            {
                Cliente = p.Cliente,
                FechaEntrega = p.FechaEntrega,
            })
            .ToList();
        }
    }
}
