using LogicaAplicacion.CasosDeUso;
using LogicaAplicacion.InterfacesCasosDeUso;
using LogicaNegocio.Dominio;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace Obligatorio1_P3.Controllers
{
    public class ClientesController : Controller
    {
        public ICUBuscarPorTexto CUBuscarClientesPorTexto { get; set; }
        public ICUListar<Cliente> CUListarClientes {  get; set; }

        public ICUListar<Pedido> CUListarPedidos { get; set; }

        public ClientesController(ICUBuscarPorTexto cUBuscarClientesPorTexto, ICUListar<Cliente> cUListarClientes, ICUListar<Pedido> cUListarPedidos)
        {
            CUBuscarClientesPorTexto = cUBuscarClientesPorTexto;
            CUListarClientes = cUListarClientes;
            CUListarPedidos = cUListarPedidos;
        }

        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("Rol") == "Administrador")
            {
                return View(CUListarClientes.ObtenerLista());
            }
            return RedirectToAction("Login","Home");
        }

        public IActionResult BuscarPorTexto() {
            if (HttpContext.Session.GetString("Rol") == "Administrador")
            {
                return View(CUListarClientes.ObtenerLista());
            }
            return RedirectToAction("Login", "Home");
        }

        public IActionResult BuscarPorMonto() {
            if (HttpContext.Session.GetString("Rol") == "Administrador")
            {
                return View(CUListarClientes.ObtenerLista());
            }
            return RedirectToAction("Login", "Home");
        }

        [HttpPost]
        public IActionResult BuscarPorTexto(string texto)
        {
            if (HttpContext.Session.GetString("Rol") == "Administrador")
            {
                // Filtrar clientes por texto
                List<Cliente> clientesFiltrados = new List<Cliente>();
                if (!string.IsNullOrEmpty(texto))
                {
                    clientesFiltrados = CUBuscarClientesPorTexto.BuscarClientesPorTexto(texto);
                }

                // Devolver la vista Index con la lista filtrada
                return View("Index", clientesFiltrados);
            }
            return RedirectToAction("Login", "Home");
        }

        [HttpPost]
        public IActionResult BuscarPorMonto(double monto)
        {
            if (HttpContext.Session.GetString("Rol") == "Administrador")
            {
                if (monto>0) 
                {
                    List<Pedido> pedidosFiltrados = CUListarPedidos.ObtenerLista();
                    List<Pedido> pedidosNuevos = new List<Pedido>();
                    foreach (var p in pedidosFiltrados)
                    {
                        if (p.CalcularTotal() > monto)
                        {
                            pedidosNuevos.Add(p);
                        } 
                    }
                    List<Cliente> clientes = pedidosNuevos.Select(p => p.Cliente).Distinct().ToList(); 
                    return View("Index", clientes);                   
                }
                else
                {
                    ViewBag.Mensaje="El monto tiene que ser mayor a 0";
                }                
            }
            return RedirectToAction("Login", "Home");
        }
    }
}
