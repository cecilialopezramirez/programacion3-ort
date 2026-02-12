using DTOs;
using LogicaAplicacion.CasosDeUso;
using LogicaAplicacion.InterfacesCasosDeUso;
using LogicaNegocio.ExprecionesPropias;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class UsuariosController : ControllerBase
    {
        public ICUBuscarPorEmailyClave CUUsuarioLogin { get; set; }

        public UsuariosController(ICUBuscarPorEmailyClave cUUsuarioLogin)
        {
            CUUsuarioLogin = cUUsuarioLogin;
        }
        // GET: api/<UsuariosController>
        [HttpPost("Login")]
        public IActionResult Login([FromBody] UsuarioDTO usuarioDTO)
        {
            
            try
            {
                if (usuarioDTO == null)
                {
                    return BadRequest("Datos incorrectos");
                }
                usuarioDTO = CUUsuarioLogin.BuscarPorEmailyClave(usuarioDTO.Email, usuarioDTO.Contraseña);
                if (usuarioDTO == null)
                {
                    return NotFound("Datos incorrectos");
                }
                return Ok(new UsuarioLogueadoDTO()
                {

                    Rol = usuarioDTO.Rol,
                    Email=usuarioDTO.Email,
                    Token = Token.ManejadorToken.CrearToken(usuarioDTO)

                }); ;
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
