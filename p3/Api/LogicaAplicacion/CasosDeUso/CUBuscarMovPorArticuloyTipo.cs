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
    public class CUBuscarMovPorArticuloyTipo : ICUBuscarMovPorArticuloyTipo
    {
        public IRepositorioMovimientos Repo { get; set; }
        public CUBuscarMovPorArticuloyTipo(IRepositorioMovimientos repo)
        {
            Repo = repo;
        }
        
        public List<MovimientoDTO> FiltrarPorArticuloyTipo(int idArticulo, int idTipoMov)
        {
            
            List<Movimiento> movimientos=Repo.FiltrarPorArticuloyTipo(idArticulo,idTipoMov);
            return MapperMovimientos.ToListDto(movimientos);
        }
    }
}
