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
    public  class CUListarClientes : ICUListar<Cliente>
    {
        public IRepositorioClientes Repo { get; set; }
        public CUListarClientes(IRepositorioClientes repo)
        {
            Repo = repo;
        }
        public List<Cliente> ObtenerLista()
        {
            return Repo.FindAll();
        }
    }
}
