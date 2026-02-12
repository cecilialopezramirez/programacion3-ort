using Microsoft.AspNetCore.Mvc;
using DTOs;
using LogicaAplicacion.CasosDeUso;
using LogicaAplicacion.InterfacesCasosDeUso;
using LogicaNegocio.Dominio;
using LogicaNegocio.ExprecionesPropias;
using Microsoft.AspNetCore.Authorization;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MovimientosController : ControllerBase
    {
        public ICUAlta<MovimientoDTO> CUAltaMovimiento { get; set; }
        public ICUBuscarPorId<TipoMovimientoDTO> CUBuscarTipoMovimientoPorId { get; set; }
        public ICUBuscarPorId<Articulo> CUBuscarArticuloPorId { get; set; }
        public ICUBuscarPorId<MovimientoDTO> CUBuscarMovimientoPorId { get; set; }
        public ICUBuscarPorEmail CUBuscarUsuarioPorEmail { get; set; }
        public ICUListar<MovimientoDTO> CUListarMovimientos { get; set; }
        public ICUBuscarMovPorArticuloyTipo CUBuscarMovPorArticuloyTipo { get; set; }
        public ICUBuscarMovPorFecha CUBuscarMovPorFecha { get; set; }
        public ICUListarPorAnioYTipo CUListarPorAnioYTipo { get; set; }
        public ICUListarMovimientosResumen CUListarMovimientosResumen { get; set; }
        public ICUMovAMostrarPorPagina CUMovAMostrarPorPagina { get; set; }
        public ICUCantidadTotalMovimientos CUCantidadTotalMovimientos { get; set; }
        public MovimientosController(ICUAlta<MovimientoDTO> cUAltaMovimiento, ICUBuscarPorId<TipoMovimientoDTO> cUBuscarTipoMovimientoPorId, ICUBuscarPorId<Articulo> cUBuscarArticuloPorId, ICUBuscarPorEmail cUBuscarUsuarioPorEmail, ICUBuscarPorId<MovimientoDTO> cUBuscarMovimientoPorId, ICUListar<MovimientoDTO> cUListarMovimientos, ICUBuscarMovPorArticuloyTipo cUBuscarMovPorArticuloyTipo, ICUBuscarMovPorFecha cUBuscarMovPorFecha, ICUListarPorAnioYTipo cUListarPorAnioYTipo, ICUListarMovimientosResumen cUListarMovimientosResumen, ICUCantidadTotalMovimientos cUCantidadTotalMovimientos,ICUMovAMostrarPorPagina cUMovAMostrarPorPagina)
        {
            CUAltaMovimiento = cUAltaMovimiento;
            CUBuscarTipoMovimientoPorId = cUBuscarTipoMovimientoPorId;
            CUBuscarArticuloPorId = cUBuscarArticuloPorId;
            CUBuscarUsuarioPorEmail = cUBuscarUsuarioPorEmail;
            CUBuscarMovimientoPorId = cUBuscarMovimientoPorId;
            CUListarMovimientos = cUListarMovimientos;
            CUBuscarMovPorArticuloyTipo = cUBuscarMovPorArticuloyTipo;
            CUBuscarMovPorFecha = cUBuscarMovPorFecha;
            CUListarPorAnioYTipo = cUListarPorAnioYTipo;
            CUListarMovimientosResumen = cUListarMovimientosResumen;
            CUCantidadTotalMovimientos = cUCantidadTotalMovimientos;
            CUMovAMostrarPorPagina = cUMovAMostrarPorPagina;
        }

        [HttpGet]
        [Authorize(Roles ="Encargado")]
        public IActionResult Get()
        {
            List<MovimientoDTO> movimientos = CUListarMovimientos.ObtenerLista();
            return Ok(movimientos);
        }

        [HttpGet("{id}", Name = "AltaMovimiento")]
        public IActionResult Get(int id)
        {
            try
            {
                if (id == 0)
                {
                    return BadRequest("El id no es correcto");
                }
                MovimientoDTO mvDTO = CUBuscarMovimientoPorId.BuscarPorId(id);
                if (mvDTO == null)
                {
                    return BadRequest("El id recibido no es correcto");
                }
                return Ok(mvDTO);
            }
            catch ( Exception ex)
            {
                return BadRequest(ex.Message);
            }
            catch
            {

                return new ContentResult
                {
                    StatusCode = 500,
                    Content = "Error interno, intente más tarde;"
                };
            }
        }
            //POST api/<Movimientos>
        [HttpPost]
        [Authorize(Roles = "Encargado")]
        public IActionResult Post([FromBody] MovimientoDTO mDto)
        {
            try
            {
                if (mDto.Id != 0) return BadRequest("El id tiene que ser 0");
                if (mDto == null) return BadRequest("El movimiento no puede ser null");
                if (CUBuscarTipoMovimientoPorId.BuscarPorId(mDto.IdTipoMovimiento) == null) return BadRequest("El tipo movimiento no puede ser null");
                if (CUBuscarArticuloPorId.BuscarPorId(mDto.IdArticulo) == null) return BadRequest("El articulo no puede ser null");
                if (CUBuscarUsuarioPorEmail.BuscarPorEmail(mDto.EmailUsuario) == null) return BadRequest("El usuario no puede ser null");
                CUAltaMovimiento.Alta(mDto);
                return CreatedAtRoute("AltaMovimiento", new { id = mDto.Id }, mDto);

            }
            catch (DatosInvalidosException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("buscar")]
        [Authorize(Roles = "Encargado")]
        public IActionResult GetMov([FromQuery] int idArticulo, [FromQuery] int idTipo)
        {
            List<MovimientoDTO> movimientos = CUBuscarMovPorArticuloyTipo.FiltrarPorArticuloyTipo(idArticulo, idTipo);
            if (movimientos.Count == 0)
            {
                return NoContent();
            }
            else {
                return Ok(movimientos);
            }
           
        }

        [HttpGet("fecha")]
        [Authorize(Roles = "Encargado")]
        public IActionResult GetArticulo([FromQuery] string primerafecha, [FromQuery] string segundafecha)
        {
            DateTime prifecha=DateTime.Parse(primerafecha);
            DateTime segufecha = DateTime.Parse(segundafecha);
            if (prifecha == null || segufecha == null) {
                return BadRequest("Fechas Invalidas");
            }
            List<ArticuloListarDTO> articulos = CUBuscarMovPorFecha.FiltrarPorFecha(prifecha,segufecha);
            if (articulos.Count == 0)
            {
                return NoContent();
            }
            else {
                return Ok(articulos);
            }
            
        }

        [HttpGet("resumen")]
        //[Authorize(Roles = "Encargado")]
        public IActionResult GetResumen()
        {
            List<MovimientoResumenDTO> movimientos = CUListarMovimientosResumen.ObtenerResumen();
            if (movimientos.Count == 0)
            {
                return NoContent();
            }
            else
            {
                return Ok(movimientos);                
            }
        }
        [HttpGet("CantidadPaginas")]
        public IActionResult CantidadTotalPaginas()
        {
            try
            {
                return Ok((double)CUCantidadTotalMovimientos.CantidadTotalMovimientos() / 2);
            }
            catch (DatosInvalidosException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error interno");
            }
        }
        [HttpGet("MovimientosPorPagina/{pagina}")]
        public IActionResult MovimientosPorPagina(int pagina)
        {
            try
            {
                if (pagina == 0)
                {
                    return BadRequest("El número de página recibida no es correcta");
                }
                return Ok(CUMovAMostrarPorPagina.MovPorPagina(pagina));
            }
            catch (DatosInvalidosException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error interno");
            }


        }
    }
}
