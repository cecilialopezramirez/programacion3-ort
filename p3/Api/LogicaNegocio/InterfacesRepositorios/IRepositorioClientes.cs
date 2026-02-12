using LogicaNegocio.Dominio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocio.InterfacesRepositorios
{
    public interface IRepositorioClientes : IRepositorio<Cliente>
    {
        List<Cliente> FindClientesPorTexto(string texto);
    }
}
