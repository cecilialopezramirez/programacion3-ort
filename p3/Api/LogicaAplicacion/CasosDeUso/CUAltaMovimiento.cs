using DTOs;
using LogicaAplicacion.InterfacesCasosDeUso;
using LogicaDatos.Repositorios;
using LogicaNegocio.Dominio;
using LogicaNegocio.InterfacesRepositorios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaAplicacion.CasosDeUso
{
    public class CUAltaMovimiento : ICUAlta<MovimientoDTO>
    {
        public IRepositorioMovimientos Repo { get; set; }
        public IRepositorioParametros RepoParametros { get; set; }
        public IRepositorioTiposMovimientos RepoTipoMov { get; set; }
        public IRepositorioArticulos RepoArticulos { get; set; }

        public IRepositorioUsuarios RepoUsuarios { get; set; }
        public CUAltaMovimiento(IRepositorioMovimientos repo, IRepositorioTiposMovimientos repoTipoMov, IRepositorioParametros repoParametros, IRepositorioArticulos repoArticulos,IRepositorioUsuarios repoUsu)
        {
            Repo = repo;
            RepoTipoMov = repoTipoMov;
            RepoParametros = repoParametros;
            RepoArticulos = repoArticulos;
            RepoUsuarios = repoUsu;
        }
        public void Alta(MovimientoDTO movDto)
        {
           Articulo a = RepoArticulos.FindById(movDto.IdArticulo);
           TipoMovimiento tm = RepoTipoMov.FindById(movDto.IdTipoMovimiento);
           Usuario u = RepoUsuarios.FindByEmail(movDto.EmailUsuario);
           Movimiento mov = MapperMovimientos.ToMovimiento(movDto);
           mov.Articulo = a;
           mov.TipoMovimiento = tm;
           mov.Usuario = u;
           mov.RespetaElTope(RepoParametros.FindByNombre("TopeCantidad"));
           Repo.Add(mov);
        }
    }
}
