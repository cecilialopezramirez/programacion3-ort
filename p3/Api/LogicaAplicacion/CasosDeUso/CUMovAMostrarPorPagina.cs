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
    public class CUMovAMostrarPorPagina : ICUMovAMostrarPorPagina
    {
        public IRepositorioMovimientos Repo { get; set; }
        public CUMovAMostrarPorPagina(IRepositorioMovimientos repo)
        {
            Repo = repo;
        }
        public List<MovimientoDTO> MovPorPagina(int pagina)
        {
            List<Movimiento> ms = Repo.ObtenerMovPorPagina(pagina);
            return MapperMovimientos.ToListDto(ms);
        }
    }
}
