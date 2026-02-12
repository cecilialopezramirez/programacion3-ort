using DTOs;
using LogicaAplicacion.CasosDeUso;
using LogicaAplicacion.InterfacesCasosDeUso;
using LogicaNegocio.Dominio;
using LogicaNegocio.ExprecionesPropias;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TipoMovimientosController : ControllerBase
    {
        public ICUListar<TipoMovimientoDTO> CUListarTipoMovimientos { get; set; }

        public ICUAlta<TipoMovimientoDTO> CUAltaTipoMovimientos { get; set; }

        public ICUBaja<TipoMovimientoDTO> CUBajaTipoMovimientos { get; set; }

        public ICUBuscarPorId<TipoMovimientoDTO> CUBuscarTipoMovimientoPorId { get; set; }

        public ICUModificar<TipoMovimientoDTO> CUModificarTipoMovimiento { get; set; }
        public TipoMovimientosController(ICUModificar<TipoMovimientoDTO> cUModificarTipoMovimiento,ICUListar<TipoMovimientoDTO> cUListarTipoMovimientos,ICUBaja<TipoMovimientoDTO> cUBajaTipoMovimientos, ICUBuscarPorId<TipoMovimientoDTO> cUBuscarTipoMovimientoPorId, ICUAlta<TipoMovimientoDTO> cUAltaTipoMovimientos)
        {

            CUListarTipoMovimientos = cUListarTipoMovimientos;
            CUBuscarTipoMovimientoPorId = cUBuscarTipoMovimientoPorId;
            CUAltaTipoMovimientos = cUAltaTipoMovimientos;
            CUBajaTipoMovimientos = cUBajaTipoMovimientos;
            CUModificarTipoMovimiento = cUModificarTipoMovimiento;
        }

        // GET: api/<TipoMovimientosController>
        [HttpGet]
        public IActionResult Get()
        {
            try
            {
                List<TipoMovimientoDTO> tipoMovDTO = CUListarTipoMovimientos.ObtenerLista();
                
                if (tipoMovDTO.Count() == 0)
                {
                    return NoContent();
                }
                return Ok(tipoMovDTO);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error interno");
            };
        }

        // GET api/<TipoMovimientosController>/5
        [HttpGet("{id}", Name = "BuscarPorIdTipoMov")]
        public IActionResult Get(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest("El id no es correcto");
                }
                TipoMovimientoDTO tipoMovDTO = CUBuscarTipoMovimientoPorId.BuscarPorId(id);
              
                if (tipoMovDTO == null)
                {
                    return BadRequest("El id recibido no es correcto");
                }
                return Ok(tipoMovDTO);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
            catch
            {
                return new ContentResult
                {
                    StatusCode = 500,
                    Content = "Error interno"
                };

            }
        }

        // POST api/<TipoMovimientosController>
        [HttpPost]
        public IActionResult Post([FromBody] TipoMovimientoDTO tmDto)
        {
            try
            {
                if (tmDto.Id != 0) return BadRequest("El id tiene que ser 0");
                if (tmDto == null)
                {
                    return BadRequest("El tipo de movimiento no puede ser null");
                }
                CUAltaTipoMovimientos.Alta(tmDto);
                return CreatedAtRoute("BuscarPorIdTipoMov", new { id = tmDto.Id }, tmDto);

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

        // PUT api/<TipoMovimientosController>/5
        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] TipoMovimientoDTO? value)
        {
            if (id <= 0)
            {
                return BadRequest("El id no es correcto");
            }
            if(value==null)
            {
                return BadRequest("No hay datos para modificacion");
            }
            if (id != value.Id) {
                return BadRequest("Se proporcionaron dos id de tipos de movimiento diferentes.");
            }
            try
            {
                CUModificarTipoMovimiento.Modificar(value);
                return Ok(value);
            }
            catch(DatosInvalidosException ex) { 
                return BadRequest(ex.Message);
            }catch(Exception ex)
            {
                return StatusCode(500, ex.Message); 
            }
        }

        // DELETE api/<TipoMovimientosController>/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            try { 
               if(id <= 0)
                {
                    return BadRequest("El id no es correcto");
                }
                if (CUBuscarTipoMovimientoPorId.BuscarPorId(id)==null) {
                    return BadRequest("Ese tipo de movimiento no existe");
                }
                CUBajaTipoMovimientos.Baja(id);
                return NoContent();
            } 
            catch (Exception ex){
                return StatusCode(500, ex.Message);
            }
        }
    }
}
