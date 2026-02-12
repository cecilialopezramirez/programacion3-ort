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
    public class CUAltaTipoMovimiento : ICUAlta<TipoMovimientoDTO>
    {
        public IRepositorioTiposMovimientos Repo { get; set; }
        public CUAltaTipoMovimiento(IRepositorioTiposMovimientos repo)
        {
            Repo = repo;
        }
        public void Alta(TipoMovimientoDTO tm)
        {
            TipoMovimiento tipomov = MapperTipoMovimiento.ToTipoMovimiento(tm);
            Repo.Add(tipomov);
        }
    }
}
