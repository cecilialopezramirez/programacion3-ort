using DTOs;
using LogicaAplicacion.CasosDeUso;
using LogicaAplicacion.InterfacesCasosDeUso;
using LogicaNegocio.Dominio;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PedidosController : ControllerBase
    {

        public ICUListarPedidosAnulados CUListarPedidosAnulados { get; set; }

        public PedidosController(ICUListarPedidosAnulados cUListarPedidosAnulados)
        {

            CUListarPedidosAnulados = cUListarPedidosAnulados;
        }

        // GET: api/<PedidosController>
        [HttpGet]
        public IActionResult Get()
        {
            List<Pedido> pedidos = CUListarPedidosAnulados.ObtenerListaDeAnulados();
            List<ListarPedidoDTO> pedidosDTO = MapperPedidos.ToListDtoSimple(pedidos);
            return Ok(pedidosDTO);
        }
    }
}
