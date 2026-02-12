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
    public class CUBuscarMovimientoPorId : ICUBuscarPorId<MovimientoDTO>
    {
        public IRepositorioMovimientos Repo { get; set; }
        public CUBuscarMovimientoPorId(IRepositorioMovimientos repo)
        {
            Repo = repo;
        }
        public MovimientoDTO BuscarPorId(int id)
        {
            Movimiento m = Repo.FindById(id);

            return MapperMovimientos.ToMovimientoDTO(m);
        }
    }
}
