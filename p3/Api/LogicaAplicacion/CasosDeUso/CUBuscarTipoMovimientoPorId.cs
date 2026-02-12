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
    public class CUBuscarTipoMovimientoPorId : ICUBuscarPorId<TipoMovimientoDTO>
    {
        public IRepositorioTiposMovimientos Repo { get; set; }
        public CUBuscarTipoMovimientoPorId(IRepositorioTiposMovimientos repo)
        {
            Repo = repo;
        }
        public TipoMovimientoDTO BuscarPorId(int id)
        {
            
            if (id == null) { 
            throw new Exception("El id no puede ser null"); 
            } 
            TipoMovimiento tipomov=Repo.FindById(id);
            if(tipomov == null)
            {
                throw new Exception("No existe un tipo de movimiento con ese id");
            }
            TipoMovimientoDTO tm = MapperTipoMovimiento.ToTipoMovimientoDTO(tipomov);
            return tm;
        }

      
    }
}
