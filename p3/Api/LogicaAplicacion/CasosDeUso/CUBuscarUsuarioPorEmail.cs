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
    public class CUBuscarUsuarioPorEmail : ICUBuscarPorEmail
    {
        public IRepositorioUsuarios Repo { get; set; }
        public CUBuscarUsuarioPorEmail(IRepositorioUsuarios repo)
        {
            Repo = repo;
        }

        public Usuario BuscarPorEmail(string email)
        {
            return Repo.FindByEmail(email);

        }
    }
}
