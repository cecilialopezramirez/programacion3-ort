using DTOs;
using LogicaAplicacion.CasosDeUso;
using LogicaAplicacion.InterfacesCasosDeUso;
using LogicaNegocio.Dominio;
using Microsoft.AspNetCore.Mvc;
// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebAPI.Controllers
{    
    [Route("api/[controller]")]
    [ApiController]
    public class ArticulosController : ControllerBase
    {
        public ICUListar<ArticuloListarDTO> CUListarArticulos { get; set; }

        public ArticulosController(ICUListar<ArticuloListarDTO> cUListarArticulos)
        {

            CUListarArticulos = cUListarArticulos;
        }
        // GET: api/<ArticulosController>
        [HttpGet]
        public IActionResult Get()
        {
            List<ArticuloListarDTO> articulos = CUListarArticulos.ObtenerLista();
            return Ok(articulos);
        }

    }
}
