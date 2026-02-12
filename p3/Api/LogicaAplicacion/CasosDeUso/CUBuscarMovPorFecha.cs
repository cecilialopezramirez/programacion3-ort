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
    public class CUBuscarMovPorFecha : ICUBuscarMovPorFecha
    {
        public IRepositorioMovimientos Repo { get; set; }
        public CUBuscarMovPorFecha(IRepositorioMovimientos repo)
        {
            Repo = repo;
        }

        public List<ArticuloListarDTO> FiltrarPorFecha(DateTime primerafecha, DateTime segundafecha)
        {
          List<Articulo> articulos= Repo.FiltrarPorFecha(primerafecha, segundafecha);
          return MapperArticulos.ToListDtoSimple(articulos);

        }

        public List<MovimientoDTO> FiltrarPorArticuloyTipo(int idArticulo, int idTipoMov)
        {

            List<Movimiento> movimientos = Repo.FiltrarPorArticuloyTipo(idArticulo, idTipoMov);
            return MapperMovimientos.ToListDto(movimientos);
        }
    }
}
