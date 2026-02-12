using LogicaNegocio.Dominio;
using LogicaNegocio.InterfacesRepositorios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaDatos.Repositorios
{
    public class RepositorioParametros : IRepositorioParametros
    {
        public LibreriaContext Contexto { get; set; }

        public RepositorioParametros(LibreriaContext ctx)
        {
            Contexto = ctx;
        }

        public Parametro FindByNombre(string nombre)
        {
            return Contexto.Parametros.Where(p => p.Nombre == nombre).SingleOrDefault();
        }
    }
}
