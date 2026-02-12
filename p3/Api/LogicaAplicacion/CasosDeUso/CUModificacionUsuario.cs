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
    public class CUModificacionUsuario: ICUModificar<Usuario>
    {
        public IRepositorioUsuarios Repo { get; set; }
        public CUModificacionUsuario(IRepositorioUsuarios repo)
        {
            Repo = repo;
        }
        public void Modificar(Usuario t)
        {
            Repo.Update(t);
        }

        
    }
}
