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
    public class CUListarMovimientos : ICUListar<MovimientoDTO>
    {
        public IRepositorioMovimientos Repo { get; set; }
        public CUListarMovimientos(IRepositorioMovimientos repo)
        {
            Repo = repo;
        }
        public List<MovimientoDTO> ObtenerLista()
        {
            List<Movimiento> movimientos = Repo.FindAll();
            
            return MapperMovimientos.ToListDto(movimientos);
        }
    }
}
