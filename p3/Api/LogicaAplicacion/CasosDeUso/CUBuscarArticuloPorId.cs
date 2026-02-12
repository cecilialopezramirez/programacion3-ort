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
    public class CUBuscarArticuloPorId : ICUBuscarPorId<Articulo>
    {
        public IRepositorioArticulos Repo { get; set; }
        public CUBuscarArticuloPorId(IRepositorioArticulos repo)
        {
            Repo = repo;
        }

        public Articulo BuscarPorId(int id)
        {
            return Repo.FindById(id);
        }
    }
}
