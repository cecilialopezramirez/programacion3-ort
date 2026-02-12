using DTOs;
using LogicaAplicacion.InterfacesCasosDeUso;
using LogicaNegocio.Dominio;
using LogicaNegocio.InterfacesRepositorios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaAplicacion.CasosDeUso
{
    public class CUUsuarioLogin : ICUBuscarPorEmailyClave
    {
        public IRepositorioUsuarios Repo { get; set; }

        public CUUsuarioLogin(IRepositorioUsuarios repo)
        {
            Repo = repo;
        }

        public UsuarioDTO BuscarPorEmailyClave(string email, string clave)
        {
            Usuario u = Repo.FindByEmailyClave(email, clave);
            return MapperUsuario.ToUsuarioDTO(u);
        }
    }
}
