using LogicaDatos.Migrations;
using LogicaNegocio.Dominio;
using LogicaNegocio.ExprecionesPropias;
using LogicaNegocio.InterfacesRepositorios;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaDatos.Repositorios
{
    public class RepositorioMovimientos : IRepositorioMovimientos
    {
        public LibreriaContext Contexto { get; set; }

        public RepositorioMovimientos(LibreriaContext ctx)
        {
            Contexto = ctx;
        }
        public void Add(Movimiento m)
        {
            m.EsValido();
            Contexto.Add(m);
            Contexto.SaveChanges();
        }

        public List<Movimiento> FindAll()
        {
            return Contexto.Movimientos.Include(m=>m.Articulo).Include(m => m.Usuario).Include(m => m.TipoMovimiento).ToList();
        }

        public Movimiento FindById(int id)
        {
            return Contexto.Movimientos.Where(m => m.Id == id).SingleOrDefault();
        }

        public bool SeUsaTipoMov(TipoMovimiento tipoMovimiento)
        {
            return Contexto.Movimientos.Any(m => tipoMovimiento == m.TipoMovimiento);
           
        }

        public List<Movimiento> FiltrarPorArticuloyTipo(int idArticulo, int idTipoMov)
        {
            return Contexto.Movimientos.Include(m => m.Articulo).Include(m => m.Usuario).Include(m => m.TipoMovimiento).Where(m => m.Articulo.Id == idArticulo && m.TipoMovimiento.Id == idTipoMov).OrderByDescending(m=>m.FechaYHora).OrderBy(m=>m.CantidadUnidades).ToList();

        }

        public List<Articulo> FiltrarPorFecha(DateTime primerafecha, DateTime segundafecha) {
            return Contexto.Movimientos.Include(m => m.Articulo).Where(m => m.FechaYHora >= primerafecha && m.FechaYHora <= segundafecha).Select(m=>m.Articulo).Distinct().ToList();
        }

        public List<int> ObtenerAnios()
        {
            return Contexto.Movimientos.Select(m => m.FechaYHora.Year).ToList();
        }

        public List<Movimiento> TraerPorAnio(int anio)
        {
            return Contexto.Movimientos.Where(m => m.FechaYHora.Year == anio).ToList(); 
        }

        public List<TipoMovimiento> ObtenerTipoMov(List<Movimiento> movimientosPorAnio)
        {
            return Contexto.Movimientos.Select(m => m.TipoMovimiento).ToList();
        }

        public int ObtenerTotalMov()
        {
            return Contexto.Movimientos.Count();
        }

        public List<Movimiento> ObtenerMovPorPagina(int pagina)
        {
            return Contexto.Movimientos.Skip((pagina - 1) * 2).Take(2).ToList(); ;
        }
    }
}
