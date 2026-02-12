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
    public class CUListarPedidosAnulados : ICUListarPedidosAnulados
    {
        public IRepositorioPedidos Repo { get; set; }
        public CUListarPedidosAnulados(IRepositorioPedidos repo)
        {
            Repo = repo;
        }
        public List<Pedido> ObtenerListaDeAnulados()
        {
            return Repo.ObtenerListaDeAnulados();
        }
    }
}
