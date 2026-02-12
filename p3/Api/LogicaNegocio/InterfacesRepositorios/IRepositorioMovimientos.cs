using LogicaNegocio.Dominio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocio.InterfacesRepositorios
{
    public interface IRepositorioMovimientos 
    {
        void Add(Movimiento obj);
        List<Movimiento> FindAll();
        Movimiento FindById(int id);
        public bool SeUsaTipoMov(TipoMovimiento tipoMovimiento);
        List<Movimiento> FiltrarPorArticuloyTipo(int idArticulo, int idTipoMov);      
        List<int> ObtenerAnios();
        List<Movimiento> TraerPorAnio(int anio);
        List<Articulo> FiltrarPorFecha(DateTime primerafecha, DateTime segundafecha);
        List<TipoMovimiento> ObtenerTipoMov(List<Movimiento> movimientosPorAnio);
        int ObtenerTotalMov();
        List<Movimiento> ObtenerMovPorPagina(int pagina);
    }
}
