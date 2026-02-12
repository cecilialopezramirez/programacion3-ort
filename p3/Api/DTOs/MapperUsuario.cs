using LogicaNegocio.Dominio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTOs
{
    public class MapperUsuario
    {
        public static UsuarioDTO ToUsuarioDTO(Usuario usuario)
        {
            string rol = "";
            if (usuario.EsAdmin)
            {
                rol = "Admin";
            }
            else
            {
                rol = "Encargado";
            }
            UsuarioDTO u = new UsuarioDTO()
            {
                Contraseña = usuario.Contraseña,
                Email = usuario.Email,
                Rol = rol
            };
            return u;
        }
    }
}
