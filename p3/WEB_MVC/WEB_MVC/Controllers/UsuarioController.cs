using DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace WEB_MVC.Controllers
{
    public class UsuarioController : Controller
    {
        public string UrlApi;
        public UsuarioController(IConfiguration config)
        {
            UrlApi = config.GetValue<string>("URLAPI");
        }
        public IActionResult Login()
        {
            return View();
        }
        public IActionResult Logout()
        {
            HttpContext.Session.Remove("Rol");
            HttpContext.Session.Remove("Token");
            HttpContext.Session.Remove("Email");
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(UsuarioDTO usuarioDTO)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    HttpClient client = new HttpClient();
                    var tarea = client.PostAsJsonAsync(UrlApi + "Usuarios/Login", usuarioDTO);
                    tarea.Wait();
                    var respuesta = tarea.Result;
                    string cuerpo = ClasesAuxiliares.HerramientasAPI.LeerContenidoRespuesta(respuesta);
                    if (respuesta.IsSuccessStatusCode)
                    {
                        UsuarioLogueadoDTO usuarioLogueadoDto = JsonConvert.DeserializeObject<UsuarioLogueadoDTO>(cuerpo);
                        if (usuarioLogueadoDto != null)
                        {
                            HttpContext.Session.SetString("Rol", usuarioLogueadoDto.Rol);
                            HttpContext.Session.SetString("Token", usuarioLogueadoDto.Token);
                            HttpContext.Session.SetString("Email", usuarioLogueadoDto.Email);
                            return RedirectToAction("Index", "Movimiento");
                        }
                        ViewBag.Mensaje = "Datos incorrectos";
                    }
                    else if ((int)respuesta.StatusCode == StatusCodes.Status400BadRequest
                        || (int)respuesta.StatusCode == StatusCodes.Status404NotFound
                        || (int)respuesta.StatusCode == StatusCodes.Status500InternalServerError)
                    {
                        ViewBag.Mensaje = cuerpo;
                    }
                    else
                    {
                        ViewBag.Mensaje = "Error en los datos";
                    }
                }
                else
                {
                    ViewBag.Mensaje = "Datos incorrectos";
                }
            }
            catch (Exception ex)
            {
                ViewBag.Mensaje = "Error" + ex.Message;
            }
            return View();
        }

        // GET: UsuarioController1
        public ActionResult Index()
        {
            return View();
        }

        // GET: UsuarioController1/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: UsuarioController1/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: UsuarioController1/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

     

      
    }
}
