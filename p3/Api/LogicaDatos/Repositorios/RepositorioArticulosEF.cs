using DTOs;
using LogicaNegocio.Dominio;
using LogicaNegocio.InterfacesRepositorios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaDatos.Repositorios
{
    public class RepositorioArticulosEF : IRepositorioArticulos
    {
        public LibreriaContext Contexto { get; set; }

        public RepositorioArticulosEF(LibreriaContext ctx)
        {
            Contexto = ctx;
        }

        public void Add(Articulo obj)
        {
            if (obj != null) { 
                obj.EsValido();
                Contexto.Articulos.Add(obj);
                Contexto.SaveChanges();
            }
        }

        public void Remove(int id)
        {
            throw new NotImplementedException();
        }

        public void Update(Articulo obj)
        {
            throw new NotImplementedException();
        }

        public List<Articulo> FindAll()
        {
            var a = Contexto.Articulos.OrderBy(a => a.Nombre).ToList();
            return a;
        }

        public Articulo FindById(int id)
        {            
            return Contexto.Articulos.Where(t => t.Id == id).SingleOrDefault();
        }

        public bool ExistNombreYCodigo(string nombre, long codigo) {
            return Contexto.Articulos.Any(a => a.Nombre.Equals(nombre) || a.Codigo.Equals(codigo));
        }
    }
}
