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
    public class CUListarArticuloDTO : ICUListar<ArticuloListarDTO>
    {
        public IRepositorioArticulos Repo { get; set; }
        public CUListarArticuloDTO (IRepositorioArticulos repo)
        {
            Repo = repo;
        }
        public List<ArticuloListarDTO> ObtenerLista()
        {
            List<ArticuloListarDTO> dtos = new List<ArticuloListarDTO>();
            List<Articulo> articulos = Repo.FindAll();
            if (articulos.Count > 0)
            {
                dtos = MapperArticulos.ToListDtoSimple(articulos);
            }
            return dtos;
        }
    }
}
