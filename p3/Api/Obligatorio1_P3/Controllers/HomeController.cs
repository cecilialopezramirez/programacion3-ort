using LogicaAplicacion.CasosDeUso;
using LogicaAplicacion.InterfacesCasosDeUso;
using LogicaNegocio.Dominio;
using Microsoft.AspNetCore.Mvc;
using Obligatorio1_P3.Models;
using System.Diagnostics;

namespace Obligatorio1_P3.Controllers
{
    public class HomeController : Controller
    {
 
        public ICUBuscarPorEmailyClave CUUsuarioLogin { get; set; }

        public HomeController(ICUBuscarPorEmailyClave cUUsuarioLogin)
        {
            CUUsuarioLogin = cUUsuarioLogin;
        }

        public IActionResult Index()
        {
            return View();
        }


        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string email, string clave)
        {
            Usuario? encontrado = CUUsuarioLogin.BuscarPorEmailyClave(email, clave);

            if (encontrado != null)
            {
                HttpContext.Session.SetString("Usuario", encontrado.Email);
                if (encontrado.EsAdmin==true)
                {
                    HttpContext.Session.SetString("Rol", "Administrador");
                    return RedirectToAction("Index", "Usuarios");
                }
                else
                {
                    HttpContext.Session.SetString("Rol", "Usuario");
                    return RedirectToAction("Login", "Home"); //CAMBIAR ACA APENAS ADMIN TENGA SUS FUNCIONALIDADES
                }          
            }
            else
            {
                ViewBag.Mensaje = "Credenciales incorrectas";
                return View();
            }
        }

        public IActionResult Logout()//Logout 
        {
            HttpContext.Session.Clear();
            return Redirect("Login");
        }

    }

}
