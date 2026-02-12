using DTOs;
using LogicaNegocio.Dominio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaAplicacion.InterfacesCasosDeUso
{
    public interface ICUBuscarPorEmailyClave
    {
        UsuarioDTO BuscarPorEmailyClave(string email,string clave);
    }
}
