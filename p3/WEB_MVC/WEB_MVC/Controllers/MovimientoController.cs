using DTOs;
using Humanizer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using NuGet.Common;
using System.Net.Http.Headers;
using WEB_MVC.ClasesAuxiliares;

namespace WEB_MVC.Controllers
{
    public class MovimientoController : Controller
    {
        public string UrlApi;
        public MovimientoController(IConfiguration config)
        {
            UrlApi = config.GetValue<string>("URLAPI");
        }

        // GET: MovimientoController
        public ActionResult Index()
        {
    
            return View(ObtenerMovimientos());
        }

        public ActionResult Resumen()
        {
            return View(ObtenerResumen());
        }

        // GET: MovimientoController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: MovimientoController/Create
       
        public ActionResult Create()
        {
            MovimientoDTO movimientoDTO = new MovimientoDTO();
            movimientoDTO.Articulos = ObtenerArticulos();
            movimientoDTO.TipoMovimientos = ObtenerTipoMovimientos();
            return View(movimientoDTO); 
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(MovimientoDTO movimientoDTO)
        {
            try
            {
               
                movimientoDTO.FechaYHora = DateTime.Today;
                string token = HttpContext.Session.GetString("Token");
                string email = HttpContext.Session.GetString("Email");
                movimientoDTO.EmailUsuario = email;
                if (ModelState.IsValid)
                {
                    HttpClient cliente = new HttpClient();
                    string url = UrlApi + "Movimientos";
                    cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                    var tarea = cliente.PostAsJsonAsync(url, movimientoDTO);
                    tarea.Wait();
                    var respuesta = tarea.Result;
                    var cuerpo = HerramientasAPI.LeerContenidoRespuesta(respuesta);

                    if (respuesta.IsSuccessStatusCode)
                    {
                        
                        return RedirectToAction(nameof(Index));
                    }
                    else if ((int)respuesta.StatusCode == StatusCodes.Status400BadRequest
                            || (int)respuesta.StatusCode == StatusCodes.Status500InternalServerError)
                    {
                        ViewBag.Mensaje = respuesta.Content.ReadAsStringAsync().Result;
                    }
                }

                movimientoDTO.Articulos = ObtenerArticulos();
                movimientoDTO.TipoMovimientos = ObtenerTipoMovimientos();
                return View(movimientoDTO);
            }
            catch
            {
                movimientoDTO.Articulos = ObtenerArticulos();
                movimientoDTO.TipoMovimientos = ObtenerTipoMovimientos();
                return View(movimientoDTO);
            }
        }

        public ActionResult ListarMovArticuloYTipo() {
            ViewBag.Articulos = ObtenerArticulos();
            ViewBag.TipoMovimientos = ObtenerTipoMovimientos();
            return View(ObtenerMovimientos());
        }      

        [HttpPost]
        public ActionResult ListarMovArticuloYTipo(int idArticulo, int idTipo)
        {
            var movimientos = ObtenerMovPorArtyTipo(idArticulo, idTipo);
            ViewBag.Articulos = ObtenerArticulos();
            ViewBag.TipoMovimientos = ObtenerTipoMovimientos();
            return View(movimientos);
        }

        public ActionResult ListarArticuloPorFechaMov()
        {
            return View(ObtenerArticulos());
        }


        public List<ArticuloDTO> ObtenerArticulos()
        {
            List<ArticuloDTO> articulos = new List<ArticuloDTO>();
            HttpClient cliente = new HttpClient();
            string url = UrlApi + "Articulos";
            var tarea = cliente.GetAsync(url);
            tarea.Wait();
            var respuesta = tarea.Result;
            string cuerpo = HerramientasAPI.LeerContenidoRespuesta(tarea.Result);
            if (respuesta.IsSuccessStatusCode)
            {
                articulos = JsonConvert.DeserializeObject<List<ArticuloDTO>>(cuerpo);
            }
            return articulos;
        }

        public List<TipoMovimientoDTO> ObtenerTipoMovimientos()
        {
            List<TipoMovimientoDTO> tiposmovimiento = new List<TipoMovimientoDTO>();
            HttpClient cliente = new HttpClient();
            string url = UrlApi + "TipoMovimientos";
            var tarea = cliente.GetAsync(url);
            tarea.Wait();
            var respuesta = tarea.Result;
            string cuerpo = HerramientasAPI.LeerContenidoRespuesta(tarea.Result);
            if (respuesta.IsSuccessStatusCode)
            {
                tiposmovimiento = JsonConvert.DeserializeObject<List<TipoMovimientoDTO>>(cuerpo);
            }
            return tiposmovimiento;
        }

        public List<MovimientoDTO> ObtenerMovimientos()
        {
            List<MovimientoDTO> movimiento = new List<MovimientoDTO>();
            HttpClient cliente = new HttpClient();
            string token = HttpContext.Session.GetString("Token");
            cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            string url = UrlApi + "Movimientos";
            var tarea = cliente.GetAsync(url);
            tarea.Wait();
            var respuesta = tarea.Result;
            string cuerpo = HerramientasAPI.LeerContenidoRespuesta(tarea.Result);
            if (respuesta.IsSuccessStatusCode)
            {
                movimiento = JsonConvert.DeserializeObject<List<MovimientoDTO>>(cuerpo);
            }
            return movimiento;
        }

       
        public List<MovimientoDTO> ObtenerMovPorArtyTipo(int idArticulo, int idTipo)
        {
            List<MovimientoDTO> movimiento = new List<MovimientoDTO>();
            HttpClient cliente = new HttpClient();
            string token = HttpContext.Session.GetString("Token");
            cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            string url = $"{UrlApi}Movimientos/buscar?idArticulo={idArticulo}&idTipo={idTipo}";
            var tarea = cliente.GetAsync(url);
            tarea.Wait();
            var respuesta = tarea.Result;
            string cuerpo = HerramientasAPI.LeerContenidoRespuesta(tarea.Result);
            if (respuesta.IsSuccessStatusCode)
            {
                movimiento = JsonConvert.DeserializeObject<List<MovimientoDTO>>(cuerpo);
            }
            return movimiento;
        }

        [HttpPost]
        public ActionResult ListarArticuloPorFechaMov(string primerafecha, string segundafecha)
        {
            DateTime prifecha = DateTime.Parse(primerafecha);
            DateTime segufecha = DateTime.Parse(segundafecha);
            var articulos = ObtenerArticulosFecha(prifecha, segufecha); 
            return View(articulos);
        }

        public List<ArticuloDTO> ObtenerArticulosFecha(DateTime primerafecha, DateTime segundafecha)
        {
            List<ArticuloDTO> articulos = new List<ArticuloDTO>();
            HttpClient cliente = new HttpClient();
            string token = HttpContext.Session.GetString("Token");
            cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            string url = $"{UrlApi}Movimientos/fecha?primerafecha={primerafecha}&segundafecha={segundafecha}";
            var tarea = cliente.GetAsync(url);
            tarea.Wait();
            var respuesta = tarea.Result;
            string cuerpo = HerramientasAPI.LeerContenidoRespuesta(tarea.Result);
            if (respuesta.IsSuccessStatusCode)
            {
                articulos = JsonConvert.DeserializeObject<List<ArticuloDTO>>(cuerpo);
            }
            return articulos;
        }
        public List<MovimientoResumenDTO> ObtenerResumen()
        {
            List<MovimientoResumenDTO> movimiento = new List<MovimientoResumenDTO>();
            HttpClient cliente = new HttpClient();
            string token = HttpContext.Session.GetString("Token");
            cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            string url = UrlApi + "Movimientos/resumen";
            var tarea = cliente.GetAsync(url);
            tarea.Wait();
            var respuesta = tarea.Result;
            string cuerpo = HerramientasAPI.LeerContenidoRespuesta(tarea.Result);
            if (respuesta.IsSuccessStatusCode)
            {
                movimiento = JsonConvert.DeserializeObject<List<MovimientoResumenDTO>>(cuerpo);
            }
            return movimiento;
        }

        public IActionResult MovimientosPaginados(int? page)
        {
            List<MovimientoDTO> movimientos = new List<MovimientoDTO>();
            try
            {
                if (page == null)
                {
                    page = 1;
                }
                HttpClient client = new HttpClient();
                var tarea = client.GetAsync(UrlApi + "Temas/MovimientosPorPagina/" + page);
                tarea.Wait();
                var respuesta = tarea.Result;
                string contenido = HerramientasAPI.LeerContenidoRespuesta(respuesta);
                if (respuesta.IsSuccessStatusCode)
                {
                    movimientos = JsonConvert.DeserializeObject<List<MovimientoDTO>>(contenido);
                    double cantidadPaginas = ObtenerCantidadPaginas();
                    ViewBag.Paginas = Math.Ceiling(cantidadPaginas);
                }
                else if ((int)respuesta.StatusCode == StatusCodes.Status400BadRequest
                    || (int)respuesta.StatusCode == StatusCodes.Status500InternalServerError)
                {
                    ViewBag.Mensaje = contenido;
                }

            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = "Error";
            }
            return View(movimientos);
        }
        public double ObtenerCantidadPaginas()
        {
            double cantidadPaginas = 0;
            try
            {
                HttpClient cliente = new HttpClient();
                var tarea = cliente.GetAsync(UrlApi + "Temas/CantidadPaginas");
                tarea.Wait();
                var respuesta = tarea.Result;
                var contenido = HerramientasAPI.LeerContenidoRespuesta(respuesta);
                if (respuesta.IsSuccessStatusCode)
                {
                    contenido = contenido.Replace(".", ",");
                    double.TryParse(contenido, out cantidadPaginas);
                }
                else if ((int)respuesta.StatusCode == StatusCodes.Status400BadRequest
                    || (int)respuesta.StatusCode == StatusCodes.Status500InternalServerError)
                {
                    cantidadPaginas = -1;
                }
            }
            catch (Exception ex)
            {
                throw;
            }
            return cantidadPaginas;
        }
    }
}




