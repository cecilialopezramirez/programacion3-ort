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
    public class CUModificarTipoMovimiento : ICUModificar<TipoMovimientoDTO>
    {
        public IRepositorioTiposMovimientos Repo { get; set; }
        public IRepositorioMovimientos Repomov { get; set; }
        public CUModificarTipoMovimiento(IRepositorioTiposMovimientos repo, IRepositorioMovimientos repomov)
        {
            Repo = repo;
            Repomov = repomov;
        }

     
        public void Modificar(TipoMovimientoDTO obj)
        {
            if (obj == null)
            {
                throw new Exception("El tipo de movimiento no puede ser nulo");
            }
            TipoMovimiento tm = MapperTipoMovimiento.ToTipoMovimiento(obj);
            
            if (Repomov.SeUsaTipoMov(tm))
            {
                throw new Exception("No se puede modificar porque esta en uso");
            }
            
            Repo.Update(tm);

        }
    }
}
