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
    public class CUListarMovimientosResumen : ICUListarMovimientosResumen
    {
        public IRepositorioMovimientos Repo { get; set; }
        public CUListarMovimientosResumen(IRepositorioMovimientos repo)
        {
            Repo = repo;
        }

        public List<MovimientoResumenDTO> ObtenerResumen()
        {
            //Obtengo todos los movimientos
            List<Movimiento> movimientos = Repo.FindAll();
            // una lista nueva con mi DTO 
            List<MovimientoResumenDTO> listNueva = new List<MovimientoResumenDTO>();
            // obtengo todos los años que hay en el repo
            List<int> anios = Repo.ObtenerAnios();
            //filtro cada año 
            foreach (var anio in anios)
            {
                //Creo un nuevo dto que guarde el anio y una lista de movientos DTO
                MovimientoResumenDTO movResumen = new MovimientoResumenDTO
                {
                    Anio = anio,
                    Movimientos = new List<MovimientosPorTipoDTO>()
                };
                // filtrame la lista del repo por anio 
                List<Movimiento> movimientosPorAnio = Repo.TraerPorAnio(anio);
                // traeme del repo todos los tipos de movimiento de esa lista por anio
                List<TipoMovimiento> tiposMov = Repo.ObtenerTipoMov(movimientosPorAnio);   
                // esa lista la recorre 
                foreach (var tipoMov in tiposMov)
                {
                    // y crea una nueva lista de movimientos vacia 
                    List<Movimiento> listFiltradaPorTipo = new List<Movimiento>();
                    // la filtra por tipo de movimientos
                    foreach (var mov in movimientosPorAnio)
                    {
                        if(mov.TipoMovimiento == tipoMov)
                        {
                            listFiltradaPorTipo.Add(mov);
                        }
                    }
                    MovimientosPorTipoDTO movPorTipo = new MovimientosPorTipoDTO
                    {
                        NombreTipoMov = tipoMov.Nombre,
                        CantidadPorTipo = listFiltradaPorTipo.Count
                    };
                    movResumen.Movimientos.Add(movPorTipo);
                }

                movResumen.Total = movimientosPorAnio.Count;
                listNueva.Add(movResumen);
            }
            return listNueva;
        }
    }
}
