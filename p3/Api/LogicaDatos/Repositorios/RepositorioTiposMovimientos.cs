using LogicaNegocio.Dominio;
using LogicaNegocio.ExprecionesPropias;
using LogicaNegocio.InterfacesRepositorios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaDatos.Repositorios
{
    public class RepositorioTiposMovimientos : IRepositorioTiposMovimientos
    {
        public LibreriaContext Contexto { get; set; }

        public RepositorioTiposMovimientos(LibreriaContext ctx)
        {
            Contexto = ctx;
        }

        public void Add(TipoMovimiento tm)
        {
            if (Contexto.TiposMovimientos.Any(t => tm.Nombre == t.Nombre))
            {
                throw new DatosInvalidosException("Ya existe un tipo de movimiento con ese nombre");
            }
            Contexto.TiposMovimientos.Add(tm);
            Contexto.SaveChanges();
        }

        public void Remove(int id)
        {
            TipoMovimiento aBorrar = Contexto.TiposMovimientos.Find(id);
            if (aBorrar != null)
            {
                aBorrar.EsValido();
                Contexto.TiposMovimientos.Remove(aBorrar);
                Contexto.SaveChanges();
            }
            else
            {
                throw new Exception("El tipo de movimiento con id: " + id + "No existe");
            }
        }

        public void Update(TipoMovimiento obj)
        {
            TipoMovimiento t = Contexto.TiposMovimientos.Where(t => t.Id == obj.Id).SingleOrDefault();

            if (t != null)
            {
                Contexto.Entry(t).State = Microsoft.EntityFrameworkCore.EntityState.Detached;
                obj.EsValido();
                Contexto.TiposMovimientos.Update(obj);
                Contexto.SaveChanges();
            }
            else
            {
                throw new Exception("El tipo de movimiento no existe");
            }
        }


        public List<TipoMovimiento> FindAll()
        {
            return Contexto.TiposMovimientos.ToList();
        }

        public TipoMovimiento FindById(int id)
        {
            return Contexto.TiposMovimientos.Where(t => t.Id == id).SingleOrDefault();
        }
    } 
}
