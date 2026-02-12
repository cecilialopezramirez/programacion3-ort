using LogicaAplicacion.CasosDeUso;
using LogicaAplicacion.InterfacesCasosDeUso;
using LogicaNegocio.Dominio;
using LogicaNegocio.ExprecionesPropias;
using Microsoft.AspNetCore.Mvc;

namespace Obligatorio1_P3.Controllers
{
    public class ArticulosController : Controller
    {
        public ICUAlta<Articulo> CUAltaArticulo { get; set; }
        public ICUListar<Articulo> CUListarArticulos { get; set; }

        public ArticulosController(ICUAlta<Articulo> cUAltaArticulo, ICUListar<Articulo> cUListarArticulos)
        {
            CUAltaArticulo = cUAltaArticulo;
            CUListarArticulos = cUListarArticulos;
        }
        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("Rol") == "Administrador")
            {
                List<Articulo> articulos = CUListarArticulos.ObtenerLista();
                return View(articulos);
            }
            return RedirectToAction("Login","Home");
        }

        public IActionResult CrearArticulo()
        {
            if (HttpContext.Session.GetString("Rol") == "Administrador")
            { 
                return View();
            }
            return RedirectToAction("Login", "Home");

        }

        [HttpPost]
        public IActionResult CrearArticulo(Articulo a)
        {
            if (HttpContext.Session.GetString("Rol") == "Administrador")
            {
                try
                {
                    a.EsValido();                    
                    CUAltaArticulo.Alta(a);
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
            else
            {
                return RedirectToAction("Login", "Home");
            }
        }
    }
}
