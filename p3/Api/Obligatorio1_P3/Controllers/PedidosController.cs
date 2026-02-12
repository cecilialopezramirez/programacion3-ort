using LogicaAplicacion.CasosDeUso;
using LogicaAplicacion.InterfacesCasosDeUso;
using LogicaNegocio.Dominio;
using LogicaNegocio.ExprecionesPropias;
using Microsoft.AspNetCore.Mvc;

namespace Obligatorio1_P3.Controllers
{
    public class PedidosController : Controller
    {
        public ICUListar<Articulo> CUListarArticulos { get; set; }

        public ICUListar<Cliente> CUListarClientes { get; set; }

        public ICUListar<Pedido> CUListarPedidos { get; set; }

        public ICUAlta<Pedido> CUAltaPedido { get; set; }

        public ICUBuscarPorId<Articulo> CUBuscarArticuloPorId { get; set; }

        public ICUBuscarPorId<Cliente> CUBuscarClientePorId { get; set; }

        public ICUBuscarPorId<Pedido> CUBuscarPedidoPorId { get; set; }

        public ICUModificar<Pedido> CUModificarPedido { get; set; }

        public ICUBuscarPorFecha CUBuscarPedidoPorFecha { get; set; }

        public PedidosController(ICUListar<Articulo> cUListarArticulos, ICUListar<Pedido> cUListarPedidos,ICUBuscarPorId<Articulo> cUBuscarArticuloPorId, ICUAlta<Pedido> cUAltaPedido, ICUBuscarPorId<Cliente> cUBuscarClientePorId, ICUListar<Cliente> cUListarClientes, ICUBuscarPorId<Pedido> cUBuscarPedidoPorId, ICUModificar<Pedido> cUModificarPedido, ICUBuscarPorFecha cUBuscarPedidoPorFecha)
        {
            CUListarArticulos = cUListarArticulos;
            CUListarPedidos = cUListarPedidos;
            CUBuscarArticuloPorId = cUBuscarArticuloPorId;
            CUAltaPedido = cUAltaPedido;
            CUBuscarClientePorId = cUBuscarClientePorId;
            CUListarClientes = cUListarClientes;
            CUBuscarPedidoPorId = cUBuscarPedidoPorId;
            CUModificarPedido = cUModificarPedido;
            CUBuscarPedidoPorFecha = cUBuscarPedidoPorFecha;
        }
        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("Rol") == "Administrador")
            {
                List<Pedido> pedidos = CUListarPedidos.ObtenerLista();
                
                return View(pedidos);
            }
            return RedirectToAction("Login","Home");
        }

        public IActionResult Create() {
            if (HttpContext.Session.GetString("Rol") == "Administrador")
            {
                var articulos = CUListarArticulos.ObtenerLista();
                var clientes = CUListarClientes.ObtenerLista();
                if (clientes == null && articulos == null ) {
                    ViewBag.Articulos = new List<Articulo>();
                    ViewBag.Articulos = new List<Cliente>();
                    ViewBag.Mensaje = "No se pudieron obtener los artículos ni los clientes.";
                }
                ViewBag.Articulos = articulos;
                ViewBag.Clientes = clientes;
                return View();
            }
            return RedirectToAction("Login", "Home");
        }

        [HttpPost]
        public IActionResult Create(Pedido p, int idArticulo, int Cantidad, int idCliente)
        {
            if (HttpContext.Session.GetString("Rol") == "Administrador")
            {
                var articulos = CUListarArticulos.ObtenerLista();
                var clientes = CUListarClientes.ObtenerLista();
                if (clientes == null && articulos == null)
                {
                    ViewBag.Articulos = new List<Articulo>();
                    ViewBag.Articulos = new List<Cliente>();
                    ViewBag.Mensaje = "No se pudieron obtener los artículos ni los clientes.";
                }
                ViewBag.Articulos = articulos;
                ViewBag.Clientes = clientes;
                try
                {                 
                    Articulo a= CUBuscarArticuloPorId.BuscarPorId(idArticulo);
                    Cliente c = CUBuscarClientePorId.BuscarPorId(idCliente);
                    p.AgregarLinea(a, Cantidad);
                    p.AgregarCliente(c);
                    CUAltaPedido.Alta(p);
                 
                    return RedirectToAction("Index");
                }
                catch (DatosInvalidosException e)
                {
                    ViewBag.Mensaje = e.Message;
                }
                catch (Exception e)
                {
                    ViewBag.Mensaje = "Ocurrió un error inesperado. El pedido no se pudo dar de alta el pedido"+ e.Message;
                }
                return View();
             }
            return RedirectToAction("Login", "Home");
        }

        public IActionResult AgregarArticulo(int id)
        {
            if (HttpContext.Session.GetString("Rol") == "Administrador")
            {
                ViewBag.IdPedido = id;
                var articulos = ViewBag.Articulos = CUListarArticulos.ObtenerLista();
                if(articulos == null)
                {
                    ViewBag.Articulos = new List<Articulo>(); 
                    ViewBag.Mensaje = "No se pudieron obtener los artículos.";
                }
                ViewBag.Articulos = articulos;
                return View();
            }
            return RedirectToAction("Login", "Home");
        }

        [HttpPost]

        public IActionResult AgregarArticulo(int idArticulo, int cantidadUnidades, int idPedido)
        {
            if (HttpContext.Session.GetString("Rol") == "Administrador")
            {
                var articulos = ViewBag.Articulos = CUListarArticulos.ObtenerLista();
                if (articulos == null)
                {
                    ViewBag.Articulos = new List<Articulo>();
                    ViewBag.Mensaje = "No se pudieron obtener los artículos.";
                }
                ViewBag.Articulos = articulos;
                try
                {
                    Pedido p = CUBuscarPedidoPorId.BuscarPorId(idPedido);
                    Articulo a = CUBuscarArticuloPorId.BuscarPorId(idArticulo);
                    if(a != null && p != null)
                    {
                        p.AgregarLinea(a, cantidadUnidades);
                        CUModificarPedido.Modificar(p);
                    }
                    return RedirectToAction("Index");
                }
                catch (DatosInvalidosException e)
                {
                    ViewBag.Mensaje = e.Message;
                }
                catch (Exception e)
                {
                    ViewBag.Mensaje = "Ocurrió un error inesperado.No se pudo agregar el artículo al pedido" + e.Message;
                }
                return View();
            }
            return RedirectToAction("Login", "Home");

        }

        public IActionResult BuscarPedidoPorFecha(List<Pedido> pedidosFiltrados)
        {
            if (HttpContext.Session.GetString("Rol") == "Administrador")
            {
                
                return View(pedidosFiltrados);
            }
            return RedirectToAction("Login", "Home");
        }

        [HttpPost]
        public IActionResult BuscarPedidoPorFecha(DateTime fecha)
        {
            if (HttpContext.Session.GetString("Rol") == "Administrador")
            {
                List<Pedido> pedidosFiltrados = new List<Pedido>();
                if (fecha != null)
                {
                    pedidosFiltrados = CUBuscarPedidoPorFecha.BuscarPedidoPorFecha(fecha);
                    if (pedidosFiltrados.Count == 0)
                    {
                        ViewBag.Mensaje = "No existen pedidos por esa fecha";
                    }
                }
                else
                {
                    ViewBag.Mensaje = "La fecha es obligatoria";
                }
                return View("BuscarPedidoPorFecha", pedidosFiltrados);
            }
            return RedirectToAction("Login", "Home");
        }

        public IActionResult Anular(int id)
        {
            if (HttpContext.Session.GetString("Rol") == "Administrador")
            {
                Pedido p = CUBuscarPedidoPorId.BuscarPorId(id);
                return View(p);
            }
            return RedirectToAction("Login", "Home");
        }

        [HttpPost]
        public ActionResult Anular(Pedido p)
        {
            if (HttpContext.Session.GetString("Rol") == "Administrador")
            {
                try
                {
                    Pedido pedidoConCliente = CUBuscarPedidoPorId.BuscarPorId(p.Id);
                    pedidoConCliente.Anulado = true;
                    CUModificarPedido.Modificar(pedidoConCliente);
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
