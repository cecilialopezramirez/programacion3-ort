using LogicaNegocio.Dominio;
using LogicaNegocio.InterfacesRepositorios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaDatos.Repositorios
{
    public class RepositorioClientesEF : IRepositorioClientes

    {
        public LibreriaContext Contexto { get; set; }

        public RepositorioClientesEF(LibreriaContext ctx)
        {
            Contexto = ctx;
        }

        public void Add(Cliente obj)
        {
            throw new NotImplementedException();
        }

        public void Remove(int id)
        {
            throw new NotImplementedException();
        }

        public void Update(Cliente obj)
        {
            throw new NotImplementedException();
        }

        public List<Cliente> FindAll()
        {
            return Contexto.Clientes.ToList();
        }

        public Cliente FindById(int id)
        {
            return Contexto.Clientes.Where(t => t.Id == id).SingleOrDefault();
        }

        public List<Cliente> FindClientesPorTexto(string texto) {

            return Contexto.Clientes.Where(c => c.RazonSocial.Contains(texto)).ToList();
        
        }

     
    }
}
