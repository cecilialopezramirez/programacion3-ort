using LogicaNegocio.Dominio;
using LogicaNegocio.InterfacesRepositorios;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaDatos.Repositorios
{
    public class RepositorioPedidosEF : IRepositorioPedidos
    {
        public LibreriaContext Contexto { get; set; }

        public RepositorioPedidosEF(LibreriaContext ctx)
        {
            Contexto = ctx;
        }
        public void Add(Pedido obj)
        {
            if (obj != null)
            {
                obj.EsValido();
                Contexto.Pedidos.Add(obj);
                Contexto.SaveChanges();
            }
        }

        public List<Pedido> FindAll()
        {
            return Contexto.Pedidos.Include(p => p.Cliente).Include(p => p.Lineas).ToList();
        }

        public Pedido FindById(int id)
        {
            return Contexto.Pedidos.Where(p => p.Id == id).Include(p => p.Cliente).SingleOrDefault();
        }

        public void Remove(int id)
        {
            Pedido aBorrar = Contexto.Pedidos.Find(id);
            if (aBorrar != null)
            {
                aBorrar.EsValido();
                Contexto.Pedidos.Remove(aBorrar);
                Contexto.SaveChanges();
            }
            else
            {
                throw new Exception("El Pedido con id: " + id + "No existe");
            }
        }

        public void Update(Pedido obj)
        {
            obj.EsValido();

            // Cargar las líneas existentes del pedido en el contexto
            Contexto.Entry(obj).Collection(p => p.Lineas).Load();

            Contexto.Pedidos.Update(obj);

            Contexto.SaveChanges();
        }
        public List<Pedido> FindPedidosPorFecha(DateTime fecha)
        {
            
            return Contexto.Pedidos.Where(p => p.FechaPedido == fecha && p.FechaEntrega.Date > DateTime.Now.Date && p.Anulado == false).Include(p => p.Cliente).ToList();
        }
        public List<Pedido> ObtenerListaDeAnulados()
        {
            return Contexto.Pedidos.Where(p => p.Anulado == true).Include(p => p.Cliente).OrderByDescending(p => p.FechaPedido).ToList();
        }
    }
}
