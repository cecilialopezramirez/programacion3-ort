using LogicaAplicacion.CasosDeUso;
using LogicaAplicacion.InterfacesCasosDeUso;
using LogicaNegocio.Dominio;
using LogicaNegocio.ExprecionesPropias;
using Microsoft.AspNetCore.Mvc;

namespace Obligatorio1_P3.Controllers
{
    public class UsuariosController : Controller
    {
        public ICUListar<Usuario> CUListarUsuarios { get; set; }
        public ICUAlta<Usuario> CUAltaUsuario { get; set; }

        public ICUModificar<Usuario> CUModificacionUsuario { get; set; }

        public ICUBuscarPorId<Usuario> CUBuscarUsuarioPorId { get; set; }
        public ICUBaja<Usuario> CUBajaUsuario { get; set; }
        public UsuariosController(ICUListar<Usuario> cUListarUsuarios, ICUAlta<Usuario> cUAltaUsuario, ICUModificar<Usuario> cUModificarUsuario, ICUBuscarPorId<Usuario> cUBuscarUsuarioPorId, ICUBaja<Usuario> cUBajaUsuario)
        {
            CUListarUsuarios = cUListarUsuarios;
            CUAltaUsuario = cUAltaUsuario;
            CUModificacionUsuario = cUModificarUsuario;
            CUBuscarUsuarioPorId = cUBuscarUsuarioPorId;
            CUBajaUsuario = cUBajaUsuario;
        }


        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("Rol")=="Administrador")
            {
                List<Usuario> usuarios = CUListarUsuarios.ObtenerLista();
                return View(usuarios);
            }
            return RedirectToAction("Login", "Home");;
        }


        public IActionResult CrearUsuario()
        {
            if (HttpContext.Session.GetString("Rol") == "Administrador")
            {
                return View();
            }
            return RedirectToAction("Login", "Home");
        }

        [HttpPost]

        public IActionResult CrearUsuario(Usuario u)
        {
            if (HttpContext.Session.GetString("Rol") == "Administrador")
            {
                try
                {
                    u.EsValido();
                    CUAltaUsuario.Alta(u);
                    return RedirectToAction("Index");
                }
                catch (DatosInvalidosException e)
                {
                    ViewBag.Mensaje = e.Message;
                }
                catch (Exception e)
                {
                    ViewBag.Mensaje = "Ocurrió un error inesperado. El alta no se realizó" + e.Message;
                }
                return View();
            }
            return RedirectToAction("Login", "Home");
                
        }

        public IActionResult ModificarUsuario(int id )
        {
            if (HttpContext.Session.GetString("Rol") == "Administrador")
            {
                Usuario u = CUBuscarUsuarioPorId.BuscarPorId(id);
            return View(u);
            }
            return RedirectToAction("Login", "Home");
        }

        [HttpPost]
        public IActionResult ModificarUsuario(Usuario u)
        {
            if (HttpContext.Session.GetString("Rol") == "Administrador")
            {
                try
                {
                    u.EsValido();
                    CUModificacionUsuario.Modificar(u);
                    return RedirectToAction("Index");
                }
                catch (DatosInvalidosException e)
                {
                    ViewBag.Mensaje = e.Message;
                }
                catch (Exception e)
                {
                    ViewBag.Mensaje = "Ocurrió un error inesperado. La modificación no se realizó" + e.Message;
                }
                return View();
            }
            else
            {
                return RedirectToAction("Login", "Home");
            }
        }

        public ActionResult BorrarUsuario(int id)
        {
            if (HttpContext.Session.GetString("Rol") == "Administrador")
            {
                Usuario u = CUBuscarUsuarioPorId.BuscarPorId(id);
                return View(u);
            }
            return RedirectToAction("Login", "Home");
        }

        [HttpPost]
        public ActionResult BorrarUsuario(Usuario u,int id)
        {
            if (HttpContext.Session.GetString("Rol") == "Administrador"){
               try
                {
                    CUBajaUsuario.Baja(id);
                    return RedirectToAction("Index");
                }
                catch (Exception e)
                {
                    ViewBag.Mensaje = e.Message;
                    return RedirectToAction("Index");
                }
            }
            return RedirectToAction("Login", "Home");
        }

    }
}
