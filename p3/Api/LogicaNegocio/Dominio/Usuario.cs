using LogicaNegocio.ExprecionesPropias;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace LogicaNegocio.Dominio
{
    public class Usuario
    {
        public int Id { get; set; }
        public string Email { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Contraseña {  get; set; }
        public bool EsAdmin { get; set; }

        public Usuario( string email, string nombre, string apellido, string contraseña)
        {
            Email = email;
            Nombre = nombre;
            Apellido = apellido;
            Contraseña = contraseña;
            EsAdmin = false;
        }
        public Usuario () {
        }
        public virtual void EsValido()
        {
            if (string.IsNullOrEmpty(Email))
                throw new DatosInvalidosException("El email es obligatorio");
            if (string.IsNullOrEmpty(Nombre))
                throw new DatosInvalidosException("El nombre es obligatorio");
            if (string.IsNullOrEmpty(Apellido))
                throw new DatosInvalidosException("El apellido es obligatorio");
            if (string.IsNullOrEmpty(Contraseña))
                throw new DatosInvalidosException("El contraseña es obligatorio");
            if (Contraseña.Length < 6)
                throw new DatosInvalidosException("La contraseña debe tener al memos 6 caracteres");       

            string patronEmail = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";

            Regex regex = new Regex(patronEmail);
            if (!regex.IsMatch(Email))
                throw new DatosInvalidosException("El email tiene un formato incorrecto");

            string patronContraseñaConMayuscula = @"[A-Z]";
            Regex regexContraseña = new Regex(patronContraseñaConMayuscula);
            if (!regexContraseña.IsMatch(Contraseña))
                throw new DatosInvalidosException("La contraseña debe tener al menos una mayúscula");

            string patronContraseñaConDigito = @"(?=.*\d)";
            Regex regexContraseñaDigito = new Regex(patronContraseñaConDigito);
            if (!regexContraseñaDigito.IsMatch(Contraseña))
                throw new DatosInvalidosException("La contraseña debe tener al un número");

            string patronContraseñaConEspecial = @"(?=.*[.;,!])";
            Regex regexContraseñaEspecial = new Regex(patronContraseñaConEspecial);
            if (!regexContraseñaEspecial.IsMatch(Contraseña))
                throw new DatosInvalidosException("La contraseña debe tener alguno de estos caracteres . ; , ! ");

            string patronNombre = @"^[a-zA-Z]+[a-zA-Z\s'-]*[a-zA-Z]+$";
            Regex regexPatronNombre = new Regex(patronNombre);
            if (!regexPatronNombre.IsMatch(Nombre) && !regexPatronNombre.IsMatch(Apellido))
                throw new DatosInvalidosException("El nombre o apellido solo puede ser alfabéticos");
        }
    }
}
