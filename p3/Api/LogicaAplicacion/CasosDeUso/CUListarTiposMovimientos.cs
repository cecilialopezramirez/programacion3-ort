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
    public class CUListarTiposMovimientos : ICUListar<TipoMovimientoDTO>
    {
        public IRepositorioTiposMovimientos Repo { get; set; }
        public CUListarTiposMovimientos(IRepositorioTiposMovimientos repo)
        {
            Repo = repo;
        }

        public List<TipoMovimientoDTO> ObtenerLista()
        {
           return MapperTipoMovimiento.ToListDto(Repo.FindAll());
          
        }
    }
}
