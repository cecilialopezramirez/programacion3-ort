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
    public class CUListarPorAnioYTipo : ICUListarPorAnioYTipo
    {
        public IRepositorioMovimientos Repo { get; set; }
        public CUListarPorAnioYTipo(IRepositorioMovimientos repo)
        {
            Repo = repo;
        }

        public List<int> ObtenerAnios()
        {
            return Repo.ObtenerAnios();

        }
    }
}
